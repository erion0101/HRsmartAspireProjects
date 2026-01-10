namespace Application.DTOs
{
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

    public class MatchedSkillDTO
    {
        public string Skill { get; set; } = string.Empty;
        public double Confidence { get; set; }
    }
}
