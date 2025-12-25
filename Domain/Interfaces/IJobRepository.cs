using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface IJobRepository
    {
        Task AddAsync(AddJob job, CancellationToken cancellationToken = default);
        Task UpdateAsync(Job job, CancellationToken cancellationToken = default);
        Task DeleteAsync(Job job, CancellationToken cancellationToken = default);
        Task<GetJobLById> GetJobLById(Guid GuidId, CancellationToken token);
        Task<List<GetJobList>> GetJobList(CancellationToken token);
        
    }
}
