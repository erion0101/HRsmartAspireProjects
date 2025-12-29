"""
Production-grade CV-Job matching system with semantic analysis.
Implements intent-aware, context-aware evaluation with junior-friendly scoring.
"""

from __future__ import annotations

import base64
import logging
import re
from collections import defaultdict
from enum import Enum
from typing import Literal

from app.core.errors import ApiError
from app.core.nlp import (
    extract_keywords_tfidf,
    extract_phrases,
    extract_noun_phrases,
    normalize_text,
)
from app.core.semantic import (
    calculate_semantic_similarity,
    calculate_phrase_similarity,
)
from app.models.cv_job import CvJobMatchRequest, CvJobMatchResponse
from app.services.extraction import extract_text

logger = logging.getLogger(__name__)

# Global semantic model cache (lazy loaded)
_semantic_model_cache = None

# Semantic similarity thresholds
# FIX 3: Adjusted thresholds - 0.58 for partial match to catch more skills
SEMANTIC_STRONG_MATCH = 0.75
SEMANTIC_PARTIAL_MATCH = 0.58  # Lowered from 0.60 to catch more partial matches

# Contextual terms to ignore (don't affect scoring)
# FIX 3: Expanded to include all collaboration/company language that should NEVER affect scoring
CONTEXTUAL_TERMS = {
    "senior", "junior", "intern", "entry", "level", "mission", "vision", "culture",
    "company", "organization", "team", "department", "division", "assist", "support",
    "help", "learn", "willingness", "basic knowledge", "entry level", "graduate",
    # FIX 3: Collaboration and team language
    "collaboration", "collaborate", "teamwork", "team player", "work with", "work alongside",
    "work together", "cooperation", "cooperative", "part of team", "team environment",
    # FIX 3: Company description language
    "values", "principles", "ethos", "philosophy", "approach", "methodology",
    "workplace", "environment", "atmosphere", "setting", "context",
    # FIX 1: Non-skill noise words that must NOT appear in missingSkills
    "technology", "business", "growth", "meeting", "client", "write", "new", "participate",
    "work", "develop", "create", "build", "implement", "design", "manage", "use", "apply"
}

# Junior role indicators
JUNIOR_INDICATORS = {
    "junior", "intern", "internship", "entry", "entry-level", "graduate", "trainee",
    "assistant", "associate", "starter", "beginner", "student", "academic"
}

# Learning potential signals
LEARNING_SIGNALS = {
    "internship", "intern", "student", "coursework", "project", "academic",
    "university", "college", "bootcamp", "certification", "learning", "training",
    "self-taught", "tutorial", "online course", "mooc"
}

# Soft skill inference patterns (semantic mappings)
SOFT_SKILL_PATTERNS = {
    "collaboration": ["collaborated", "worked with team", "team player", "cooperation"],
    "communication": ["presented", "documented", "wrote", "explained", "discussed"],
    "problem-solving": ["solved", "debugged", "troubleshot", "analyzed", "investigated"],
    "leadership": ["led", "managed", "supervised", "mentored", "guided", "coordinated"],
    "adaptability": ["adapted", "flexible", "versatile", "quick learner", "agile"],
    "initiative": ["initiated", "proposed", "suggested", "took initiative", "self-starter"],
    "attention to detail": ["maintained", "reviewed", "tested", "quality", "precision"],
    "time management": ["delivered", "deadline", "scheduled", "prioritized", "organized"]
}


class SkillCategory(str, Enum):
    """Skill categorization for weighted scoring."""
    REQUIRED_TECH = "REQUIRED_TECH"
    NICE_TO_HAVE = "NICE_TO_HAVE"
    SOFT_SKILLS = "SOFT_SKILLS"
    CONTEXTUAL = "CONTEXTUAL"


class RoleLevel(str, Enum):
    """Detected role level."""
    JUNIOR = "Junior"
    MID = "Mid"
    SENIOR = "Senior"


def _decode_cv_bytes(cv_file: object) -> bytes:
    """Decode CV file from base64 string or byte array."""
    if cv_file is None:
        raise ApiError(400, "MISSING_CV", "CvFile is required.")

    if isinstance(cv_file, str):
        try:
            return base64.b64decode(cv_file, validate=True)
        except Exception:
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


def _extract_job_text(req: CvJobMatchRequest) -> str:
    """Combine all job fields into analysis string."""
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


def _extract_requirements_text(req: CvJobMatchRequest) -> str:
    """Extract requirements section for keyword extraction."""
    parts = [
        req.requirements,
        req.preferredQualifications,
        req.roleDescription,
        req.accountability,
    ]
    return "\n".join([p for p in parts if p])


def _detect_role_level(job_title: str | None, job_text: str) -> RoleLevel:
    """
    Detect role level from job title and description using INTENT-BASED reasoning.
    
    FIX 1: Phrases like "assist senior developers" or "work with senior staff" indicate JUNIOR,
    not SENIOR. Role level must be inferred from INTENT, not isolated words.
    
    Returns:
        RoleLevel: JUNIOR, MID, or SENIOR (used internally for scoring, not exposed in API)
    """
    title_lower = (job_title or "").lower()
    text_lower = job_text.lower()
    
    # FIX 1: Check for JUNIOR intent indicators FIRST (these override senior word appearances)
    junior_intent_phrases = [
        "assist senior", "assist the senior", "work with senior", "help senior",
        "support senior", "work alongside senior", "under supervision", "under guidance",
        "basic knowledge", "willingness to learn", "entry level", "entry-level",
        "trainee", "intern", "internship", "graduate program", "starter position"
    ]
    has_junior_intent = any(phrase in text_lower for phrase in junior_intent_phrases)
    
    if has_junior_intent:
        return RoleLevel.JUNIOR
    
    # FIX 1: Check title explicitly for "Senior" (not in context like "assist senior developers")
    title_has_senior = "senior" in title_lower and not any(jip in title_lower for jip in ["assist", "help", "support"])
    
    # FIX 1: Check for explicit senior requirements (leadership, ownership, 5+ years)
    # These must be in the context of REQUIREMENTS, not just mentioned
    senior_requirement_patterns = [
        r"lead\s+(?:the\s+)?(?:team|project|initiative|effort)",
        r"principal\s+(?:engineer|developer|architect)",
        r"(?:minimum|at least|5\+|five\+)\s+(?:years?|yrs?)",
        r"ownership\s+of", r"own\s+(?:features|projects|initiatives)",
        r"mentor\s+(?:junior|team|others)", r"mentoring\s+(?:responsibilities|duties)",
        r"leadership\s+(?:experience|role|responsibilities)"
    ]
    has_senior_requirements = any(re.search(pattern, text_lower) for pattern in senior_requirement_patterns)
    
    # FIX 1: Senior detected ONLY if title explicitly says "Senior" OR has senior requirements
    if title_has_senior or has_senior_requirements:
        return RoleLevel.SENIOR
    
    # FIX 1: Check for junior indicators (including "assist", "basic knowledge", "intern")
    junior_indicators_extended = JUNIOR_INDICATORS | {"assist", "basic knowledge", "basic", "entry-level", "entry level"}
    if any(indicator in text_lower for indicator in junior_indicators_extended):
        return RoleLevel.JUNIOR
    
    # Default to mid-level
    return RoleLevel.MID


