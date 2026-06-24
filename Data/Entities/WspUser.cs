using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Entities
{
    public class WspUser
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; } = null!;
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? LastName { get; set; }
        public Guid EnterpriseId { get; set; }
        public Enterprise Enterprise { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public bool HasGlobalAccess { get; set; } = false;
        public ICollection<FileRecord> FileRecords { get; set; } = new List<FileRecord>();
        public ICollection<Property> Properties { get; set; } = new List<Property>();

    }
}
