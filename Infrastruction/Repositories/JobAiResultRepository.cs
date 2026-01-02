using System;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;
using Infrastruction.dbContext;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Infrastruction.Repositories
{
    public class JobAiResultRepository : IJobAiResultRepository
    {
        private readonly ApplicationDbContext _context;

        public JobAiResultRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddAsync(
            JobAIResultObject jobMatchResultObject,
            CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var jobMatchResult = new JobMatchResult
                {
                    Id = Guid.NewGuid(),
                    ApplicationId = jobMatchResultObject.ApplicationId,
                    MatchScore = jobMatchResultObject.MatchScore,
                    Summary = jobMatchResultObject.Summary,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.JobMatchResults
                    .AddAsync(jobMatchResult, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                if (jobMatchResultObject.MissingSkills?.Any() == true)
                {
                    var missingSkills = jobMatchResultObject.MissingSkills
                        .Select(skill => new MissingSkill
                        {
                            Id = Guid.NewGuid(),
                            Skill = skill,
                            JobMatchResultId = jobMatchResult.Id
                        })
                        .ToList();

                    await _context.MissingSkills
                        .AddRangeAsync(missingSkills, cancellationToken);
                }

                if (jobMatchResultObject.MatchedSkills?.Any() == true)
                {
                    var matchedSkills = jobMatchResultObject.MatchedSkills
                        .Select(skill => new MatchedSkill
                        {
                            Id = Guid.NewGuid(),
                            Skill = skill.Skill,
                            Confidence = skill.Confidence,
                            JobMatchResultId = jobMatchResult.Id
                        })
                        .ToList();

                    await _context.MatchedSkills
                        .AddRangeAsync(matchedSkills, cancellationToken);
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                
                return jobMatchResult.Id;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