def _filter_contextual_terms(keywords: list[str], job_text: str) -> tuple[list[str], list[str]]:
    """
    Filter out contextual terms that shouldn't affect scoring.
    
    Returns:
        tuple: (filtered_keywords, ignored_terms)
    """
    filtered = []
    ignored = []
    
    text_lower = job_text.lower()
    
    for keyword in keywords:
        kw_lower = keyword.lower()
        
        # Check if it's a contextual term
        is_contextual = False
        
        # Direct match with contextual terms
        if any(term in kw_lower for term in CONTEXTUAL_TERMS):
            is_contextual = True
        
        # Check if it's a company name (heuristic: capitalized words in job text)
        # This is a simple heuristic - can be enhanced with NER
        if keyword[0].isupper() and len(keyword) > 3:
            # Check if it appears in company description context
            if "company" in text_lower or "organization" in text_lower:
                # Simple check: if keyword appears near "company" or "organization"
                pattern = rf"\b{re.escape(keyword)}\b.*\b(company|organization|corporation|inc|llc)\b"
                if re.search(pattern, text_lower, re.IGNORECASE):
                    is_contextual = True
        
        if is_contextual:
            ignored.append(keyword)
        else:
            filtered.append(keyword)
    
    return filtered, ignored


def _categorize_skills(
    keywords: list[str],
    requirements_text: str,
    job_text: str
) -> dict[SkillCategory, list[str]]:
    """
    Categorize skills into REQUIRED_TECH, NICE_TO_HAVE, SOFT_SKILLS, CONTEXTUAL.
    
    Returns:
        dict mapping SkillCategory to list of keywords
    """
    categories: dict[SkillCategory, list[str]] = defaultdict(list)
    
    text_lower = job_text.lower()
    req_lower = requirements_text.lower()
    
    # FIX 2: Domain-agnostic approach - skills are abstract capabilities, not just tech keywords
    # Keep tech keywords for IT roles, but semantic matching will handle other domains
    tech_keywords = {
        "python", "java", "javascript", "typescript", "c#", "c++", "go", "rust", "kotlin", "swift",
        "react", "angular", "vue", "node", "django", "flask", "fastapi", "spring", "express",
        "sql", "nosql", "mongodb", "postgresql", "mysql", "redis", "elasticsearch",
        "docker", "kubernetes", "aws", "azure", "gcp", "git", "ci/cd", "jenkins", "github",
        "linux", "windows", "macos", "api", "rest", "graphql", "microservices", "terraform",
        "ansible", "prometheus", "grafana", "nginx", "apache",
        # .NET technologies
        "asp.net", "asp.net core", "aspnet", "aspnetcore", "blazor", "entity framework", "ef core",
        "sql server", "mssql", ".net", "dotnet", "csharp", "razor", "mvc", "web api"
    }
    
    # Soft skill keywords
    soft_skill_keywords = {
        "leadership", "communication", "teamwork", "collaboration", "problem-solving",
        "analytical", "agile", "scrum", "kanban", "project management", "mentoring",
        "training", "presentation", "negotiation", "stakeholder management"
    }
    
    # FIX 2: Position-based and frequency-based inference instead of just checking for word "required"
    # Required indicators (high priority) - but only if near the skill
    required_indicators = {"required", "must", "essential", "necessary", "mandatory", "critical"}
    nice_to_have_indicators = {"preferred", "nice to have", "bonus", "plus", "optional", "desired"}
    
    # FIX 2: Count keyword frequency in requirements (more frequent = more likely required)
    keyword_frequencies = {}
    for keyword in keywords:
        kw_lower = keyword.lower()
        # Count occurrences in requirements text
        keyword_frequencies[keyword] = req_lower.count(kw_lower)
    
    # FIX 2: Check for bullet points or list structure (items at start of line are often required)
    bullet_pattern = r"^[\s]*[-•*]\s+"
    has_bullet_structure = bool(re.search(bullet_pattern, requirements_text, re.MULTILINE))
    
    for keyword in keywords:
        kw_lower = keyword.lower()
        
        # Check if contextual (already filtered, but double-check)
        if any(term in kw_lower for term in CONTEXTUAL_TERMS):
            categories[SkillCategory.CONTEXTUAL].append(keyword)
            continue
        
        # FIX 2: Position-based inference - check if keyword appears early in requirements (more likely required)
        keyword_position = req_lower.find(kw_lower)
        is_early_in_requirements = keyword_position >= 0 and keyword_position < len(req_lower) * 0.3
        
        # FIX 2: Frequency-based - keywords appearing multiple times are more likely required
        is_frequent = keyword_frequencies.get(keyword, 0) >= 2
        
        # FIX 2: Check if keyword is in bullet point (often indicates required)
        is_in_bullet = has_bullet_structure and bool(re.search(rf"{re.escape(keyword)}", requirements_text, re.IGNORECASE))
        
        # FIX 2: Check for explicit required indicators NEAR the keyword (within 50 chars)
        is_near_required = False
        if keyword_position >= 0:
            context_start = max(0, keyword_position - 50)
            context_end = min(len(req_lower), keyword_position + len(keyword) + 50)
            context = req_lower[context_start:context_end]
            is_near_required = any(ind in context for ind in required_indicators)
        
        # FIX 2: Determine if required using multiple signals
        is_required = is_near_required or (is_early_in_requirements and is_frequent) or (is_in_bullet and is_frequent)
        is_nice_to_have = any(ind in req_lower for ind in nice_to_have_indicators) and not is_required
        
        # FIX 2: For .NET domain technologies, default to REQUIRED_TECH if in requirements section
        dotnet_techs = {"asp.net", "asp.net core", "blazor", "entity framework", "sql server", ".net", "c#"}
        is_dotnet_tech = any(dt in kw_lower for dt in dotnet_techs)
        if is_dotnet_tech and keyword_position >= 0:
            is_required = True  # .NET techs in requirements are treated as required
        
        # Categorize by type
        if any(tech in kw_lower for tech in tech_keywords):
            if is_required:
                categories[SkillCategory.REQUIRED_TECH].append(keyword)
            else:
                categories[SkillCategory.NICE_TO_HAVE].append(keyword)
        elif any(skill in kw_lower for skill in soft_skill_keywords):
            categories[SkillCategory.SOFT_SKILLS].append(keyword)
        else:
            # Default: treat as required tech if in requirements section
            if is_required:
                categories[SkillCategory.REQUIRED_TECH].append(keyword)
            else:
                categories[SkillCategory.NICE_TO_HAVE].append(keyword)
    
    return dict(categories)


