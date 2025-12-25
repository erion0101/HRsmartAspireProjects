using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AiRecommendationsResult
    {
        public IReadOnlyCollection<AiRecommendedJob> RecommendedJobs { get; set; } =
            Array.Empty<AiRecommendedJob>();
    }
}
