

using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface IApplicationRepository
    {
        Task AddAsync(Application application, CancellationToken cancellationToken = default);
        Task<Application?> GetWithUserAndJobAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Application>> GetForJobAsync(Guid jobId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Application>> GetForCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);

        Task CreateaJobApplication(JobApplication jobApplication, CancellationToken cancellationToken);
        Task<bool> HasUserApplied(Guid jobId, Guid userId);

    }
}