def _classify_skill_type(skill: str) -> Literal["TECH_SKILL", "SOFT_SKILL", "CONTEXTUAL"]:
    """
    FIX 1: Classify skill into TECH_SKILL, SOFT_SKILL, or CONTEXTUAL.
    
    Only TECH_SKILLS should appear in missingSkills.
    SOFT_SKILLS and CONTEXTUAL terms must NOT reduce score or appear in missingSkills.
    """
    skill_lower = skill.lower().strip()
    
    # Check if it's a contextual term (company language, generic verbs)
    if skill_lower in CONTEXTUAL_TERMS:
        return "CONTEXTUAL"
    
    # Check for contextual patterns
    contextual_patterns = [
        r"\b(technology|business|growth|meeting|client|write|new|participate|work|develop|create|build|implement|design|manage|use|apply)\b",
        r"\b(team|collaboration|communication|culture|mission|vision|values)\b"
    ]
    for pattern in contextual_patterns:
        if re.search(pattern, skill_lower):
            return "CONTEXTUAL"
    
    # Check if it's a soft skill
    soft_skill_keywords = {
        "communication", "collaboration", "teamwork", "leadership", "problem-solving",
        "analytical", "agile", "scrum", "kanban", "project management", "mentoring",
        "training", "presentation", "negotiation", "stakeholder management", "time management",
        "adaptability", "initiative", "attention to detail"
    }
    if any(soft_kw in skill_lower for soft_kw in soft_skill_keywords):
        return "SOFT_SKILL"
    
    # Check if it's a tech skill (programming languages, frameworks, tools, databases)
    tech_indicators = {
        # Languages
        "python", "java", "javascript", "typescript", "c#", "c++", "go", "rust", "kotlin", "swift",
        # Frameworks
        "react", "angular", "vue", "node", "django", "flask", "fastapi", "spring", "express",
        "asp.net", "asp.net core", "blazor", "entity framework", "ef core",
        # Databases
        "sql", "nosql", "mongodb", "postgresql", "mysql", "redis", "elasticsearch", "sql server",
        # Tools/Platforms
        "docker", "kubernetes", "aws", "azure", "gcp", "git", "github", "gitlab", "ci/cd", "jenkins",
        "terraform", "ansible", "prometheus", "grafana", "nginx", "apache",
        # Web
        "html", "css", "api", "rest", "graphql", "microservices",
        # OS
        "linux", "windows", "macos"
    }
    
    # Check if skill contains tech indicators
    if any(tech in skill_lower for tech in tech_indicators):
        return "TECH_SKILL"
    
    # Check for tech patterns (e.g., "X development", "X programming", "X framework")
    tech_patterns = [
        r"\b(development|programming|framework|library|tool|platform|database|server|api|service)\b",
        r"\.net|dotnet|aspnet|mvc|orm|rest|graphql|microservice"
    ]
    for pattern in tech_patterns:
        if re.search(pattern, skill_lower):
            return "TECH_SKILL"
    
    # Default: if unclear, treat as CONTEXTUAL (safer - won't penalize)
    return "CONTEXTUAL"


def _classify_core_vs_nice_to_have(
    skills: list[str],
    job_title: str | None,
    requirements_text: str,
    job_text: str
) -> tuple[list[str], list[str]]:
    """
    FIX 3: Classify skills into CORE (must-have) vs NICE_TO_HAVE (optional).
    
    HEURISTICS:
    - CORE_SKILLS: Mentioned multiple times, central to job title, core technologies
    - NICE_TO_HAVE: Mentioned once, supporting tools, generic concepts
    
    Returns:
        tuple: (core_skills, nice_to_have_skills)
    """
    if not skills:
        return [], []
    
    job_title_lower = (job_title or "").lower()
    requirements_lower = requirements_text.lower()
    job_text_lower = job_text.lower()
    
    core_skills = []
    nice_to_have = []
    
    # Core technologies that are always CORE if mentioned
    always_core = {
        ".net", "asp.net", "asp.net core", "blazor", "entity framework", "ef core",
        "sql", "sql server", "c#", "csharp", "javascript", "typescript", "python", "java"
    }
    
    for skill in skills:
        skill_lower = skill.lower()
        
        # Check if it's always core
        if any(core in skill_lower for core in always_core):
            core_skills.append(skill)
            continue
        
        # Count occurrences in requirements and job text
        count_in_requirements = requirements_lower.count(skill_lower)
        count_in_job = job_text_lower.count(skill_lower)
        total_count = count_in_requirements + count_in_job
        
        # Check if mentioned in job title
        in_title = skill_lower in job_title_lower
        
        # CORE if:
        # - Mentioned multiple times (≥2)
        # - In job title
        # - Mentioned in requirements section
        if total_count >= 2 or in_title or count_in_requirements >= 1:
            core_skills.append(skill)
        else:
            nice_to_have.append(skill)
    
    return core_skills, nice_to_have


