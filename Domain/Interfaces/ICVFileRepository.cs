

using HRsmartAspireProject.Domain.Entities;

namespace HRsmartAspireProject.Domain.Interfaces
{
    public interface ICVFileRepository
    {
        Task<CVFile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task AddOrUpdateAsync(CVFile file, CancellationToken cancellationToken = default);
    }
}
