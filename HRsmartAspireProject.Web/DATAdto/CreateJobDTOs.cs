namespace HRsmartAspireProject.Web.DATAdto
{
    public class CompanyInfoDTO
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
    }

    public class JobTypeItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class DepartmentItem
    {
        public Guid Id { get; set; }
        public string DepartamentName { get; set; } = string.Empty;
        
        public string Name => DepartamentName;
    }

    public class CreateJobRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsActive { get; set; }
        public Guid CompanyID { get; set; }
        public Guid DepartamentId { get; set; }
        public Guid JobTypeId { get; set; }
        public DescriptionRequest Description { get; set; } = new();
    }

    public class DescriptionRequest
    {
        public string RoleDescription { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Accountability { get; set; } = string.Empty;
        public string PreferredQualifications { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
    }
}
