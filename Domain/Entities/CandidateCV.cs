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
    public class CandidateCV
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string CandidateName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LinkedIn { get; set; }
        public string Location { get; set; }

        public byte[] CvFile { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }

        public Guid UserID { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