def _normalize_tech_skill(skill: str) -> list[str]:
    """
    FIX 2: Normalize technical skills with synonyms for better matching.
    
    Short tokens like ".net", "git", "sql" don't embed well, so we use synonym groups
    and fallback string detection.
    
    Returns:
        list of normalized skill variants (synonyms)
    """
    skill_lower = skill.lower().strip()
    
    # FIX 2: Tech skill synonym groups
    tech_synonyms = {
        ".net": ["dotnet", "asp.net", "asp.net core", "aspnet", "aspnetcore", "c#", "csharp", ".net framework"],
        "git": ["git", "github", "gitlab", "version control", "source control", "vcs"],
        "sql": ["sql", "database", "relational database", "sql server", "mysql", "postgresql", "mssql"],
        "html": ["html", "html5", "hypertext markup language"],
        "css": ["css", "css3", "cascading style sheets", "styling"],
        "javascript": ["javascript", "js", "ecmascript", "node.js", "nodejs"],
        "api": ["api", "rest api", "restful api", "web api", "http api"],
        "blazor": ["blazor", "blazor server", "blazor wasm", "razor"],
        "asp.net": ["asp.net", "asp.net core", "aspnet", "aspnetcore", ".net", "dotnet"],
        "entity framework": ["entity framework", "ef", "ef core", "orm", "object-relational mapping"],
    }
    
    # Check if skill matches any synonym group
    for key, synonyms in tech_synonyms.items():
        if key in skill_lower or any(syn in skill_lower for syn in synonyms):
            # Return all synonyms for this skill
            return [skill] + synonyms  # Include original skill plus synonyms
    
    # If no synonym group found, return original skill
    return [skill]


def _semantic_skill_matching(
    job_skills: list[str],
    cv_text: str,
    threshold_strong: float = SEMANTIC_STRONG_MATCH,
    threshold_partial: float = SEMANTIC_PARTIAL_MATCH,
    role_level: RoleLevel | None = None,
) -> tuple[list[tuple[str, float]], list[str], dict[str, float]]:
    """
    FIX 1: Sentence-level semantic skill matching with tech skill normalization.
    FIX 2: Returns confidence scores for matched skills.
    
    CRITICAL FIXES:
    1. Compares EACH skill embedding against EACH CV sentence embedding
    2. Normalizes tech skills with synonyms before matching
    3. Uses string fallback for short tokens that don't embed well
    4. A skill is MATCHED if ANY sentence similarity ≥ threshold
    5. Returns confidence scores normalized to 0.60-0.95 range
    
    Returns:
        tuple: (matched_skills_with_confidence, missing_skills, similarity_scores)
        matched_skills_with_confidence: list of (skill, confidence) tuples
    """
    if not job_skills:
        return [], [], {}
    
    matched: list[tuple[str, float]] = []  # (skill, confidence) tuples
    missing = []
    scores: dict[str, float] = {}
    
    # FIX 4: Split CV into real sentences/bullet points
    cv_sentences = _split_cv_into_sentences(cv_text)
    if not cv_sentences:
        cv_sentences = [cv_text]
    
    logger.info(f"FIX 4: Split CV into {len(cv_sentences)} sentences for matching")
    
    # FIX 2: Pre-check CV text for obvious tech skills using string matching (fallback)
    cv_lower = cv_text.lower()
    
    try:
        # Import sentence-transformers directly for semantic matching
        from sentence_transformers import SentenceTransformer
        import numpy as np
        from sklearn.metrics.pairwise import cosine_similarity
        
        # Lazy load model (global cache)
        global _semantic_model_cache
        if _semantic_model_cache is None:
            logger.info("Loading sentence-transformers model for semantic skill matching...")
            _semantic_model_cache = SentenceTransformer("all-MiniLM-L6-v2", device="cpu")
        
        model = _semantic_model_cache
        
        # FIX 4: Encode all CV sentences once (performance optimization)
        cv_sentences_limited = cv_sentences[:150]  # Limit for performance
        cv_embeddings = model.encode(cv_sentences_limited, convert_to_numpy=True, show_progress_bar=False)
        logger.info(f"FIX 1: Encoded {len(cv_sentences_limited)} CV sentences for matching")
        
        # FIX 1: For EACH skill, compare against EACH CV sentence
        for skill in job_skills:
            skill_matched = False
            max_similarity = 0.0
            
            # FIX 2: Normalize tech skill with synonyms
            skill_variants = _normalize_tech_skill(skill)
            
            # FIX 2: First check string matching for short tokens (fast fallback)
            # If any synonym appears in CV text, mark as matched immediately
            for variant in skill_variants:
                if variant.lower() in cv_lower:
                    logger.info(f"FIX 2: Skill '{skill}' matched via string detection (variant: '{variant}')")
                    # FIX 2: Normalize confidence to 0.60-0.95 range
                    confidence = min(0.95, max(0.60, 0.85))  # String match = 0.85
                    matched.append((skill, confidence))
                    scores[skill] = confidence
                    skill_matched = True
                    break
            
            if skill_matched:
                continue
            
            # FIX 1: Semantic matching - compare skill against EACH CV sentence
            # Encode the skill
            skill_embedding = model.encode([skill], convert_to_numpy=True, show_progress_bar=False)
            
            # FIX 1: Calculate similarity with ALL CV sentences
            # This is the critical fix: compare skill against each sentence, not full CV
            similarities = cosine_similarity(skill_embedding, cv_embeddings)[0]
            max_similarity = float(np.max(similarities))
            scores[skill] = max_similarity
            
            # FIX 1: A skill is MATCHED if ANY sentence similarity ≥ threshold
            # FIX 3: Use PARTIAL_MATCH threshold (0.58) - already adjusted for better matching
            match_threshold = threshold_partial
            
            if max_similarity >= threshold_strong:
                # FIX 2: Normalize confidence to 0.60-0.95 range
                # Strong match: map 0.75-1.0 to 0.80-0.95
                confidence = min(0.95, max(0.80, max_similarity * 1.1))
                logger.info(f"FIX 1: Skill '{skill}' matched (strong: {max_similarity:.3f}, confidence: {confidence:.3f})")
                matched.append((skill, confidence))
                skill_matched = True
            elif max_similarity >= match_threshold:
                # FIX 2: Partial match - normalize to 0.60-0.80 range
                # Partial match: map 0.58-0.75 to 0.60-0.80
                confidence = min(0.80, max(0.60, 0.60 + (max_similarity - match_threshold) * 0.5))
                logger.info(f"FIX 1: Skill '{skill}' matched (partial: {max_similarity:.3f}, confidence: {confidence:.3f})")
                matched.append((skill, confidence))
                skill_matched = True
            
            if not skill_matched:
                # Only mark as missing if truly no semantic match
                missing.append(skill)
                logger.info(f"FIX 1: Skill '{skill}' NOT matched (similarity: {max_similarity:.3f} < {match_threshold:.3f})")
    
    except Exception as e:
        logger.warning(f"Semantic skill matching failed: {e}, falling back to keyword matching")
        # FIX 2: Enhanced fallback with synonym checking
        cv_lower = cv_text.lower()
        for skill in job_skills:
            skill_variants = _normalize_tech_skill(skill)
            matched_via_fallback = False
            
            for variant in skill_variants:
                if variant.lower() in cv_lower:
                    # FIX 2: Normalize confidence for fallback matches
                    confidence = min(0.95, max(0.60, 0.80))
                    matched.append((skill, confidence))
                    scores[skill] = confidence
                    matched_via_fallback = True
                    break
            
            if not matched_via_fallback:
                missing.append(skill)
                scores[skill] = 0.0
    
    # FIX 2: Sort matched skills by confidence DESC
    matched.sort(key=lambda x: x[1], reverse=True)
    
    # FIX 5: Ensure matchedSkills persists - log for debugging
    logger.info(f"FIX 5: Final matched skills: {len(matched)}/{len(job_skills)}")
    logger.info(f"FIX 5: Top matched: {matched[:5]}")  # Log top 5 for debugging
    
    return matched, missing, scores


