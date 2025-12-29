# CV-Job Matching System Architecture

## Overview

This is a production-grade CV-to-Job matching system that uses semantic analysis, intent-aware evaluation, and context-aware scoring to provide recruiter-grade match assessments.

## Key Design Decisions

### 1. Semantic Skill Matching

**Problem**: Keyword-only matching fails when:
- CV uses synonyms ("React" vs "React.js" vs "ReactJS")
- Skills are described differently ("worked with databases" vs "SQL experience")
- Soft skills are implied rather than explicitly stated

**Solution**: Use sentence-transformers embeddings with cosine similarity:
- **>0.75 similarity**: Strong match (exact or near-exact match)
- **0.60-0.75 similarity**: Partial match (related skill/concept)
- **<0.60 similarity**: No match

**Implementation**: `_semantic_skill_matching()` encodes job skills and CV sentences, then finds best matches using cosine similarity.

### 2. Skill Categorization

**Problem**: Not all requirements are equal. "Python" (required) vs "Kubernetes" (nice-to-have) should be weighted differently.

**Solution**: Categorize skills into:
- **REQUIRED_TECH**: Must-have technical skills (weighted 70% in tech score)
- **NICE_TO_HAVE**: Preferred but not mandatory (weighted 30% in tech score)
- **SOFT_SKILLS**: Communication, teamwork, etc.
- **CONTEXTUAL**: Company names, role descriptors (ignored)

**Implementation**: `_categorize_skills()` analyzes job text for required/nice-to-have indicators and classifies by type.

### 3. Contextual Term Filtering

**Problem**: Company names, "senior", "mission", "culture" are treated as required skills, causing false negatives.

**Solution**: Filter contextual terms before scoring:
- Company names (heuristic: capitalized words near "company"/"organization")
- Role descriptors ("senior", "junior", "intern")
- Cultural terms ("mission", "vision", "culture")

**Implementation**: `_filter_contextual_terms()` removes these before skill matching.

### 4. Junior-Friendly Logic

**Problem**: Junior/Intern candidates penalized for missing advanced skills they shouldn't need.

**Solution**: 
- **Detect role level** from job title/description
- **Adjust weights** for junior roles:
  - Tech: 30% (reduced from 40%)
  - Experience: 20% (reduced from 25%)
  - Learning: 25% (increased from 15%)
  - Soft skills: 15% (increased from 10%)

**Implementation**: `_detect_role_level()` identifies Junior/Mid/Senior, `_calculate_weighted_score()` adjusts weights accordingly.

### 5. Soft Skill Inference

**Problem**: Soft skills rarely appear as exact keywords ("collaboration" vs "worked with team").

**Solution**: Semantic pattern matching:
- "collaborated with team" → "collaboration"
- "presented to stakeholders" → "communication"
- "solved complex problems" → "problem-solving"

**Implementation**: `_infer_soft_skills()` uses pattern matching to detect soft skills from CV text.

### 6. Learning Potential Detection

**Problem**: Junior candidates with internships/coursework should be rewarded, not penalized.

**Solution**: Detect learning signals:
- Internships, coursework, projects
- Certifications, bootcamps, online courses
- Academic experience

**Implementation**: `_detect_learning_potential()` counts learning signals and normalizes to 0-1 score.

### 7. Weighted Scoring Model

**Standard Weights** (Mid/Senior):
- Technical stack match: **40%**
- Relevant experience: **25%**
- Learning potential: **15%**
- Soft skills & teamwork: **10%**
- Culture/context fit: **10%**

**Junior Weights**:
- Technical stack match: **30%** (reduced)
- Relevant experience: **20%** (reduced)
- Learning potential: **25%** (increased)
- Soft skills & teamwork: **15%** (increased)
- Culture/context fit: **10%**

**Implementation**: `_calculate_weighted_score()` applies role-specific weights.

## Architecture Components

### Core Functions

1. **`match_cv_to_job()`** - Main orchestration function
   - Extracts and normalizes text
   - Detects role level
   - Filters contextual terms
   - Categorizes skills
   - Performs semantic matching
   - Calculates weighted score
   - Generates explainable summary

2. **`_detect_role_level()`** - Role level detection
   - Analyzes job title and description
   - Returns: Junior, Mid, or Senior

3. **`_filter_contextual_terms()`** - Contextual filtering
   - Removes company names, role descriptors
   - Returns filtered keywords and ignored terms

4. **`_categorize_skills()`** - Skill categorization
   - Classifies into REQUIRED_TECH, NICE_TO_HAVE, SOFT_SKILLS, CONTEXTUAL
   - Uses required/nice-to-have indicators from job text

5. **`_semantic_skill_matching()`** - Semantic matching
   - Uses sentence-transformers embeddings
   - Applies similarity thresholds
   - Returns matched/missing skills with scores

6. **`_infer_soft_skills()`** - Soft skill inference
   - Pattern-based detection from CV text
   - Returns list of inferred soft skills

7. **`_detect_learning_potential()`** - Learning signal detection
   - Counts internships, coursework, projects
   - Returns normalized score (0-1)

8. **`_calculate_weighted_score()`** - Weighted scoring
   - Applies role-specific weights
   - Combines all component scores
   - Returns final score (0-100%)

9. **`_build_explainable_summary()`** - Summary generation
   - Creates human-readable explanation
   - Includes strengths, gaps, recommendations
   - Recruiter-grade output

## Data Flow

