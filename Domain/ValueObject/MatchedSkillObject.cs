using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace HRsmartAspireProject.Domain.Entities
{
    public class MatchedSkillObject
    {
       public string Skill { get; set; }
       public double Confidence { get; set; }

    }
}