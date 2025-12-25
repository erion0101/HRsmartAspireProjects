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
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ID { get; set; }
        public string CompanyName { get; set; }
        //public string CompanyEmail { get; set; }
        //public string CompanyPassword { get; set; }
        public string CompanyDescription { get; set; }
        public string CompanyWebURL { get; set; }
        public string CompanyAdress { get; set; }
        public int CompanyPostCode { get; set; }
        public Guid OwnerUserId { get; set; }
        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
