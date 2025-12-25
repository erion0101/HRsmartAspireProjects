from __future__ import annotations

import math
import re
from collections import Counter


_WORD_RE = re.compile(r"[a-zA-Z][a-zA-Z0-9+\-_.]{1,}")

# Small, practical stopword list (kept local to avoid extra dependencies).
_STOPWORDS = {
    "a","an","and","are","as","at","be","by","for","from","has","have","in","is","it","its","of","on","or",
    "that","the","to","was","were","will","with","you","your","we","our","they","their","this","these","those",
    "i","me","my","he","she","him","her","them","us",
}

# Common word endings to normalize (simple stemming)
_STEM_ENDINGS = [
    ("ies", "y"),  # technologies -> technology
    ("ied", "y"),  # applied -> apply
    ("ing", ""),   # developing -> develop
    ("ed", ""),    # developed -> develop
    ("er", ""),    # developer -> develop
    ("est", ""),   # fastest -> fast
    ("ly", ""),    # quickly -> quick
    ("tion", ""),  # development -> develop
    ("sion", ""),  # decision -> decide
    ("ness", ""),  # effectiveness -> effective
    ("ment", ""),  # development -> develop
    ("s", ""),     # skills -> skill (plural to singular)
]


def normalize_text(text: str) -> str:
    return re.sub(r"\s+", " ", (text or "").strip().lower())


def stem_word(word: str) -> str:
    """Simple stemming to normalize word variations."""
    word_lower = word.lower()
    # Try to remove common endings
    for ending, replacement in _STEM_ENDINGS:
        if word_lower.endswith(ending) and len(word_lower) > len(ending) + 2:
            return word_lower[:-len(ending)] + replacement
    return word_lower


def tokenize(text: str, stem: bool = False) -> list[str]:
    text = normalize_text(text)
    tokens = [m.group(0) for m in _WORD_RE.finditer(text)]
    filtered = [t for t in tokens if t not in _STOPWORDS and len(t) >= 2]  # Reduced min length to 2
    if stem:
        return [stem_word(t) for t in filtered]
    return filtered


def extract_keywords(job_text: str, max_keywords: int = 40, requirements_text: str | None = None) -> list[str]:
    """
    Extract keywords from job text, prioritizing requirements if provided.
    Uses TF-IDF-like scoring and extracts both single words and important phrases.
    """
    # If requirements text is provided, prioritize it
    if requirements_text:
        req_tokens = tokenize(requirements_text, stem=True)
        all_tokens = tokenize(job_text, stem=True)
    else:
        all_tokens = tokenize(job_text, stem=True)
        req_tokens = all_tokens
    
    if not all_tokens:
        return []
    
    # Count tokens, giving higher weight to requirements
    counts = Counter(all_tokens)
    req_counts = Counter(req_tokens)
    
    # Score keywords: frequency + bonus if in requirements
    # Also consider word length (longer words are often more specific/important)
    scored = {}
    for token in set(all_tokens):
        score = counts[token]
        if token in req_counts:
            score += req_counts[token] * 3  # Triple weight for requirements
        # Bonus for longer, more specific words
        if len(token) >= 6:
            score *= 1.2
        elif len(token) >= 8:
            score *= 1.4
        scored[token] = score
    
    # Extract important phrases (bigrams) from requirements
    phrases = []
    if requirements_text:
        req_tokens_full = tokenize(requirements_text, stem=False)  # Keep original for phrases
        bigrams = ngrams(req_tokens_full, 2)
        bigram_counts = Counter(bigrams)
        # Get top phrases (at least 2 occurrences)
        for phrase, count in bigram_counts.most_common(15):
            if count >= 2:
                phrase_str = " ".join(phrase)
                phrases.append(phrase_str)
    
    # Sort by score and return top keywords
    keywords = sorted(scored.items(), key=lambda x: x[1], reverse=True)
    keyword_list = [w for w, _ in keywords[:max_keywords]]
    
    # Add important phrases at the beginning (they're more specific)
    return phrases[:10] + keyword_list[:max_keywords]


