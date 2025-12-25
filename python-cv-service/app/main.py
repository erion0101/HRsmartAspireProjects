from __future__ import annotations

import logging
import os
from pathlib import Path
from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse

from app.api.routes import router as api_router
from app.core.errors import ApiError


logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s %(levelname)s %(name)s %(message)s",
)
logger = logging.getLogger("cv-python-service")

# HTTPS/TLS Configuration
# Certificates must be present for HTTPS to work
CERT_DIR = Path("/app/certs")  # Inside Docker container
CERT_FILE = CERT_DIR / "cert.pem"
KEY_FILE = CERT_DIR / "key.pem"

# Validate certificates exist (for startup validation)
def validate_certificates() -> bool:
    """Validate that TLS certificates exist."""
    cert_exists = CERT_FILE.exists()
    key_exists = KEY_FILE.exists()
    
    if not cert_exists or not key_exists:
        logger.error(
            "❌ TLS certificates not found! "
            f"cert.pem exists: {cert_exists}, key.pem exists: {key_exists}"
        )
        logger.error(f"Expected location: {CERT_DIR}")
        return False
    
    logger.info("✅ TLS certificates found and validated")
    logger.info(f"   Certificate: {CERT_FILE}")
    logger.info(f"   Private Key: {KEY_FILE}")
    return True

app = FastAPI(
    title="CV Job Matching Service",
    version="1.0.0",
    description="HTTPS-only FastAPI service for CV analysis and job matching",
)


@app.on_event("startup")
async def startup_event():
    """Validate TLS certificates on startup."""
    if not validate_certificates():
        raise RuntimeError(
            "TLS certificates not found. This service requires HTTPS. "
            "Please ensure certs/cert.pem and certs/key.pem exist."
        )


@app.get("/health")
async def health() -> dict:
    """
    Aspire health probe endpoint.
    Returns service status and HTTPS configuration info.
    """
    cert_status = "ok" if CERT_FILE.exists() and KEY_FILE.exists() else "missing"
    return {
        "status": "ok",
        "https": True,
        "certificates": cert_status,
        "port": 8443,
    }


@app.exception_handler(ApiError)
async def api_error_handler(_: Request, exc: ApiError) -> JSONResponse:
    return JSONResponse(
        status_code=exc.status_code,
        content={
            "errorCode": exc.error_code,
            "message": exc.message,
            "details": exc.details,
        },
    )


@app.exception_handler(Exception)
async def unhandled_error_handler(_: Request, exc: Exception) -> JSONResponse:
    logger.exception("Unhandled error: %s", exc)
    return JSONResponse(
        status_code=500,
        content={
            "errorCode": "INTERNAL_ERROR",
            "message": "Unexpected server error.",
            "details": None,
        },
    )


app.include_router(api_router, prefix="/api")


