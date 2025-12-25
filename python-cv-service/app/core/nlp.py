"""
Advanced NLP processing module using spaCy for lemmatization and text analysis.
Provides context-aware keyword extraction and text normalization.
"""

from __future__ import annotations

import re
from collections import Counter
from typing import List, Set

# spaCy imports - handled gracefully if not installed
try:
    import spacy  # type: ignore
    from spacy.lang.en.stop_words import STOP_WORDS  # type: ignore
except ImportError:
    spacy = None  # type: ignore
    STOP_WORDS = set()  # type: ignore

# Global spaCy model (lazy loaded)
_nlp_model = None


def _get_nlp_model():
    """Lazy load spaCy English model."""
    global _nlp_model
    if _nlp_model is None:
        if spacy is None:
            raise ImportError(
                "spaCy is not installed. Install it with: pip install spacy && python -m spacy download en_core_web_sm"
            )
        try:
            _nlp_model = spacy.load("en_core_web_sm", disable=["parser", "ner"])  # type: ignore
        except OSError:
            # Try to download the model if not found
            import subprocess
            import sys
            try:
                subprocess.check_call([sys.executable, "-m", "spacy", "download", "en_core_web_sm"])
                _nlp_model = spacy.load("en_core_web_sm", disable=["parser", "ner"])  # type: ignore
            except Exception as e:
                raise ImportError(
                    f"spaCy English model not found and download failed. Error: {e}. "
                    "Download it manually with: python -m spacy download en_core_web_sm"
                )
    return _nlp_model


def normalize_text(text: str) -> str:
    """Normalize text: lowercase, remove extra whitespace."""
    if not text:
        return ""
    return re.sub(r"\s+", " ", text.strip().lower())


def lemmatize_text(text: str) -> str:
    """
    Lemmatize text using spaCy for accurate word root extraction.
    Returns normalized, lemmatized text.
    """
    if not text:
        return ""
    
    nlp = _get_nlp_model()
    doc = nlp(text.lower())
    
    # Extract lemmatized tokens, excluding stopwords and punctuation
    lemmas = [
        token.lemma_.lower()
        for token in doc
        if not token.is_stop
        and not token.is_punct
        and not token.is_space
        and len(token.lemma_) >= 2
    ]
    
    return " ".join(lemmas)


def extract_tokens(text: str, lemmatize: bool = True) -> List[str]:
    """
    Extract tokens from text with optional lemmatization.
    Returns list of processed tokens.
    """
    if not text:
        return []
    
    if lemmatize:
        nlp = _get_nlp_model()
        doc = nlp(text.lower())
        return [
            token.lemma_.lower()
            for token in doc
            if not token.is_stop
            and not token.is_punct
            and not token.is_space
            and len(token.lemma_) >= 2
        ]
    else:
        # Fallback to simple tokenization if spaCy not available
        words = re.findall(r"\b[a-zA-Z][a-zA-Z0-9]{1,}\b", text.lower())
        return [w for w in words if w not in STOP_WORDS and len(w) >= 2]


def extract_noun_phrases(text: str) -> List[str]:
    """
    Extract noun phrases from text using spaCy.
    Returns list of noun phrases (e.g., "software engineer", "machine learning").
    """
    if not text:
        return []
    
    nlp = _get_nlp_model()
    doc = nlp(text)
    
    # Extract noun phrases
    noun_phrases = []
    for chunk in doc.noun_chunks:
        phrase = chunk.text.lower().strip()
        if len(phrase) >= 3 and not all(c in STOP_WORDS for c in phrase.split()):
            noun_phrases.append(phrase)
    
    return noun_phrases


def extract_key_verbs(text: str) -> List[str]:
    """
    Extract key verbs from text using spaCy.
    Returns list of lemmatized verbs.
    """
    if not text:
        return []
    
    nlp = _get_nlp_model()
    doc = nlp(text.lower())
    
    verbs = [
        token.lemma_.lower()
        for token in doc
        if token.pos_ == "VERB"
        and not token.is_stop
        and len(token.lemma_) >= 3
    ]
    
    return verbs


