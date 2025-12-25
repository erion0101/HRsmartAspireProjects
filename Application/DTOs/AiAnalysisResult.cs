using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AiAnalysisResult
    {
        public double OverallScore { get; set; }
        public SkillsSection Skills { get; set; } = new();
        public double ExperienceScore { get; set; }
        public double EducationScore { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;

       
    }

}
