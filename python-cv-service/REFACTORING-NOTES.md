# Refactoring Notes: CV-Job Matching System

## Changes Made

### 1. Response Model Enhancement

**Before**:
```python
class CvJobMatchResponse(BaseModel):
    matchScore: float
    matchedKeywords: list[str]
    missingKeywords: list[str]
    summary: str
```

**After**:
```python
class CvJobMatchResponse(BaseModel):
    matchScore: float  # 0-100%
    levelDetected: str  # "Junior", "Mid", or "Senior"
    matchedSkills: list[str]  # Renamed from matchedKeywords
    missingSkills: list[str]  # Renamed from missingKeywords
    ignoredTerms: list[str]  # NEW: Contextual terms filtered out
    summary: str  # Enhanced with explainable reasoning
```

### 2. Semantic Skill Matching

**Before**: Keyword-based exact matching
**After**: Sentence-transformers embeddings with cosine similarity
- **>0.75**: Strong match
- **0.60-0.75**: Partial match
- **<0.60**: No match

### 3. Skill Categorization

**New**: Skills categorized into:
- `REQUIRED_TECH`: Must-have technical skills (70% weight)
- `NICE_TO_HAVE`: Preferred skills (30% weight)
- `SOFT_SKILLS`: Communication, teamwork, etc.
- `CONTEXTUAL`: Ignored (company names, role descriptors)

### 4. Contextual Term Filtering

**New**: Filters out:
- Company names (heuristic detection)
- Role descriptors ("senior", "junior", "intern")
- Cultural terms ("mission", "vision", "culture")

### 5. Junior-Friendly Logic

**New**: 
- Automatic role level detection
- Adjusted weights for junior roles:
  - Tech: 30% (vs 40% for mid/senior)
  - Learning: 25% (vs 15% for mid/senior)
  - Soft skills: 15% (vs 10% for mid/senior)

### 6. Soft Skill Inference

**New**: Pattern-based soft skill detection:
- "collaborated with team" → "collaboration"
- "presented to stakeholders" → "communication"
- "solved complex problems" → "problem-solving"

### 7. Learning Potential Detection

**New**: Detects and rewards:
- Internships
- Coursework
- Projects
- Certifications
- Academic experience

### 8. Weighted Scoring Model

**Standard** (Mid/Senior):
- Technical: 40%
- Experience: 25%
- Learning: 15%
- Soft Skills: 10%
- Culture: 10%

**Junior**:
- Technical: 30%
- Experience: 20%
- Learning: 25%
- Soft Skills: 15%
- Culture: 10%

### 9. Explainable Summary

**Enhanced**: Now includes:
- Role level detected
- Component score breakdown
- Strengths and gaps
- Categorized matched/missing skills
- Ignored terms
- Actionable recommendation

## Breaking Changes

⚠️ **API Response Structure Changed**:
- `matchedKeywords` → `matchedSkills`
- `missingKeywords` → `missingSkills`
- Added `levelDetected` and `ignoredTerms` fields

**Migration**: Update API clients to use new field names.

## Performance Impact

- **Model Loading**: First request may take 30-60s (model download)
- **Subsequent Requests**: ~2-5 seconds per CV analysis
- **Memory**: ~500MB for sentence-transformers model

## Accuracy Improvements

1. **Reduced False Negatives**: Semantic matching catches synonyms and related skills
2. **Junior-Friendly**: Junior candidates no longer penalized for missing advanced skills
3. **Context-Aware**: Company names and role descriptors don't affect scoring
4. **Soft Skills**: Inferred from context, not just keywords

## Testing Recommendations

1. Test with junior/intern roles to verify reduced penalties
2. Test with company names in job descriptions to verify filtering
3. Test with synonyms (e.g., "React" vs "React.js")
4. Test with soft skills described indirectly
5. Compare scores with human recruiter assessments

## Known Limitations

1. **Language**: English-only (see ARCHITECTURE.md for multilingual extension)
2. **Company Name Detection**: Heuristic-based (can be improved with NER)
3. **Experience Extraction**: Not yet implemented (see ARCHITECTURE.md)
4. **Education Matching**: Not yet implemented (see ARCHITECTURE.md)

## Next Steps

1. Add unit tests for each function
2. Add integration tests with sample CVs/jobs
3. Collect feedback from recruiters
4. Fine-tune weights based on feedback
5. Implement extensions (multilingual, ranking, etc.)

