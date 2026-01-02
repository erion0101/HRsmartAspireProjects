using HRsmartAspireProject.Web.DATAdto;

namespace HRsmartAspireProject.Web.DATAdto;

/// <summary>
/// DTO for job with its applicants
/// </summary>
public class JobWithApplicantsDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime PostedAt { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public List<ApplicantDTO> Applicants { get; set; } = new();
}

