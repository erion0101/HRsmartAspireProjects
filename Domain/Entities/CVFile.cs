using Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRsmartAspireProject.Domain.Entities
{
    public class CVFile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string Location { get; set; }

        public byte[] CvFile { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; }
        public string FileType { get; set; }
        public Guid UserId { get; set; }  // <-- foreign key
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
