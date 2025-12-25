using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AiRecommendedJob
    {
        public Guid JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public double OverallFit { get; set; }
        public List<string> SkillsMatched { get; set; } = new();
        public List<string> SkillsMissing { get; set; } = new();
        public string Reason { get; set; } = string.Empty;
    }
}
