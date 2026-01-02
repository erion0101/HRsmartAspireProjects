using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;

namespace Domain.ValueObject
{
    public class JobAIResultObject
    {
        public Guid ApplicationId { get; set; }
        public double MatchScore { get; set; }
        public string Summary { get; set; }

        public List<string> MissingSkills { get; set; } = new List<string>();

        public List<MatchedSkillObject> MatchedSkills { get; set; } = new List<MatchedSkillObject>();

    }
}