def _tf(tokens: list[str]) -> dict[str, float]:
    if not tokens:
        return {}
    counts = Counter(tokens)
    max_count = max(counts.values())
    # normalized term frequency
    return {t: c / max_count for t, c in counts.items()}


def _idf(doc_tokens: list[list[str]]) -> dict[str, float]:
    # 2-doc IDF (job + cv). Kept deterministic and dependency-free.
    n = len(doc_tokens)
    df: Counter[str] = Counter()
    for toks in doc_tokens:
        df.update(set(toks))
    return {t: math.log((n + 1) / (df_t + 1)) + 1.0 for t, df_t in df.items()}


def _dot(a: dict[str, float], b: dict[str, float]) -> float:
    # iterate smaller dict
    if len(a) > len(b):
        a, b = b, a
    return sum(v * b.get(k, 0.0) for k, v in a.items())


def _norm(a: dict[str, float]) -> float:
    return math.sqrt(sum(v * v for v in a.values()))


def ngrams(tokens: list[str], n: int) -> list[tuple[str, ...]]:
    """Generate n-grams from tokens."""
    if len(tokens) < n:
        return []
    return [tuple(tokens[i:i+n]) for i in range(len(tokens) - n + 1)]


def _jaccard_similarity(set_a: set, set_b: set) -> float:
    """Calculate Jaccard similarity between two sets."""
    if not set_a or not set_b:
        return 0.0
    intersection = len(set_a & set_b)
    union = len(set_a | set_b)
    return intersection / union if union > 0 else 0.0


def tfidf_cosine_similarity(text_a: str, text_b: str) -> float:
    """
    Calculate enhanced TF-IDF cosine similarity between two texts.
    Uses stemmed tokens, n-grams, and multiple similarity metrics.
    """
    toks_a = tokenize(text_a, stem=True)
    toks_b = tokenize(text_b, stem=True)
    if not toks_a or not toks_b:
        return 0.0

    # Standard TF-IDF cosine similarity
    idf = _idf([toks_a, toks_b])
    tf_a = _tf(toks_a)
    tf_b = _tf(toks_b)
    vec_a = {t: tf_a.get(t, 0.0) * idf.get(t, 0.0) for t in set(tf_a) | set(idf)}
    vec_b = {t: tf_b.get(t, 0.0) * idf.get(t, 0.0) for t in set(tf_b) | set(idf)}

    denom = _norm(vec_a) * _norm(vec_b)
    if denom == 0:
        cosine_sim = 0.0
    else:
        cosine_sim = max(0.0, min(1.0, _dot(vec_a, vec_b) / denom))
    
    # Jaccard similarity on token sets
    set_a = set(toks_a)
    set_b = set(toks_b)
    jaccard_sim = _jaccard_similarity(set_a, set_b)
    
    # N-gram similarity (bigrams and trigrams)
    bigrams_a = set(ngrams(toks_a, 2))
    bigrams_b = set(ngrams(toks_b, 2))
    trigrams_a = set(ngrams(toks_a, 3))
    trigrams_b = set(ngrams(toks_b, 3))
    
    bigram_sim = _jaccard_similarity(bigrams_a, bigrams_b)
    trigram_sim = _jaccard_similarity(trigrams_a, trigrams_b)
    
    # Weighted combination of all similarity metrics
    # Cosine similarity is most important, but n-grams catch phrase matches
    similarity = (
        0.50 * cosine_sim +
        0.25 * jaccard_sim +
        0.15 * bigram_sim +
        0.10 * trigram_sim
    )
    
    # Boost if there's significant token overlap
    common_tokens = set_a & set_b
    if common_tokens:
        overlap_ratio = len(common_tokens) / min(len(set_a), len(set_b))
        # Boost by up to 0.15 based on overlap
        similarity = min(1.0, similarity + (overlap_ratio * 0.15))
    
    return min(1.0, max(0.0, similarity))


