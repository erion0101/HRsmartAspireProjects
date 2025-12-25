using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public sealed record RecommendedJobDto(
            Guid JobId,
            string Title,
            double OverallFit,
            IEnumerable<string> SkillsMatched,
            IEnumerable<string> SkillsMissing,
            string Reason);
}
