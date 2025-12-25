
using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface IAIScoreRepository
    {
        Task AddAsync(AIScore score, CancellationToken cancellationToken = default);
        Task<AIScore?> GetByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    }
}
