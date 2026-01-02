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
    public class MissingSkill
    {
        [Key]
        public Guid Id { get; set; }  

        public string Skill { get; set; }

        public Guid JobMatchResultId { get; set; }
        public JobMatchResult JobMatchResult { get; set; }
    }
}
