using Domain.Entities;
using Domain.ValueObject;

namespace Domain.Interfaces
{
    public interface IJobAiResultRepository 
    {
        Task<Guid> AddAsync(JobAIResultObject jobMatchResultobject, CancellationToken cancellationToken);
    }
}