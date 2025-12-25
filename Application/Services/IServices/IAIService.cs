using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.IServices
{
    public interface IAIService
    {
        Task<AiAnalysisResult> AnalyzeCvAsync(
            byte[] cvFilePath,
            string jobDescription,
            CancellationToken cancellationToken = default);

        Task<AiRecommendationsResult> GetRecommendedJobsAsync(
            byte[] cvFilePath,
            IEnumerable<(Guid JobId, string Title, string Description)> jobs,
            CancellationToken cancellationToken = default);
    }
}
