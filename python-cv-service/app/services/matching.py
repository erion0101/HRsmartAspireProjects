"""
Advanced CV-Job matching service using spaCy lemmatization and sentence-transformers.
Provides ChatGPT-level accuracy through semantic embeddings and context-aware analysis.
"""

from __future__ import annotations

import base64
import logging

from app.core.errors import ApiError
from app.core.nlp import (
    extract_keywords_tfidf,
    extract_phrases,
    extract_noun_phrases,
    calculate_keyword_coverage,
    normalize_text,
    lemmatize_text,
)
from app.core.semantic import (
    calculate_semantic_similarity,
    calculate_phrase_similarity,
)
from app.models.cv_job import CvJobMatchRequest, CvJobMatchResponse
from app.services.extraction import extract_text

logger = logging.getLogger(__name__)


def _job_text(req: CvJobMatchRequest) -> str:
    """Combine all job fields into one analysis string."""
    parts = [
        req.companyDescription,
        req.title,
        req.departamentiName,
        req.jobTypeName,
        req.roleDescription,
        req.requirements,
        req.accountability,
        req.preferredQualifications,
        req.benefits,
    ]
    return "\n".join([p for p in parts if p])


def _requirements_text(req: CvJobMatchRequest) -> str:
    """Extract requirements section specifically for keyword extraction."""
    parts = [
        req.requirements,
        req.preferredQualifications,
        req.roleDescription,
        req.accountability,
    ]
    return "\n".join([p for p in parts if p])


def _decode_cv_bytes(cv_file: object) -> bytes:
    """
    Accepts either:
    - base64 string (typical JSON representation of .NET byte[])
    - list[int] (alternate representation)
    """
    if cv_file is None:
        raise ApiError(400, "MISSING_CV", "CvFile is required.")

    if isinstance(cv_file, str):
        try:
            return base64.b64decode(cv_file, validate=True)
        except Exception:
            # allow non-validated base64 (padding differences) as a fallback
            try:
                return base64.b64decode(cv_file)
            except Exception as exc:
                raise ApiError(400, "INVALID_CV_BASE64", "CvFile must be valid base64.", details=str(exc))

    if isinstance(cv_file, list) and all(isinstance(x, int) for x in cv_file):
        try:
            return bytes(cv_file)
        except Exception as exc:
            raise ApiError(400, "INVALID_CV_BYTES", "CvFile byte array is invalid.", details=str(exc))

    raise ApiError(400, "INVALID_CV_FORMAT", "CvFile must be base64 string or array of bytes.")


