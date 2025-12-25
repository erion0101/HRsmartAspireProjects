using Domain.Entities;
using Domain.Interfaces;
using Infrastruction.dbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class JobTypeRepository : IJobTypeRepository
    {
        private readonly ApplicationDbContext _context;
        public JobTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddJobTypeAsync(JobType jobType, CancellationToken cancellationToken = default)
        {
            await _context.JobType.AddAsync(jobType, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
