from fastapi import APIRouter

from app.models.cv_job import CvJobMatchRequest, CvJobMatchResponse, MatchedSkill
from app.services.matching import match_cv_to_job

router = APIRouter(tags=["cv-job"])


@router.get("/cv-job/info")
async def cv_job_info() -> dict:
    """
    Get service information and example request/response format.
    Useful for understanding the API structure and testing.
    """
    return {
        "service": "CV Job Matching Service",
        "version": "1.0.0",
        "endpoints": {
            "match": {
                "method": "POST",
                "path": "/api/cv-job/match",
                "description": "Analyze CV against job description and return match score",
            },
            "info": {
                "method": "GET",
                "path": "/api/cv-job/info",
                "description": "Get service information and examples",
            },
        },
        "exampleRequest": {
            "companyDescription": "We are a leading tech company...",
            "title": "Senior Software Engineer",
            "departamentiName": "Engineering",
            "jobTypeName": "Full-time",
            "roleDescription": "Build scalable backend services...",
            "requirements": "Python, FastAPI, Docker, Kubernetes",
            "accountability": "Own features end-to-end",
            "preferredQualifications": "AWS, Microservices experience",
            "benefits": "Remote work, Health insurance",
            "cv": {
                "cvFile": "BASE64_ENCODED_PDF_OR_DOCX_CONTENT",
                "fileName": "john-doe-resume.pdf",
                "fileType": ".pdf",
            },
        },
        "exampleResponse": {
            "matchScore": 78.5,
            "matchedSkills": ["python", "fastapi", "docker", "backend"],
            "missingSkills": ["kubernetes", "aws"],
            "summary": "**Strong Match** (78.5% for Senior Software Engineer)\n\nThis candidate shows strong potential and meets the core expectations of the role.\n\n**Role Level Assessment:** While the title may not explicitly state 'senior', the requirements indicate this is an advanced role requiring significant experience, ownership, or leadership responsibilities.\n\n**Strengths:**\n• The candidate demonstrates strong alignment with the required capabilities and skills.\n• Relevant experience is clearly demonstrated in their background.\n\n**Areas to Consider:**\n• The candidate lacks exposure to some key requirements, including kubernetes, aws and others.\n\n**Recommendation:** Proceed to interview. The candidate demonstrates strong alignment with the role requirements.",
        },
    }


@router.get("/cv-job/example-result", response_model=CvJobMatchResponse)
async def cv_job_example_result() -> CvJobMatchResponse:
    """
    Get an example AI analysis result.
    Useful for testing and understanding the response format.
    """
    return CvJobMatchResponse(
        matchScore=82.3,
        matchedSkills=[
            MatchedSkill(skill="python", confidence=0.92),
            MatchedSkill(skill="fastapi", confidence=0.87),
            MatchedSkill(skill="docker", confidence=0.78),
            MatchedSkill(skill="backend development", confidence=0.75),
            MatchedSkill(skill="rest api", confidence=0.82),
            MatchedSkill(skill="async programming", confidence=0.70),
        ],
        missingSkills=[
            "kubernetes",
            "aws",
            "microservices architecture",
            "ci/cd pipelines",
        ],
        summary=(
            "**Strong Match** (82.3% for Senior Software Engineer)\n\n"
            "This candidate shows strong potential and meets the core expectations of the role.\n\n"
            "**Role Level Assessment:** While the title may not explicitly state 'senior', the requirements indicate this is an advanced role requiring significant experience, ownership, or leadership responsibilities.\n\n"
            "**Strengths:**\n"
            "• The candidate demonstrates strong alignment with the required capabilities and skills.\n"
            "• Relevant experience is clearly demonstrated in their background.\n\n"
            "**Areas to Consider:**\n"
            "• The candidate lacks exposure to some key requirements, including kubernetes, aws and others.\n\n"
            "**Recommendation:** Proceed to interview. The candidate demonstrates strong alignment with the role requirements."
        ),
    )


@router.post("/cv-job/match", response_model=CvJobMatchResponse)
async def cv_job_match(payload: CvJobMatchRequest) -> CvJobMatchResponse:
    """
    Analyze CV against job description and return AI-powered match score.
    
    This endpoint:
    - Extracts text from CV (PDF/DOCX)
    - Detects role level (Junior/Mid/Senior)
    - Filters contextual terms (company names, role descriptors)
    - Performs semantic skill matching using sentence embeddings
    - Categorizes skills (Required/Nice-to-Have/Soft Skills)
    - Calculates weighted score with role-specific weights
    - Returns match score (0-100%), matched/missing skills, and explainable summary
    
    Features:
    - Junior-friendly scoring (reduces penalties for junior roles)
    - Soft skill inference (semantic, not keyword-based)
    - Learning potential detection (internships, coursework, projects)
    - Context-aware evaluation (ignores company names, cultural terms)
    """
    result = await match_cv_to_job(payload)
    return result


