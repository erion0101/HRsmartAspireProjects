using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public sealed record AIScoreDto(
            Guid ApplicationId,
            double OverallScore,
            double SkillsMatchPercentage,
            IEnumerable<string> MatchedSkills,
            IEnumerable<string> MissingSkills,
            double ExperienceScore,
            double EducationScore,
            string Summary,
            string Recommendation);
}