async def match_cv_to_job(payload: CvJobMatchRequest) -> CvJobMatchResponse:
    """
    Advanced CV-Job matching using:
    - spaCy lemmatization for accurate word normalization
    - sentence-transformers for semantic similarity
    - Context-aware keyword extraction
    - Adaptive scoring with quality boosts
    """
    # Extract and normalize texts
    job_text = _job_text(payload)
    job_text_norm = normalize_text(job_text)
    if not job_text_norm:
        raise ApiError(400, "EMPTY_JOB", "Job description fields are empty.")

    cv_bytes = _decode_cv_bytes(payload.cv.cvFile)
    cv_text, detected = extract_text(cv_bytes, payload.cv.fileName, payload.cv.fileType)
    cv_text_norm = normalize_text(cv_text)
    if not cv_text_norm:
        raise ApiError(
            400,
            "EMPTY_CV_TEXT",
            "CV parsed successfully but contains no extractable text.",
            details={"detectedType": detected},
        )

    # Extract requirements text for better keyword extraction
    requirements_text = _requirements_text(payload)
    requirements_norm = normalize_text(requirements_text) if requirements_text else None

    logger.info(f"Processing CV match - Job: {payload.title}, CV: {payload.cv.fileName}")

    # 1. Calculate semantic similarity using sentence-transformers
    try:
        semantic_similarity = calculate_semantic_similarity(job_text_norm, cv_text_norm)
        logger.info(f"Semantic similarity: {semantic_similarity:.3f}")
    except Exception as e:
        logger.warning(f"Semantic similarity calculation failed: {e}, using fallback")
        semantic_similarity = 0.0

    # 2. Extract keywords with context-aware weighting
    try:
        keywords = extract_keywords_tfidf(
            job_text_norm,
            requirements_text=requirements_norm,
            max_keywords=40,
            context_keywords=["required", "must", "essential", "necessary", "mandatory", "critical"],
        )
        logger.info(f"Extracted {len(keywords)} keywords")
    except Exception as e:
        logger.warning(f"Keyword extraction failed: {e}, using fallback")
        keywords = []

    # 3. Extract important phrases (bigrams/trigrams)
    try:
        phrases = extract_phrases(requirements_norm or job_text_norm, min_occurrences=2)
        # Also extract noun phrases using spaCy
        noun_phrases = extract_noun_phrases(requirements_norm or job_text_norm)
        all_phrases = list(set(phrases + noun_phrases[:10]))  # Combine and deduplicate
        logger.info(f"Extracted {len(all_phrases)} phrases")
    except Exception as e:
        logger.warning(f"Phrase extraction failed: {e}, using fallback")
        all_phrases = []

    # 4. Calculate keyword coverage
    try:
        matched_keywords, missing_keywords, keyword_coverage = calculate_keyword_coverage(
            keywords, cv_text_norm, lemmatize=True
        )
        logger.info(f"Keyword coverage: {keyword_coverage:.3f} ({len(matched_keywords)}/{len(keywords)} matched)")
    except Exception as e:
        logger.warning(f"Keyword coverage calculation failed: {e}, using fallback")
        matched_keywords, missing_keywords, keyword_coverage = [], keywords, 0.0

    # 5. Calculate phrase match bonus
    try:
        phrase_match_score = calculate_phrase_similarity(all_phrases, cv_text_norm)
        logger.info(f"Phrase match score: {phrase_match_score:.3f}")
    except Exception as e:
        logger.warning(f"Phrase similarity calculation failed: {e}, using fallback")
        phrase_match_score = 0.0

    # 6. Adaptive scoring with quality boosts
    # Base score: 0.5 * semantic + 0.35 * keyword + 0.15 * phrase
    base_score = (
        0.50 * semantic_similarity +
        0.35 * keyword_coverage +
        0.15 * phrase_match_score
    )

    # Quality boosts
    if semantic_similarity > 0.6 and keyword_coverage > 0.5:
        # Strong match in both dimensions - significant boost
        base_score = min(1.0, base_score * 1.25)
        logger.info("Applied quality boost: high semantic + keyword match")
    elif semantic_similarity > 0.6:
        # High semantic match - moderate boost
        base_score = min(1.0, base_score * 1.15)
        logger.info("Applied quality boost: high semantic match")
    elif keyword_coverage > 0.7:
        # High keyword match - moderate boost
        base_score = min(1.0, base_score * 1.15)
        logger.info("Applied quality boost: high keyword match")

    # Ensure minimum score if there's reasonable overlap
    if semantic_similarity > 0.3 and keyword_coverage > 0.3:
        base_score = max(base_score, 0.50)  # Minimum 50% if there's decent overlap
        logger.info("Applied minimum score threshold")

    # Final score (0-100%)
    match_score = max(0.0, min(100.0, base_score * 100.0))

    # Build summary
    summary = _build_summary(match_score, semantic_similarity, keyword_coverage, matched_keywords, missing_keywords)

    logger.info(f"Final match score: {match_score:.2f}%")

    return CvJobMatchResponse(
        matchScore=round(match_score, 2),
        matchedKeywords=matched_keywords[:20],  # Limit to top 20 for response
        missingKeywords=missing_keywords[:20],  # Limit to top 20 for response
        summary=summary,
    )


def _build_summary(
    score: float,
    semantic_similarity: float,
    keyword_coverage: float,
    matched: list[str],
    missing: list[str],
) -> str:
    """Build a detailed summary of the match analysis."""
    top_matched = ", ".join(matched[:8]) if matched else "none"
    top_missing = ", ".join(missing[:8]) if missing else "none"

    if score >= 80:
        verdict = "strong match"
    elif score >= 60:
        verdict = "good match"
    elif score >= 40:
        verdict = "partial match"
    else:
        verdict = "low match"

    return (
        f"{verdict} ({score:.1f}%). "
        f"Semantic similarity: {semantic_similarity*100:.1f}%, "
        f"Keyword coverage: {keyword_coverage*100:.1f}%. "
        f"Matched keywords: {top_matched}. "
        f"Missing keywords: {top_missing}."
    )
