from fastapi import APIRouter

from app.models.cv_job import CvJobMatchRequest, CvJobMatchResponse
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
            "matchedKeywords": ["python", "fastapi", "docker", "backend"],
            "missingKeywords": ["kubernetes", "aws"],
            "summary": "Good match (78.5%). Candidate has strong Python and FastAPI experience. Missing Kubernetes and AWS experience.",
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
        matchedKeywords=[
            "python",
            "fastapi",
            "docker",
            "backend development",
            "rest api",
            "async programming",
        ],
        missingKeywords=[
            "kubernetes",
            "aws",
            "microservices architecture",
            "ci/cd pipelines",
        ],
        summary=(
            "Strong match (82.3%). Candidate demonstrates excellent Python and FastAPI skills "
            "with solid backend development experience. Good understanding of REST APIs and "
            "async programming. Areas for improvement: Kubernetes orchestration, AWS cloud "
            "services, and microservices architecture patterns."
        ),
    )


@router.post("/cv-job/match", response_model=CvJobMatchResponse)
async def cv_job_match(payload: CvJobMatchRequest) -> CvJobMatchResponse:
    """
    Analyze CV against job description and return AI-powered match score.
    
    This endpoint:
    - Extracts text from CV (PDF/DOCX)
    - Analyzes job requirements and description
    - Performs keyword matching and semantic similarity analysis
    - Returns match score (0-100%), matched/missing keywords, and summary
    """
    result = await match_cv_to_job(payload)
    return result