def extract_keywords_tfidf(
    job_text: str,
    requirements_text: str | None = None,
    max_keywords: int = 40,
    context_keywords: List[str] | None = None,
) -> List[str]:
    """
    Extract keywords using TF-IDF-like scoring with context-aware weighting.
    
    Args:
        job_text: Full job description text
        requirements_text: Requirements section text (weighted higher)
        max_keywords: Maximum number of keywords to return
        context_keywords: Keywords that indicate importance (e.g., "required", "must-have")
    
    Returns:
        List of keywords sorted by importance
    """
    if context_keywords is None:
        context_keywords = ["required", "must", "essential", "necessary", "mandatory", "critical"]
    
    # Tokenize and lemmatize
    all_tokens = extract_tokens(job_text, lemmatize=True)
    req_tokens = extract_tokens(requirements_text, lemmatize=True) if requirements_text else []
    
    if not all_tokens:
        return []
    
    # Count frequencies
    counts = Counter(all_tokens)
    req_counts = Counter(req_tokens)
    
    # Find context keywords in original text (for proximity weighting)
    job_lower = job_text.lower()
    context_positions = {}
    for ctx_word in context_keywords:
        for match in re.finditer(rf"\b{re.escape(ctx_word)}\b", job_lower):
            pos = match.start()
            # Find nearby words (within 50 characters)
            start = max(0, pos - 50)
            end = min(len(job_text), pos + 50)
            context_region = job_text[start:end].lower()
            context_tokens = extract_tokens(context_region, lemmatize=True)
            for token in context_tokens:
                context_positions[token] = context_positions.get(token, 0) + 1
    
    # Score keywords
    scored = {}
    for token in set(all_tokens):
        score = counts[token]
        
        # Triple weight for requirements section
        if token in req_counts:
            score += req_counts[token] * 3
        
        # Bonus for context keywords proximity
        if token in context_positions:
            score += context_positions[token] * 2
        
        # Bonus for longer, more specific words
        if len(token) >= 6:
            score *= 1.2
        elif len(token) >= 8:
            score *= 1.4
        
        scored[token] = score
    
    # Sort by score and return top keywords
    keywords = sorted(scored.items(), key=lambda x: x[1], reverse=True)
    return [w for w, _ in keywords[:max_keywords]]


def extract_phrases(text: str, min_occurrences: int = 2) -> List[str]:
    """
    Extract important bigrams and trigrams from text.
    
    Args:
        text: Input text
        min_occurrences: Minimum occurrences for a phrase to be included
    
    Returns:
        List of phrases (bigrams and trigrams)
    """
    if not text:
        return []
    
    tokens = extract_tokens(text, lemmatize=False)  # Keep original for phrases
    
    # Generate bigrams and trigrams
    bigrams = [f"{tokens[i]} {tokens[i+1]}" for i in range(len(tokens) - 1)]
    trigrams = [f"{tokens[i]} {tokens[i+1]} {tokens[i+2]}" for i in range(len(tokens) - 2)]
    
    # Count occurrences
    bigram_counts = Counter(bigrams)
    trigram_counts = Counter(trigrams)
    
    # Filter by minimum occurrences
    phrases = []
    for phrase, count in bigram_counts.most_common(20):
        if count >= min_occurrences:
            phrases.append(phrase)
    
    for phrase, count in trigram_counts.most_common(15):
        if count >= min_occurrences:
            phrases.append(phrase)
    
    return phrases


def calculate_keyword_coverage(
    keywords: List[str], cv_text: str, lemmatize: bool = True
) -> tuple[List[str], List[str], float]:
    """
    Calculate keyword coverage in CV text.
    
    Returns:
        (matched_keywords, missing_keywords, coverage_ratio)
    """
    if not keywords:
        return [], [], 0.0
    
    cv_tokens = set(extract_tokens(cv_text, lemmatize=lemmatize))
    cv_text_lower = cv_text.lower()
    
    matched = []
    missing = []
    
    for keyword in keywords:
        # Check if keyword appears as phrase
        if " " in keyword:
            # Phrase matching
            if keyword.lower() in cv_text_lower:
                matched.append(keyword)
            else:
                # Check if all words in phrase appear in CV
                phrase_words = extract_tokens(keyword, lemmatize=lemmatize)
                if all(word in cv_tokens for word in phrase_words):
                    matched.append(keyword)
                else:
                    missing.append(keyword)
        else:
            # Single word matching
            keyword_lemmatized = extract_tokens(keyword, lemmatize=lemmatize)
            if keyword_lemmatized and keyword_lemmatized[0] in cv_tokens:
                matched.append(keyword)
            else:
                missing.append(keyword)
    
    coverage = len(matched) / len(keywords) if keywords else 0.0
    return matched, missing, coverage

