using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;

namespace HRsmartAspireProject.Web.Services.Service;

/// <summary>
/// Mock Dashboard Service for development
/// TODO: Replace with actual API integration to fetch real data from HRsmartAspireProject.ApiService
/// Example API endpoints:
/// - GET /api/Jobs/GetAllJobs
/// - GET /api/Applications/applications/job/{jobId}
/// - GET /api/JobMatchResult/{applicationId}
/// </summary>
public class DashboardService : IDashboardService
{
    // Mock data - Replace with API calls
    private readonly List<JobWithApplicantsDTO> _mockJobs;

    public DashboardService()
    {
        _mockJobs = GenerateMockData();
    }

    public Task<List<JobWithApplicantsDTO>> GetJobsWithApplicantsAsync()
    {
        // TODO: Replace with actual API call
        // var response = await _httpClient.GetFromJsonAsync<List<JobWithApplicantsDTO>>("/api/Dashboard/jobs");
        return Task.FromResult(_mockJobs);
    }

    public Task<JobWithApplicantsDTO?> GetJobWithApplicantsAsync(Guid jobId)
    {
        // TODO: Replace with actual API call
        // var response = await _httpClient.GetFromJsonAsync<JobWithApplicantsDTO>($"/api/Dashboard/jobs/{jobId}");
        var job = _mockJobs.FirstOrDefault(j => j.Id == jobId);
        return Task.FromResult(job);
    }

    public Task<List<ApplicantDTO>> GetApplicantsForJobAsync(Guid jobId)
    {
        // TODO: Replace with actual API call
        // var response = await _httpClient.GetFromJsonAsync<List<ApplicantDTO>>($"/api/Dashboard/jobs/{jobId}/applicants");
        var job = _mockJobs.FirstOrDefault(j => j.Id == jobId);
        return Task.FromResult(job?.Applicants ?? new List<ApplicantDTO>());
    }

    private List<JobWithApplicantsDTO> GenerateMockData()
    {
        return new List<JobWithApplicantsDTO>
        {
            new JobWithApplicantsDTO
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Title = "Senior .NET Developer",
                Department = "Engineering",
                Location = "Remote",
                PostedAt = DateTime.Now.AddDays(-5),
                EmploymentType = "Full-time",
                Applicants = new List<ApplicantDTO>
                {
                    new ApplicantDTO
                    {
                        Id = Guid.NewGuid(),
                        ApplicationId = Guid.NewGuid(),
                        Name = "John Smith",
                        Email = "john.smith@email.com",
                        ExperienceSummary = "5+ years of experience in ASP.NET Core, Blazor, and SQL Server. Led multiple enterprise projects.",
                        Skills = new List<string> { "C#", "ASP.NET Core", "Blazor", "SQL Server", "Entity Framework", "Git" },
                        MatchScore = 87.5,
                        MissingSkills = new List<string> { "Kubernetes", "Docker" },
                        MatchedSkills = new List<MatchedSkillDTO>
                        {
                            new MatchedSkillDTO { Skill = "ASP.NET Core", Confidence = 0.92 },
                            new MatchedSkillDTO { Skill = "Blazor", Confidence = 0.87 },
                            new MatchedSkillDTO { Skill = "SQL Server", Confidence = 0.85 }
                        },
                        Summary = "Strong match (87.5%). Excellent alignment with required skills and experience.",
                        AppliedAt = DateTime.Now.AddDays(-2),
                        CvUrl = "#"
                    },
                    new ApplicantDTO
                    {
                        Id = Guid.NewGuid(),
                        ApplicationId = Guid.NewGuid(),
                        Name = "Sarah Johnson",
                        Email = "sarah.j@email.com",
                        ExperienceSummary = "3 years developing web applications with .NET technologies.",
                        Skills = new List<string> { "C#", "ASP.NET Core", "JavaScript", "HTML", "CSS" },
                        MatchScore = 72.3,
                        MissingSkills = new List<string> { "Blazor", "Entity Framework", "SQL Server", "Docker" },
                        MatchedSkills = new List<MatchedSkillDTO>
                        {
                            new MatchedSkillDTO { Skill = "ASP.NET Core", Confidence = 0.78 },
                            new MatchedSkillDTO { Skill = "C#", Confidence = 0.75 }
                        },
                        Summary = "Good match (72.3%). Strong foundation but missing some advanced skills.",
                        AppliedAt = DateTime.Now.AddDays(-1),
                        CvUrl = "#"
                    },
                    new ApplicantDTO
                    {
                        Id = Guid.NewGuid(),
                        ApplicationId = Guid.NewGuid(),
                        Name = "Mike Davis",
                        Email = "mike.d@email.com",
                        ExperienceSummary = "Junior developer with 1 year experience in web development.",
                        Skills = new List<string> { "JavaScript", "HTML", "CSS", "Python" },
                        MatchScore = 45.2,
                        MissingSkills = new List<string> { "C#", "ASP.NET Core", "Blazor", "SQL Server", ".NET" },
                        MatchedSkills = new List<MatchedSkillDTO>(),
                        Summary = "Low match (45.2%). Limited .NET experience, may require significant training.",
                        AppliedAt = DateTime.Now.AddDays(-3),
                        CvUrl = "#"
                    }
                }
            },
            new JobWithApplicantsDTO
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "Full Stack Developer",
                Department = "Engineering",
                Location = "New York, NY",
                PostedAt = DateTime.Now.AddDays(-10),
                EmploymentType = "Full-time",
                Applicants = new List<ApplicantDTO>
                {
                    new ApplicantDTO
                    {
                        Id = Guid.NewGuid(),
                        ApplicationId = Guid.NewGuid(),
                        Name = "Emily Chen",
                        Email = "emily.chen@email.com",
                        ExperienceSummary = "4 years full-stack development with React and .NET.",
                        Skills = new List<string> { "React", "ASP.NET Core", "TypeScript", "SQL", "Docker" },
                        MatchScore = 82.1,
                        MissingSkills = new List<string> { "Blazor" },
                        MatchedSkills = new List<MatchedSkillDTO>
                        {
                            new MatchedSkillDTO { Skill = "ASP.NET Core", Confidence = 0.88 },
                            new MatchedSkillDTO { Skill = "React", Confidence = 0.85 }
                        },
                        Summary = "Strong match (82.1%). Excellent full-stack skills with modern technologies.",
                        AppliedAt = DateTime.Now.AddDays(-5),
                        CvUrl = "#"
                    }
                }
            },
            new JobWithApplicantsDTO
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "DevOps Engineer",
                Department = "IT Operations",
                Location = "Remote",
                PostedAt = DateTime.Now.AddDays(-7),
                EmploymentType = "Full-time",
                Applicants = new List<ApplicantDTO>()
            }
        };
    }
}