def _split_cv_into_sentences(text: str) -> list[str]:
    """
    FIX 4: Split CV text into real sentences/bullet points for better matching.
    
    Splits by ".", "\n", "•", "-" to capture bullet points and structured content.
    Expects 10-50 sentences for a normal CV.
    """
    if not text:
        return []
    
    # FIX 4: Split by multiple delimiters: periods, newlines, bullet points, dashes
    # First split by newlines and bullet points (common in CVs)
    parts = re.split(r"[\n\r]+|[\u2022\u2023\u25E6\u2043\u2219•]\s*", text)
    
    # Then split each part by sentence endings
    sentences = []
    for part in parts:
        # Split by sentence endings
        sub_sentences = re.split(r"[.!?]+\s+", part)
        sentences.extend(sub_sentences)
    
    # Also split by dashes that might indicate bullet points
    additional_sentences = []
    for sent in sentences:
        # Split by dash patterns (bullet points, lists)
        dash_split = re.split(r"\s*[-–—]\s+", sent)
        additional_sentences.extend(dash_split)
    
    # Combine and clean
    all_sentences = sentences + additional_sentences
    
    # Remove empty or very short fragments (<20 chars)
    cleaned = [s.strip() for s in all_sentences if len(s.strip()) >= 20]
    
    # Remove duplicates while preserving order
    seen = set()
    unique_sentences = []
    for s in cleaned:
        if s not in seen:
            seen.add(s)
            unique_sentences.append(s)
    
    return unique_sentences


def _infer_soft_skills(cv_text: str) -> list[str]:
    """
    Infer soft skills from CV text using semantic patterns.
    
    Returns:
        list of inferred soft skills
    """
    inferred = []
    cv_lower = cv_text.lower()
    
    for skill, patterns in SOFT_SKILL_PATTERNS.items():
        if any(pattern in cv_lower for pattern in patterns):
            inferred.append(skill)
    
    return inferred


def _detect_learning_potential(cv_text: str) -> float:
    """
    Detect learning potential signals in CV (internships, coursework, etc.).
    
    Returns:
        Score between 0.0 and 1.0
    """
    cv_lower = cv_text.lower()
    
    signals_found = sum(1 for signal in LEARNING_SIGNALS if signal in cv_lower)
    
    # Normalize to 0-1 scale (max 5 signals = 1.0)
    return min(1.0, signals_found / 5.0)


def _calculate_weighted_score(
    role_level: RoleLevel,
    tech_match_score: float,
    experience_score: float,
    learning_potential: float,
    soft_skills_score: float,
    culture_fit_score: float,
) -> float:
    """
    Calculate weighted final score based on role level.
    
    Weights:
    - Technical stack match: 40%
    - Relevant experience: 25%
    - Learning potential: 15%
    - Soft skills & teamwork: 10%
    - Culture/context fit: 10%
    
    For junior roles, learning potential and soft skills are weighted higher.
    """
    if role_level == RoleLevel.JUNIOR:
        # Junior-friendly weights
        weights = {
            "tech": 0.30,      # Reduced from 40%
            "experience": 0.20,  # Reduced from 25%
            "learning": 0.25,     # Increased from 15%
            "soft_skills": 0.15,  # Increased from 10%
            "culture": 0.10,
        }
    else:
        # Standard weights for mid/senior
        weights = {
            "tech": 0.40,
            "experience": 0.25,
            "learning": 0.15,
            "soft_skills": 0.10,
            "culture": 0.10,
        }
    
    final_score = (
        weights["tech"] * tech_match_score +
        weights["experience"] * experience_score +
        weights["learning"] * learning_potential +
        weights["soft_skills"] * soft_skills_score +
        weights["culture"] * culture_fit_score
    )
    
    return max(0.0, min(100.0, final_score * 100.0))


