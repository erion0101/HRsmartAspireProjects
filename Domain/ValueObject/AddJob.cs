using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public class AddJob
    {
        public Guid JobId { get; set; }
        public Guid CompanyID { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string EmploymentType { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsActive { get; set; }
        public Guid DepartamentId { get; set; }
        public Guid JobTypeId { get; set; }
        public Guid DescriptionId { get; set; }
        public Description Description { get; set; }

    }
}
