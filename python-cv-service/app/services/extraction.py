from __future__ import annotations

import io
import os
import tempfile
from typing import Tuple

from docx import Document
from pypdf import PdfReader

from app.core.errors import ApiError


def _safe_suffix(file_name: str | None, file_type: str | None) -> str:
    # Prefer explicit file_type (.pdf, .docx). Fallback to filename extension.
    suffix = (file_type or "").strip().lower()
    if suffix and not suffix.startswith("."):
        suffix = "." + suffix
    if suffix in {".pdf", ".docx"}:
        return suffix

    if file_name:
        _, ext = os.path.splitext(file_name.lower())
        if ext in {".pdf", ".docx"}:
            return ext

    return ""


def extract_text(file_bytes: bytes, file_name: str | None, file_type: str | None) -> Tuple[str, str]:
    """
    Returns (text, detected_type) where detected_type is one of: pdf|docx|unknown.
    Preserves paragraph structure for context-aware analysis.
    Uses a temp file for traceability/debug parity with the .NET expectation "restore file".
    """
    if not file_bytes:
        raise ApiError(400, "EMPTY_CV", "CV file bytes are empty.")

    suffix = _safe_suffix(file_name, file_type)
    if suffix not in {".pdf", ".docx"}:
        raise ApiError(
            400,
            "UNSUPPORTED_FILE_TYPE",
            "Only .pdf and .docx are supported.",
            details={"fileName": file_name, "fileType": file_type},
        )

    tmp_path = None
    try:
        with tempfile.NamedTemporaryFile(delete=False, suffix=suffix) as tmp:
            tmp.write(file_bytes)
            tmp_path = tmp.name

        if suffix == ".pdf":
            # pypdf can read from file path, robust for many PDFs
            # Preserve paragraph structure by keeping page breaks
            reader = PdfReader(tmp_path)
            pages_text = []
            for page in reader.pages:
                page_text = page.extract_text() or ""
                if page_text.strip():
                    pages_text.append(page_text)
            # Join with double newline to preserve paragraph structure
            return ("\n\n".join(pages_text).strip(), "pdf")

        if suffix == ".docx":
            # python-docx supports file path
            # Preserve paragraph structure
            doc = Document(tmp_path)
            paras = [p.text for p in doc.paragraphs if p.text]
            # Join with double newline to preserve paragraph structure
            return ("\n\n".join(paras).strip(), "docx")

        return ("", "unknown")
    except ApiError:
        raise
    except Exception as exc:
        raise ApiError(
            400,
            "CV_PARSE_FAILED",
            "Failed to parse CV content.",
            details={"fileName": file_name, "fileType": file_type, "error": str(exc)},
        )
    finally:
        if tmp_path:
            try:
                os.remove(tmp_path)
            except Exception:
                pass