```
Job Description + CV
    ↓
1. Extract & Normalize Text
    ↓
2. Detect Role Level (Junior/Mid/Senior)
    ↓
3. Extract Keywords → Filter Contextual Terms
    ↓
4. Categorize Skills (Required/Nice-to-Have/Soft/Contextual)
    ↓
5. Semantic Skill Matching (sentence embeddings)
    ↓
6. Calculate Component Scores:
   - Tech Match (40% / 30% for junior)
   - Experience (25% / 20% for junior)
   - Learning Potential (15% / 25% for junior)
   - Soft Skills (10% / 15% for junior)
   - Culture Fit (10%)
    ↓
7. Weighted Final Score (0-100%)
    ↓
8. Generate Explainable Summary
    ↓
Response: {matchScore, levelDetected, matchedSkills, missingSkills, ignoredTerms, summary}
```

## Extending the System

### 1. Multilingual CV Support

**Current**: English-only (spaCy `en_core_web_sm`)

**Extension**:
```python
def _detect_language(text: str) -> str:
    """Detect CV language using langdetect or similar."""
    from langdetect import detect
    return detect(text)

def _load_multilingual_model(language: str):
    """Load appropriate sentence-transformers model for language."""
    models = {
        "en": "all-MiniLM-L6-v2",
        "es": "paraphrase-multilingual-MiniLM-L12-v2",
        "fr": "paraphrase-multilingual-MiniLM-L12-v2",
        # ... more languages
    }
    return SentenceTransformer(models.get(language, "paraphrase-multilingual-MiniLM-L12-v2"))
```

**Integration**: Add language detection in `match_cv_to_job()`, load appropriate model.

### 2. Ranking Multiple Candidates

**Current**: Single CV-to-Job matching

**Extension**:
```python
async def rank_candidates(
    job: CvJobMatchRequest,
    candidates: list[CvPayload]
) -> list[dict]:
    """Rank multiple candidates by match score."""
    results = []
    for candidate in candidates:
        request = CvJobMatchRequest(**job.dict(), cv=candidate)
        result = await match_cv_to_job(request)
        results.append({
            "candidate_id": candidate.id,
            "match_score": result.matchScore,
            "level": result.levelDetected,
            "summary": result.summary
        })
    
    # Sort by match score descending
    return sorted(results, key=lambda x: x["match_score"], reverse=True)
```

### 3. Industry-Specific Scoring

**Current**: Generic scoring weights

**Extension**:
```python
INDUSTRY_WEIGHTS = {
    "tech": {
        "tech": 0.50,  # Higher tech weight
        "experience": 0.25,
        "learning": 0.10,
        "soft_skills": 0.10,
        "culture": 0.05
    },
    "sales": {
        "tech": 0.20,
        "experience": 0.30,
        "learning": 0.10,
        "soft_skills": 0.30,  # Higher soft skills weight
        "culture": 0.10
    },
    # ... more industries
}

def _detect_industry(job_text: str) -> str:
    """Detect industry from job description."""
    # Use keyword matching or ML classification
    pass
```

### 4. Experience Level Extraction

**Current**: Generic experience score

**Extension**:
```python
def _extract_experience_years(cv_text: str) -> float:
    """Extract years of experience from CV."""
    import re
    patterns = [
        r"(\d+)\+?\s*(?:years?|yrs?)\s*(?:of\s*)?experience",
        r"experience[:\s]+(\d+)\+?\s*(?:years?|yrs?)",
    ]
    for pattern in patterns:
        match = re.search(pattern, cv_text, re.IGNORECASE)
        if match:
            return float(match.group(1))
    return 0.0

def _match_experience_requirement(cv_years: float, job_requirement: str) -> float:
    """Match CV experience to job requirement."""
    # Parse "3+ years" from job, compare with CV years
    pass
```

### 5. Education Matching

**Current**: Not explicitly matched

**Extension**:
```python
def _extract_education(cv_text: str) -> dict:
    """Extract education from CV."""
    # Use NER or pattern matching
    return {
        "degrees": ["Bachelor's in Computer Science"],
        "institutions": ["MIT"],
        "years": ["2020-2024"]
    }

def _match_education_requirement(cv_education: dict, job_requirement: str) -> float:
    """Match CV education to job requirement."""
    # Semantic matching of degree types, fields
    pass
```

### 6. Salary Range Analysis

**Extension**:
```python
def _extract_salary_expectation(cv_text: str) -> tuple[float, float] | None:
    """Extract salary expectation from CV."""
    # Pattern matching: "$X - $Y", "Xk - Yk"
    pass

def _match_salary_range(
    cv_expectation: tuple[float, float],
    job_range: tuple[float, float]
) -> float:
    """Match CV salary expectation to job range."""
    # Calculate overlap percentage
    pass
```

## Performance Considerations

1. **Model Loading**: Sentence-transformers model is lazy-loaded and cached globally
2. **Sentence Limiting**: CV sentences limited to 100 for performance
3. **Keyword Limiting**: Keywords limited to 50, skills to 30 in response
4. **Batch Processing**: For multiple candidates, consider batch encoding

## Testing Strategy

1. **Unit Tests**: Test each function independently
2. **Integration Tests**: Test full pipeline with sample CVs/jobs
3. **Edge Cases**: 
   - Empty CV/job
   - Very long CV/job
   - Non-English text
   - Missing fields
4. **Accuracy Tests**: Compare scores with human recruiter assessments

## Production Deployment

1. **Caching**: Cache model embeddings for common skills
2. **Monitoring**: Log match scores, processing times, errors
3. **A/B Testing**: Compare different weight configurations
4. **Feedback Loop**: Collect recruiter feedback to improve weights

## Future Enhancements

1. **Fine-tuned Models**: Train sentence-transformers on job description data
2. **Named Entity Recognition**: Better company name detection
3. **Skill Ontology**: Use structured skill taxonomies (ESCO, O*NET)
4. **Explainable AI**: Generate feature importance scores
5. **Bias Detection**: Identify and mitigate scoring biases

