using Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRsmartAspireProject.Domain.Entities
{
    public class RecommendedJob
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid CandidateId { get; set; }
        public Guid JobId { get; set; }
        public double OverallFit { get; set; }
        public string MatchedSkillsJson { get; set; } = "[]";
        public string MissingSkillsJson { get; set; } = "[]";
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Candidate { get; set; }
        public Job Job { get; set; } = default!;
    }
}