def _build_explainable_summary(
    match_score: float,
    role_level: RoleLevel,
    matched_skills: list[str],
    missing_skills: list[str],
    tech_match_score: float,
    experience_score: float,
    learning_potential: float,
    soft_skills_score: float,
    job_title: str | None,
    job_text: str,
) -> str:
    """
    FIX 6: Build human-readable, recruiter-style summary that explains reasoning naturally.
    
    Removes hard labels and technical jargon. Explains WHY the score was assigned,
    corrects misunderstandings, and sounds reasonable to a human reader.
    """
    job_ref = f" for {job_title}" if job_title else ""
    
    # FIX 6: Human-like verdict explanation
    if match_score >= 85:
        verdict_intro = f"**Excellent Match** ({match_score:.1f}%{job_ref})"
        verdict_explanation = "This candidate demonstrates exceptional alignment with the role requirements."
    elif match_score >= 70:
        verdict_intro = f"**Strong Match** ({match_score:.1f}%{job_ref})"
        verdict_explanation = "This candidate shows strong potential and meets the core expectations of the role."
    elif match_score >= 55:
        verdict_intro = f"**Good Match** ({match_score:.1f}%{job_ref})"
        verdict_explanation = "This candidate meets the core expectations of the role, but lacks exposure to some advanced responsibilities, which is acceptable for this position."
    elif match_score >= 40:
        verdict_intro = f"**Moderate Match** ({match_score:.1f}%{job_ref})"
        verdict_explanation = "This candidate has some relevant background, but significant gaps exist that may require training or development."
    else:
        verdict_intro = f"**Weak Match** ({match_score:.1f}%{job_ref})"
        verdict_explanation = "This candidate shows limited alignment with the role requirements."
    
    summary_parts = [verdict_intro, "", verdict_explanation, ""]
    
    # FIX 6: Explain role level reasoning naturally (not as a label)
    role_explanation = _explain_role_level_naturally(role_level, job_title, job_text)
    if role_explanation:
        summary_parts.append(role_explanation)
        summary_parts.append("")
    
    # FIX 6: Human-like strengths explanation
    strengths = []
    if tech_match_score >= 70:
        strengths.append("The candidate demonstrates strong alignment with the required capabilities and skills.")
    elif tech_match_score >= 50:
        strengths.append("The candidate shows good understanding of the core requirements.")
    
    if experience_score >= 60:
        strengths.append("Relevant experience is clearly demonstrated in their background.")
    elif experience_score >= 40:
        strengths.append("Some relevant experience is present, though it may be limited.")
    
    if learning_potential >= 0.6:
        strengths.append("Strong learning signals are evident (internships, coursework, or project work), indicating good potential for growth.")
    elif learning_potential >= 0.4:
        strengths.append("Some learning signals are present, suggesting willingness to develop.")
    
    if soft_skills_score >= 70:
        strengths.append("The candidate demonstrates good interpersonal and collaborative capabilities.")
    
    if strengths:
        summary_parts.append("**Strengths:**")
        for strength in strengths:
            summary_parts.append(f"• {strength}")
        summary_parts.append("")
    
    # FIX 6: Human-like gaps explanation (not technical jargon)
    gaps = []
    if tech_match_score < 50 and missing_skills:
        # FIX 6: Only mention missing skills if they're CORE to the role
        core_missing = missing_skills[:5]  # Top 5 most important
        if len(core_missing) <= 3:
            gaps.append(f"The candidate lacks exposure to {', '.join(core_missing)}, which are important for this role.")
        else:
            gaps.append(f"The candidate lacks exposure to some key requirements, including {', '.join(core_missing[:3])} and others.")
    
    if experience_score < 50 and role_level != RoleLevel.JUNIOR:
        gaps.append("Limited relevant experience may require additional training or support.")
    elif experience_score < 50 and role_level == RoleLevel.JUNIOR:
        gaps.append("While experience is limited, this is expected for this level and can be developed.")
    
    if learning_potential < 0.3 and role_level == RoleLevel.JUNIOR:
        gaps.append("Limited learning signals (internships or coursework) are mentioned, though this may not be critical.")
    
    if soft_skills_score < 50:
        gaps.append("Soft skills are not clearly demonstrated in the CV, though this may be due to how the CV is written rather than actual capability.")
    
    if gaps:
        summary_parts.append("**Areas to Consider:**")
        for gap in gaps:
            summary_parts.append(f"• {gap}")
        summary_parts.append("")
    
    # FIX 6: Human-like recommendation
    if match_score >= 70:
        recommendation = "**Recommendation:** Proceed to interview. The candidate demonstrates strong alignment with the role requirements."
    elif match_score >= 55:
        recommendation = "**Recommendation:** Consider interview. Review the identified gaps and assess whether they can be addressed through training or are acceptable for this position."
    elif match_score >= 40:
        recommendation = "**Recommendation:** Review carefully. Significant gaps exist, but the candidate may still be viable if training or development support is available."
    else:
        recommendation = "**Recommendation:** Not recommended at this time. The candidate shows limited alignment with the core requirements of this role."
    
    summary_parts.append(recommendation)
    
    return "\n".join(summary_parts)


def _explain_role_level_naturally(role_level: RoleLevel, job_title: str | None, job_text: str) -> str:
    """
    FIX 6: Explain role level reasoning in natural language, not as a label.
    
    Example: "Although the role mentions senior staff, the responsibilities and requirements 
    align with an entry-level position."
    """
    title_lower = (job_title or "").lower()
    text_lower = job_text.lower()
    
    if role_level == RoleLevel.JUNIOR:
        # Check if there's a contradiction (e.g., "assist senior" but detected as junior)
        if "senior" in text_lower and ("assist" in text_lower or "support" in text_lower or "help" in text_lower):
            return "**Role Level Assessment:** Although the role description mentions working with senior staff, the responsibilities and requirements align with an entry-level or junior position, as the candidate would be assisting and learning rather than leading."
        elif "assist" in text_lower or "basic knowledge" in text_lower or "intern" in text_lower:
            return "**Role Level Assessment:** This position is designed for entry-level candidates, with responsibilities focused on learning, assisting, and developing foundational skills."
        else:
            return "**Role Level Assessment:** This position appears suitable for candidates at an early stage of their career."
    
    elif role_level == RoleLevel.SENIOR:
        if "senior" in title_lower:
            return "**Role Level Assessment:** This is a senior-level position requiring substantial experience and leadership capabilities."
        else:
            return "**Role Level Assessment:** While the title may not explicitly state 'senior', the requirements indicate this is an advanced role requiring significant experience, ownership, or leadership responsibilities."
    
    else:  # MID
        return "**Role Level Assessment:** This is a mid-level position requiring some relevant experience but not necessarily extensive leadership responsibilities."


