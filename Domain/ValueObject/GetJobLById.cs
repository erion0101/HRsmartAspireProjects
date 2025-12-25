using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public class GetJobLById
    {
        public string CompanyName { get; set; }
        public string CompanyDescription { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string EmploymentType { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsActive { get; set; }
        public string DepartamentiName { get; set; }
        public string JobTypeName { get; set; }
        public string RoleDescription { get; set; }
        public string Requirements { get; set; }
        public string Accountability { get; set; }
        public string PreferredQualifications { get; set; }
        public string Benefits { get; set; }
    }
}
