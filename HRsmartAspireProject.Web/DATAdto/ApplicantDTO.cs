namespace HRsmartAspireProject.Web.DATAdto;

/// <summary>
/// DTO for applicant information with AI match score
/// </summary>
public class ApplicantDTO
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ExperienceSummary { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public double MatchScore { get; set; }
    public List<string> MissingSkills { get; set; } = new();
    public List<MatchedSkillDTO> MatchedSkills { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
    public string? CvUrl { get; set; }
}

/// <summary>
/// DTO for matched skill with confidence
/// </summary>
public class MatchedSkillDTO
{
    public string Skill { get; set; } = string.Empty;
    public double Confidence { get; set; }
}

