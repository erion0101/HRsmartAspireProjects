using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _context;
        public ApplicationRepository(ApplicationDbContext context) => _context = context;

        public async Task AddAsync(Application application, CancellationToken cancellationToken = default)
        {
            await _context.Applications.AddAsync(application, cancellationToken);
        }

        public Task<Application?> GetWithUserAndJobAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Applications
                .Include(a => a.User)
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<IEnumerable<Application>> GetForJobAsync(Guid jobId, CancellationToken cancellationToken = default) =>
            await _context.Applications
                .Include(a => a.AIScore)
                .Where(a => a.JobId == jobId)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Application>> GetForCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default) =>
            await _context.Applications
                .Include(a => a.AIScore)
                .Where(a => a.UserId == candidateId)
                .ToListAsync(cancellationToken);

        public async Task CreateaJobApplication(JobApplication jobApplication, CancellationToken cancellationToken)
        {
            var application = new Application
            {
                Id = jobApplication.Id,
                UserId = jobApplication.UserId,
                JobId = jobApplication.JobId,
                AppliedAt = jobApplication.AppliedAt,
                Status = jobApplication.Status
            };
            await _context.Applications.AddAsync(application, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> HasUserApplied(Guid jobId, Guid userId)=>
            await _context.Applications.FirstOrDefaultAsync(a => a.JobId == jobId && a.UserId == userId) != null;
    }

}
