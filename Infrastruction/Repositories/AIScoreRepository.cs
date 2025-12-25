using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class AIScoreRepository : IAIScoreRepository
    {
        private readonly ApplicationDbContext _context;
        public AIScoreRepository(ApplicationDbContext context) => _context = context;

        public async Task AddAsync(AIScore score, CancellationToken cancellationToken = default)
        {
            await _context.AIScores.AddAsync(score, cancellationToken);
        }

        public Task<AIScore?> GetByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default) =>
            _context.AIScores.FirstOrDefaultAsync(s => s.ApplicationId == applicationId, cancellationToken);
    }

}
