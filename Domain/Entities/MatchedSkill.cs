using HRsmartAspireProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class MatchedSkill
    {
        [Key]
        public Guid Id { get; set; }  // Primary Key

        public string Skill { get; set; }
        public double Confidence { get; set; }

        // Foreign Key
        public Guid JobMatchResultId { get; set; }
        public JobMatchResult JobMatchResult { get; set; }
    }
}
