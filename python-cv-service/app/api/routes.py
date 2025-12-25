from fastapi import APIRouter

from app.api.v1.cv_job import router as cv_job_router

router = APIRouter()
router.include_router(cv_job_router)


