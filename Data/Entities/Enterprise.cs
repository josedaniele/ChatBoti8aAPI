using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Entities
{
    public class Enterprise
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        public string Name { get; set; } =null!;

        public string? TaxIdentifier { get; set; }

        public string? TaxIdentifierType { get; set; } = "CUIT";

        public string? CountryCode { get; set; } = "AR";
        
        public string? Address { get; set; }

        public string? Industry { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        public ICollection<Admin> Admins { get; set; } = new List<Admin>();
        public ICollection<WspUser> WspUsers { get; set; } = new List<WspUser>();
        public ICollection<FileRecord> Files { get; set; } = new List<FileRecord>();
        public ICollection<Property> Properties { get; set; } = new List<Property>();
        public GoogleUserToken? GoogleUserToken { get; set; }
        public GoogleDriveFolder? GoogleDriveFolder { get; set; }
    }
}
