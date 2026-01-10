using Application.DTOs;
using Application.Features.Querys.Query;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Querys.Handler
{
    public class GetJobsWithApplicantsQueryHandler : IRequestHandler<GetJobsWithApplicantsQuery, List<JobWithApplicantsDTO>>
    {
        private readonly ApplicationDbContext _context;

        public GetJobsWithApplicantsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobWithApplicantsDTO>> Handle(GetJobsWithApplicantsQuery request, CancellationToken cancellationToken)
        {
            var jobs = await _context.Jobs
                .Include(j => j.Departament)
                .Include(j => j.Applications)
                    .ThenInclude(a => a.User)
                .Include(j => j.Applications)
                    .ThenInclude(a => a.AIScore)
                        .ThenInclude(ai => ai.MatchedSkills)
                .Include(j => j.Applications)
                    .ThenInclude(a => a.AIScore)
                        .ThenInclude(ai => ai.MissingSkills)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var result = jobs.Select(job => new JobWithApplicantsDTO
            {
                Id = job.Id,
                Title = job.Title,
                Department = job.Departament?.DepartamentName ?? "Unknown",
                Location = job.Location,
                PostedAt = job.PostedAt,
                EmploymentType = job.EmploymentType,
                Applicants = job.Applications.Select(app => new ApplicantDTO
                {
                    Id = app.UserId,
                    ApplicationId = app.Id,
                    Name = $"{app.User?.FirstName ?? ""} {app.User?.LastName ?? ""}".Trim(),
                    Email = app.User?.Email ?? "",
                    ExperienceSummary = "", // Can be populated from CV if available
                    Skills = app.AIScore?.MatchedSkills?.Select(ms => ms.Skill).ToList() ?? new List<string>(),
                    MatchScore = app.AIScore?.MatchScore ?? 0,
                    MissingSkills = app.AIScore?.MissingSkills?.Select(ms => ms.Skill).ToList() ?? new List<string>(),
                    MatchedSkills = app.AIScore?.MatchedSkills?.Select(ms => new MatchedSkillDTO
                    {
                        Skill = ms.Skill,
                        Confidence = ms.Confidence
                    }).ToList() ?? new List<MatchedSkillDTO>(),
                    Summary = app.AIScore?.Summary ?? "",
                    AppliedAt = app.AppliedAt,
                    CvUrl = "#" // Can be populated from CVFile if available
                }).ToList()
            }).ToList();

            return result;
        }
    }
}
