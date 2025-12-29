using System.ComponentModel.DataAnnotations;

namespace HRsmartAspireProject.ApiService.DTOs;

public sealed class CvPythonMatchRequest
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
    /// CV file payload containing the file data
    /// </summary>
    [Required]
    public required CvPythonFilePayload Cv { get; set; }
}

public sealed class CvPythonFilePayload
{
    /// <summary>
    /// CV file content as base64-encoded string (NOT a file upload).
    /// 
    /// IMPORTANT: This endpoint expects a base64-encoded string, not a file upload.
    /// Convert your PDF/DOCX file to base64 before sending.
    /// 
    /// Example in C#:
    /// byte[] fileBytes = await File.ReadAllBytesAsync("resume.pdf");
    /// string base64String = Convert.ToBase64String(fileBytes);
    /// 
    /// For file uploads, use POST /api/cv-job/match/upload instead.
    /// </summary>
    /// <example>JVBERi0xLjQKJeLjz9MKMyAwIG9iago8PC9MZW5ndGggNCAwIFIvRmlsdGVyL0ZsYXRlRGVjb2RlPj4Kc3RyZWFtCnic7Z1N...</example>
    [Required]
    public required byte[] CvFile { get; set; }

    /// <summary>
    /// Original file name (e.g., "john-doe-resume.pdf")
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// File extension/type (e.g., ".pdf" or ".docx")
    /// </summary>
    public string? FileType { get; set; }
}

public sealed class MatchedSkillDto
{
    [System.Text.Json.Serialization.JsonPropertyName("skill")]
    public string Skill { get; set; } = "";

    [System.Text.Json.Serialization.JsonPropertyName("confidence")]
    public double Confidence { get; set; }
}

public sealed class CvPythonMatchResponse
{
    [System.Text.Json.Serialization.JsonPropertyName("matchScore")]
    public double MatchScore { get; set; }
    
    // FIX 2: MatchedSkills now contains structured objects with confidence scores
    [System.Text.Json.Serialization.JsonPropertyName("matchedSkills")]
    public List<MatchedSkillDto> MatchedSkills { get; set; } = new();
    
    // FIX 1: MissingSkills now only contains CORE TECH_SKILLS (filtered)
    [System.Text.Json.Serialization.JsonPropertyName("missingSkills")]
    public List<string> MissingSkills { get; set; } = new();
    
    [System.Text.Json.Serialization.JsonPropertyName("summary")]
    public string Summary { get; set; } = "";
}


