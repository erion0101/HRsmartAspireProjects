using Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRsmartAspireProject.Domain.Entities
{
    public class JobMatchResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }
        public double MatchScore { get; set; }

        public string Summary { get; set; }

        public List<MatchedSkill> MatchedSkills { get; set; }

        public List<MissingSkill> MissingSkills { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Application Application { get; set; } = default!;
    }
}
