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
    public class RecommendedJobRepository : IRecommendedJobRepository
    {
        private readonly ApplicationDbContext _context;
        public RecommendedJobRepository(ApplicationDbContext context) => _context = context;

        public async Task ReplaceForCandidateAsync(Guid candidateId, IEnumerable<RecommendedJob> jobs, CancellationToken cancellationToken = default)
        {
            var existing = _context.RecommendedJobs.Where(r => r.CandidateId == candidateId);
            _context.RecommendedJobs.RemoveRange(existing);
            await _context.RecommendedJobs.AddRangeAsync(jobs, cancellationToken);
        }

        public async Task<IEnumerable<RecommendedJob>> GetForCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default) =>
            await _context.RecommendedJobs
                .Include(r => r.Job)
                .Where(r => r.CandidateId == candidateId)
                .ToListAsync(cancellationToken);
    }
}
