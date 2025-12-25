"""
Semantic similarity calculation using sentence-transformers.
Provides embedding-based similarity matching for context-aware CV-Job matching.
"""

from __future__ import annotations

import logging
import re
from typing import List

# sentence-transformers imports - handled gracefully if not installed
try:
    from sentence_transformers import SentenceTransformer  # type: ignore
    import numpy as np  # type: ignore
    from sklearn.metrics.pairwise import cosine_similarity  # type: ignore
except ImportError:
    SentenceTransformer = None  # type: ignore
    np = None  # type: ignore
    cosine_similarity = None  # type: ignore

logger = logging.getLogger(__name__)

# Global model (lazy loaded)
_semantic_model = None


def _get_semantic_model():
    """Lazy load sentence-transformers model."""
    global _semantic_model
    if _semantic_model is None:
        if SentenceTransformer is None:
            raise ImportError(
                "sentence-transformers is not installed. Install it with: pip install sentence-transformers"
            )
        try:
            # Use lightweight but effective model
            # Model downloads automatically on first use (may take 30-60s)
            logger.info("Loading sentence-transformers model: all-MiniLM-L6-v2 (this may take a minute on first use)...")
            _semantic_model = SentenceTransformer("all-MiniLM-L6-v2", device="cpu")
            logger.info("✅ Loaded sentence-transformers model: all-MiniLM-L6-v2")
        except Exception as e:
            logger.error(f"Failed to load sentence-transformers model: {e}")
            raise ImportError(f"Failed to load sentence-transformers model: {e}")
    return _semantic_model


def split_into_sentences(text: str) -> List[str]:
    """
    Split text into sentences for better semantic analysis.
    Uses simple sentence splitting (can be enhanced with spaCy).
    """
    if not text:
        return []
    
    # Simple sentence splitting by periods, exclamation, question marks
    sentences = re.split(r"[.!?]+\s+", text)
    # Filter out very short sentences
    return [s.strip() for s in sentences if len(s.strip()) > 20]


def calculate_semantic_similarity(text_a: str, text_b: str) -> float:
    """
    Calculate semantic similarity between two texts using sentence embeddings.
    
    Args:
        text_a: First text (job description)
        text_b: Second text (CV)
    
    Returns:
        Similarity score between 0.0 and 1.0
    """
    if not text_a or not text_b:
        return 0.0
    
    try:
        model = _get_semantic_model()
        
        # Split into sentences for better granularity
        sentences_a = split_into_sentences(text_a)
        sentences_b = split_into_sentences(text_b)
        
        # If texts are short, use full text
        if len(sentences_a) == 0:
            sentences_a = [text_a]
        if len(sentences_b) == 0:
            sentences_b = [text_b]
        
        # Limit number of sentences for performance
        sentences_a = sentences_a[:50]  # Max 50 sentences
        sentences_b = sentences_b[:50]
        
        # Generate embeddings
        embeddings_a = model.encode(sentences_a, convert_to_numpy=True, show_progress_bar=False)
        embeddings_b = model.encode(sentences_b, convert_to_numpy=True, show_progress_bar=False)
        
        # Calculate pairwise similarities
        similarity_matrix = cosine_similarity(embeddings_a, embeddings_b)
        
        # Use max similarity (best match) and average for overall score
        max_similarities = np.max(similarity_matrix, axis=1)
        avg_max_similarity = float(np.mean(max_similarities))
        
        # Also calculate direct text similarity
        if len(text_a) < 512 and len(text_b) < 512:
            # Can encode full texts directly
            embedding_a_full = model.encode([text_a], convert_to_numpy=True)[0]
            embedding_b_full = model.encode([text_b], convert_to_numpy=True)[0]
            direct_similarity = float(
                cosine_similarity([embedding_a_full], [embedding_b_full])[0][0]
            )
            
            # Combine both approaches
            final_similarity = 0.6 * avg_max_similarity + 0.4 * direct_similarity
        else:
            final_similarity = avg_max_similarity
        
        return max(0.0, min(1.0, final_similarity))
    
    except Exception as e:
        logger.error(f"Error calculating semantic similarity: {e}")
        # Fallback to 0.0 if there's an error
        return 0.0


def calculate_phrase_similarity(phrases: List[str], cv_text: str) -> float:
    """
    Calculate how well phrases match in CV text using semantic similarity.
    
    Args:
        phrases: List of important phrases from job description
        cv_text: CV text
    
    Returns:
        Phrase match score between 0.0 and 1.0
    """
    if not phrases or not cv_text:
        return 0.0
    
    try:
        model = _get_semantic_model()
        
        # Encode phrases
        phrase_embeddings = model.encode(phrases, convert_to_numpy=True, show_progress_bar=False)
        
        # Split CV into sentences
        cv_sentences = split_into_sentences(cv_text)
        if not cv_sentences:
            cv_sentences = [cv_text]
        
        cv_sentences = cv_sentences[:100]  # Limit for performance
        cv_embeddings = model.encode(cv_sentences, convert_to_numpy=True, show_progress_bar=False)
        
        # Calculate similarities
        similarity_matrix = cosine_similarity(phrase_embeddings, cv_embeddings)
        
        # For each phrase, find best match in CV
        phrase_scores = []
        for i, phrase in enumerate(phrases):
            max_sim = float(np.max(similarity_matrix[i]))
            phrase_scores.append(max_sim)
        
        # Return average phrase match score
        return float(np.mean(phrase_scores)) if phrase_scores else 0.0
    
    except Exception as e:
        logger.error(f"Error calculating phrase similarity: {e}")
        return 0.0

