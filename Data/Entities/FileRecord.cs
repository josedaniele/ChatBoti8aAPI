using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Entities
{
    public class FileRecord
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } =  null!;
        [Required]
        public Guid EnterpriseId { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public Enterprise Enterprise { get; set; } = null!;
        public string? Md5Checksum { get; set; }
        public string? PhoneNumber { get; set; }
        public WspUser? WspUser { get; set; }


    }
}