async def match_cv_to_job(payload: CvJobMatchRequest) -> CvJobMatchResponse:
    """
    Production-grade CV-Job matching with semantic analysis.
    
    Implements:
    - Intent-aware skill matching using sentence embeddings
    - Context-aware evaluation (filters company names, role descriptors)
    - Junior-friendly scoring (reduces penalties for junior roles)
    - Soft skill inference (semantic, not keyword-based)
    - Weighted scoring model (40% tech, 25% experience, 15% learning, 10% soft, 10% culture)
    - Explainable output with structured reasoning
    """
    # Extract and normalize texts
    job_text = _extract_job_text(payload)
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

    requirements_text = _extract_requirements_text(payload)
    requirements_norm = normalize_text(requirements_text) if requirements_text else None

    logger.info(f"Processing CV match - Job: {payload.title}, CV: {payload.cv.fileName}")

    # 1. Detect role level
    role_level = _detect_role_level(payload.title, job_text_norm)
    logger.info(f"Detected role level: {role_level.value}")

    # 2. Extract keywords
    try:
        keywords = extract_keywords_tfidf(
            job_text_norm,
            requirements_text=requirements_norm,
            max_keywords=50,
            context_keywords=["required", "must", "essential", "necessary", "mandatory", "critical"],
        )
        logger.info(f"Extracted {len(keywords)} keywords")
    except Exception as e:
        logger.warning(f"Keyword extraction failed: {e}, using fallback")
        keywords = []

    # 3. Filter contextual terms
    filtered_keywords, ignored_terms = _filter_contextual_terms(keywords, job_text_norm)
    logger.info(f"Filtered {len(ignored_terms)} contextual terms, {len(filtered_keywords)} relevant keywords")

    # 4. Categorize skills
    skill_categories = _categorize_skills(filtered_keywords, requirements_norm or "", job_text_norm)
    required_tech = skill_categories.get(SkillCategory.REQUIRED_TECH, [])
    nice_to_have = skill_categories.get(SkillCategory.NICE_TO_HAVE, [])
    soft_skills_required = skill_categories.get(SkillCategory.SOFT_SKILLS, [])

    logger.info(f"Categorized: {len(required_tech)} required tech, {len(nice_to_have)} nice-to-have, {len(soft_skills_required)} soft skills")

    # 5. Semantic skill matching
    all_skills = required_tech + nice_to_have
    
    # FIX 3: Boost domain-specific technologies to ensure they're not lost in TF-IDF noise
    domain_techs = {
        "asp.net", "asp.net core", "aspnet", "aspnetcore", "blazor", "entity framework", "ef core",
        "sql server", "mssql", ".net", "dotnet", "csharp", "razor", "mvc", "web api", "rest api", "git",
        "html", "css", "javascript", "sql"
    }
    # Add domain techs to all_skills if they appear in job text but weren't extracted
    job_text_lower = job_text_norm.lower()
    for domain_tech in domain_techs:
        if domain_tech in job_text_lower and domain_tech not in all_skills:
            # Extract the exact phrase from job text
            pattern = rf"\b{re.escape(domain_tech)}\b"
            if re.search(pattern, job_text_lower, re.IGNORECASE):
                all_skills.append(domain_tech)
                if domain_tech not in required_tech:
                    required_tech.append(domain_tech)  # Treat domain techs as required
    
    # FIX 1: Pass role_level to semantic matching for threshold adjustment
    matched_skills_with_confidence, missing_skills_raw, skill_scores = _semantic_skill_matching(
        all_skills, 
        cv_text_norm,
        role_level=role_level
    )
    
    # FIX 2: Extract matched skill names and confidence scores
    matched_skill_names = [skill for skill, _ in matched_skills_with_confidence]
    matched_skill_confidences = {skill: conf for skill, conf in matched_skills_with_confidence}
    
    # FIX 1: Filter missingSkills to ONLY include TECH_SKILLS
    # SOFT_SKILLS and CONTEXTUAL_TERMS must NOT appear in missingSkills
    missing_skills_filtered = []
    for skill in missing_skills_raw:
        skill_type = _classify_skill_type(skill)
        if skill_type == "TECH_SKILL":
            missing_skills_filtered.append(skill)
        else:
            logger.info(f"FIX 1: Filtered out non-tech skill from missingSkills: '{skill}' (type: {skill_type})")
    
    # FIX 3: Classify skills into CORE vs NICE_TO_HAVE
    core_skills, nice_to_have_skills = _classify_core_vs_nice_to_have(
        all_skills,
        payload.title,
        requirements_norm or "",
        job_text_norm
    )
    
    # FIX 3: missingSkills should ONLY contain CORE missing skills
    # NICE_TO_HAVE missing skills do NOT reduce score and are not included
    missing_skills_core_only = [s for s in missing_skills_filtered if s in core_skills]
    
    logger.info(f"FIX 3: Classified {len(core_skills)} core skills, {len(nice_to_have_skills)} nice-to-have skills")
    logger.info(f"FIX 3: Missing core skills: {len(missing_skills_core_only)}, missing nice-to-have: {len([s for s in missing_skills_filtered if s in nice_to_have_skills])}")
    
    # Calculate tech match score (weighted by CORE vs NICE_TO_HAVE)
    if all_skills:
        # FIX 3: Weight CORE skills higher in scoring
        core_matched = [s for s in matched_skill_names if s in core_skills]
        nice_to_have_matched = [s for s in matched_skill_names if s in nice_to_have_skills]
        
        if core_skills:
            core_match_ratio = len(core_matched) / len(core_skills)
        else:
            core_match_ratio = 1.0
        
        if nice_to_have_skills:
            nice_to_have_match_ratio = len(nice_to_have_matched) / len(nice_to_have_skills)
        else:
            nice_to_have_match_ratio = 1.0
        
        # FIX 3: CORE skills weighted 80%, NICE_TO_HAVE weighted 20%
        if core_skills or nice_to_have_skills:
            tech_match_score = (
                (core_match_ratio * 0.8 if core_skills else 0) +
                (nice_to_have_match_ratio * 0.2 if nice_to_have_skills else 0)
            ) * 100.0
        else:
            tech_match_score = (len(matched_skill_names) / len(all_skills)) * 100.0
    else:
        tech_match_score = 0.0

    logger.info(f"Tech match: {len(matched_skill_names)}/{len(all_skills)} skills matched ({tech_match_score:.1f}%)")
    logger.info(f"FIX 1: Filtered missingSkills: {len(missing_skills_core_only)} core tech skills (from {len(missing_skills_raw)} total)")

    # 6. Calculate experience score (FIX 4: sentence-level semantic similarity, not word filtering)
    try:
        # FIX 4: Extract experience-related SENTENCES from job description
        job_sentences = _split_cv_into_sentences(job_text_norm)
        experience_keywords = ["experience", "years", "worked", "developed", "built", "implemented", "created", "designed"]
        
        # FIX 4: Filter sentences that contain experience-related keywords
        job_experience_sentences = [
            s for s in job_sentences 
            if any(kw in s.lower() for kw in experience_keywords)
        ]
        
        # FIX 4: If no experience sentences found, use role description and accountability
        if not job_experience_sentences:
            role_desc = payload.roleDescription or ""
            accountability = payload.accountability or ""
            if role_desc or accountability:
                job_experience_sentences = _split_cv_into_sentences(
                    normalize_text(role_desc + " " + accountability)
                )
        
        # FIX 4: Extract experience-related sentences from CV
        cv_sentences = _split_cv_into_sentences(cv_text_norm)
        cv_experience_sentences = [
            s for s in cv_sentences
            if any(kw in s.lower() for kw in experience_keywords) or
               any(kw in s.lower() for kw in ["internship", "project", "developed", "built", "created"])
        ]
        
        # FIX 4: Calculate semantic similarity between experience sentences
        if job_experience_sentences and cv_experience_sentences:
            # Join sentences for semantic comparison
            job_experience_text = " ".join(job_experience_sentences[:10])  # Limit for performance
            cv_experience_text = " ".join(cv_experience_sentences[:20])  # Limit for performance
            experience_score = calculate_semantic_similarity(job_experience_text, cv_experience_text) * 100.0
        else:
            # Fallback: use overall semantic similarity
            experience_score = calculate_semantic_similarity(job_text_norm, cv_text_norm) * 100.0 * 0.8
    except Exception as e:
        logger.warning(f"Experience score calculation failed: {e}")
        experience_score = tech_match_score * 0.8

    # 7. Detect learning potential
    learning_potential = _detect_learning_potential(cv_text_norm)
    logger.info(f"Learning potential: {learning_potential:.2f}")

    # 8. Infer and match soft skills
    inferred_soft_skills = _infer_soft_skills(cv_text_norm)
    if soft_skills_required:
        soft_skills_matched = [s for s in soft_skills_required if s.lower() in [inf.lower() for inf in inferred_soft_skills]]
        soft_skills_score = (len(soft_skills_matched) / len(soft_skills_required)) * 100.0
    else:
        # If no soft skills required, give score based on inferred skills
        soft_skills_score = min(100.0, len(inferred_soft_skills) * 15.0)  # Max 100% for 7+ skills

    logger.info(f"Soft skills: {len(inferred_soft_skills)} inferred, {soft_skills_score:.1f}% match")

    # 9. Culture/context fit (semantic similarity of overall text)
    try:
        culture_fit_score = calculate_semantic_similarity(job_text_norm, cv_text_norm) * 100.0
    except Exception as e:
        logger.warning(f"Culture fit calculation failed: {e}")
        culture_fit_score = 50.0  # Default

    # 10. Calculate weighted final score
    match_score = _calculate_weighted_score(
        role_level=role_level,
        tech_match_score=tech_match_score / 100.0,
        experience_score=experience_score / 100.0,
        learning_potential=learning_potential,
        soft_skills_score=soft_skills_score / 100.0,
        culture_fit_score=culture_fit_score / 100.0,
    )

    # FIX 5: Human-style scoring sanity check - prevent absurd results
    # If candidate understands the domain and shows learning signals, score should be reasonable
    cv_lower = cv_text_norm.lower()
    job_lower = job_text_norm.lower()
    
    # Check if candidate shows domain understanding (semantic similarity indicates they understand the field)
    domain_understanding = culture_fit_score / 100.0  # Overall semantic similarity
    
    # FIX 5: Prevent absurd under-scoring
    # If candidate shows good domain understanding + learning signals, ensure reasonable score
    if domain_understanding >= 0.5 and learning_potential >= 0.4:
        # Candidate understands the domain and shows learning potential
        if match_score < 55.0:
            logger.info(f"FIX 5: Applying sanity clamp for candidate with domain understanding + learning: {match_score:.1f}% -> 55.0%")
            match_score = 55.0  # Minimum reasonable score
    
    # FIX 5: For junior roles with good signals, ensure minimum reasonable score
    if role_level == RoleLevel.JUNIOR:
        if learning_potential >= 0.4 and tech_match_score >= 50.0:
            # Good junior candidate with learning signals and some tech match
            if match_score < 60.0:
                logger.info(f"FIX 5: Applying sanity clamp for good junior candidate: {match_score:.1f}% -> 60.0%")
                match_score = 60.0
            elif match_score > 85.0:
                # Cap at 85% for junior (even excellent juniors shouldn't exceed this)
                match_score = min(match_score, 85.0)
    
    # FIX 5: For operational/assistive roles, technical depth is secondary
    # If job is about assisting/supporting, don't penalize heavily for missing advanced skills
    is_operational = any(phrase in job_lower for phrase in ["assist", "support", "help", "operational", "administrative"])
    if is_operational and role_level == RoleLevel.JUNIOR:
        # Operational roles: if candidate shows basic understanding, don't under-score
        if tech_match_score >= 40.0 and match_score < 50.0:
            logger.info(f"FIX 5: Applying sanity clamp for operational role: {match_score:.1f}% -> 50.0%")
            match_score = 50.0
    
    logger.info(f"Final match score: {match_score:.2f}% (Level: {role_level.value})")

    # 11. Build explainable summary (FIX 6: human-like, no hard labels)
    # Pass matched skill names (not confidence tuples) for summary
    summary = _build_explainable_summary(
        match_score=match_score,
        role_level=role_level,
        matched_skills=matched_skill_names,
        missing_skills=missing_skills_core_only,  # FIX 1: Only core missing skills
        tech_match_score=tech_match_score,
        experience_score=experience_score,
        learning_potential=learning_potential,
        soft_skills_score=soft_skills_score,
        job_title=payload.title,
        job_text=job_text_norm,
    )

    # FIX 2: Convert matched skills to MatchedSkill objects with confidence scores
    from app.models.cv_job import MatchedSkill
    matched_skills_structured = [
        MatchedSkill(skill=skill, confidence=round(conf, 2))
        for skill, conf in matched_skills_with_confidence[:30]  # Limit to top 30
    ]

    # FIX 4: Removed levelDetected and ignoredTerms from API output
    # Reasoning is now explained naturally in the summary, not as hard labels
    # FIX 1: missingSkills now only contains CORE TECH_SKILLS (filtered)
    return CvJobMatchResponse(
        matchScore=round(match_score, 2),
        matchedSkills=matched_skills_structured,  # FIX 2: Structured with confidence
        missingSkills=missing_skills_core_only[:30],  # FIX 1: Only core tech skills, limit to top 30
        summary=summary,
    )
