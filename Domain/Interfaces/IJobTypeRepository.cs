using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IJobTypeRepository
    {
        Task AddJobTypeAsync(JobType jobType, CancellationToken cancellationToken = default);
        Task<List<JobType>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
