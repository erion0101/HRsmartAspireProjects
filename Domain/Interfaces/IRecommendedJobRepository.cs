using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{

    public interface IRecommendedJobRepository
    {
        Task ReplaceForCandidateAsync(Guid candidateId, IEnumerable<RecommendedJob> jobs, CancellationToken cancellationToken = default);
        Task<IEnumerable<RecommendedJob>> GetForCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);
    }

}
