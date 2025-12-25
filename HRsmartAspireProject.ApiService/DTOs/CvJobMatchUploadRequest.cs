using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HRsmartAspireProject.ApiService.DTOs;

/// <summary>
/// Request DTO for CV-Job matching with file upload.
/// Binds all form fields including the CV file.
/// </summary>
public sealed class CvJobMatchUploadRequest
{
    /// <summary>
    /// Company description
    /// </summary>
    public string? CompanyDescription { get; set; }

    /// <summary>
    /// Job title
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Department name
    /// </summary>
    public string? DepartamentiName { get; set; }

    /// <summary>
    /// Job type (e.g., Full-time, Part-time)
    /// </summary>
    public string? JobTypeName { get; set; }

    /// <summary>
    /// Role description
    /// </summary>
    public string? RoleDescription { get; set; }

    /// <summary>
    /// Job requirements
    /// </summary>
    public string? Requirements { get; set; }

    /// <summary>
    /// Accountability/responsibilities
    /// </summary>
    public string? Accountability { get; set; }

    /// <summary>
    /// Preferred qualifications
    /// </summary>
    public string? PreferredQualifications { get; set; }

    /// <summary>
    /// Benefits
    /// </summary>
    public string? Benefits { get; set; }

    /// <summary>
    /// CV file to upload (PDF, DOCX, or DOC). Required.
    /// </summary>
    [Required]
    public IFormFile CvFile { get; set; } = default!;
}

