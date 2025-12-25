# Advanced NLP CV-Job Matching Setup Guide

This document explains the advanced NLP-based CV-Job matching system using spaCy and sentence-transformers.

## 🎯 Overview

The system uses:
- **spaCy** for lemmatization and NLP processing
- **sentence-transformers** for semantic similarity (embeddings)
- **Context-aware keyword extraction** with TF-IDF
- **Adaptive scoring** with quality boosts

## 📦 Installation

### 1. Install Python Dependencies

```bash
pip install -r requirements.txt
```

### 2. Download spaCy English Model

```bash
python -m spacy download en_core_web_sm
```

### 3. Verify Installation

```python
import spacy
from sentence_transformers import SentenceTransformer

# Test spaCy
nlp = spacy.load("en_core_web_sm")
print("spaCy loaded successfully")

# Test sentence-transformers
model = SentenceTransformer("all-MiniLM-L6-v2")
print("sentence-transformers loaded successfully")
```

## 🏗️ Architecture

### Module Structure

```
app/
├── core/
│   ├── nlp.py          # spaCy-based NLP processing
│   ├── semantic.py     # sentence-transformers semantic similarity
│   └── text.py         # Legacy text utilities (kept for compatibility)
├── services/
│   ├── extraction.py   # PDF/DOCX text extraction
│   └── matching.py     # Main matching algorithm
└── models/
    └── cv_job.py       # Pydantic models
```

### Key Components

#### 1. **NLP Module** (`app/core/nlp.py`)
- **Lemmatization**: Uses spaCy for accurate word root extraction
- **Keyword Extraction**: TF-IDF with context-aware weighting
- **Phrase Extraction**: Bigrams, trigrams, and noun phrases
- **Keyword Coverage**: Calculates matched/missing keywords

#### 2. **Semantic Module** (`app/core/semantic.py`)
- **Semantic Similarity**: Uses `all-MiniLM-L6-v2` model for embeddings
- **Sentence-level Analysis**: Splits text into sentences for granular matching
- **Phrase Matching**: Semantic matching of important phrases

#### 3. **Matching Service** (`app/services/matching.py`)
- **Orchestrates** all components
- **Adaptive Scoring**: Combines semantic + keyword + phrase scores
- **Quality Boosts**: Applies multipliers for high-quality matches

## 🔧 Algorithm Details

### Scoring Formula

```
Base Score = 0.50 × Semantic_Similarity
           + 0.35 × Keyword_Coverage
           + 0.15 × Phrase_Match_Score

Quality Boosts:
- If Semantic > 0.6 AND Keywords > 0.5: × 1.25
- If Semantic > 0.6: × 1.15
- If Keywords > 0.7: × 1.15

Minimum Score:
- If Semantic > 0.3 AND Keywords > 0.3: Minimum 50%
```

### Processing Pipeline

1. **Text Extraction**: Extract text from PDF/DOCX (preserves paragraphs)
2. **Normalization**: Lowercase, whitespace cleanup
3. **Lemmatization**: spaCy-based word root extraction
4. **Keyword Extraction**: TF-IDF with requirements weighting
5. **Phrase Extraction**: Bigrams, trigrams, noun phrases
6. **Semantic Similarity**: sentence-transformers embeddings
7. **Keyword Matching**: Lemmatized token matching
8. **Scoring**: Weighted combination with quality boosts

## 📊 Example Usage

```python
from app.services.matching import match_cv_to_job
from app.models.cv_job import CvJobMatchRequest, CvPayload

# Job description
job_request = CvJobMatchRequest(
    title="Senior Software Engineer",
    requirements="Python, FastAPI, Docker, Kubernetes, AWS",
    roleDescription="Build scalable backend services...",
    # ... other fields
    cv=CvPayload(
        cvFile=base64_encoded_cv_bytes,
        fileName="resume.pdf",
        fileType=".pdf"
    )
)

# Match CV to job
result = await match_cv_to_job(job_request)

print(f"Match Score: {result.matchScore}%")
print(f"Matched Keywords: {result.matchedKeywords}")
print(f"Missing Keywords: {result.missingKeywords}")
print(f"Summary: {result.summary}")
```

## 🐳 Docker Setup

The Dockerfile automatically:
1. Installs all Python dependencies
2. Downloads spaCy model
3. Downloads sentence-transformers model (on first run)

### Build Docker Image

```bash
docker build -t cv-python-service .
```

### Run Container

```bash
docker run -p 8443:8443 cv-python-service
```

## ⚡ Performance Notes

- **First Request**: May be slower (~5-10s) as models are loaded
- **Subsequent Requests**: Fast (~1-2s) with cached models
- **Model Size**: ~90MB (spaCy) + ~90MB (sentence-transformers)
- **Memory Usage**: ~500MB-1GB depending on CV size

## 🔍 Troubleshooting

### spaCy Model Not Found

```bash
python -m spacy download en_core_web_sm
```

### sentence-transformers Download Issues

The model downloads automatically on first use. If issues occur:
```python
from sentence_transformers import SentenceTransformer
model = SentenceTransformer("all-MiniLM-L6-v2")
```

### Memory Issues

For large CVs, consider:
- Limiting sentence count in semantic similarity
- Reducing max_keywords parameter
- Using smaller sentence-transformers model

## 📈 Accuracy Improvements

Compared to the previous rule-based system:
- ✅ **Better word matching**: Lemmatization handles variations accurately
- ✅ **Semantic understanding**: Captures meaning, not just keywords
- ✅ **Context awareness**: Understands phrases and context
- ✅ **Quality boosts**: Rewards high-quality matches appropriately

## 🎓 References

- [spaCy Documentation](https://spacy.io/usage)
- [sentence-transformers Documentation](https://www.sbert.net/)
- [TF-IDF Algorithm](https://en.wikipedia.org/wiki/Tf%E2%80%93idf)

