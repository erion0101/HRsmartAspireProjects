using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public class GetJobList
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public DateTime PostedAt { get; set; }
        public string DepartamentName { get; set; }
        public string Location { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string JobTypeName { get; set; }
        public bool IsActive { get; set; }
    }
}
