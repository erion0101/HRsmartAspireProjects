using Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRsmartAspireProject.Domain.Entities
{
    public class Job
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CompanyID { get; set; }
        public string Title { get; set; } = string.Empty;
        public Guid DepartamentId { get; set; }
        public string Location { get; set; } = string.Empty;
        public Guid JobTypeId { get; set; }
        public string EmploymentType { get; set; } = "Full-time";
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public Guid DescriptionId { get; set; }
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public JobType JobType { get; set; }
        public Description Description { get; set; }
        public Departament Departament { get; set; }
        public Company Company { get; set; }
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
