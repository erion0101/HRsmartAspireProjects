using HRsmartAspireProject.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string AccountType { get; set; }
        public string? LinkedIn { get; set; }

        public string? RefreshTokenUserAgent { get; set; }

        // Relations
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public string? RefreshTokenIp { get; set; }
        public CVFile? CVFile { get; set; }
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<RecommendedJob> RecommendedJobs { get; set; } = new List<RecommendedJob>();
    }
}
