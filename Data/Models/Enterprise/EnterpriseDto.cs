using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models.Enterprise
{
    public class EnterpriseDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string? TaxIdentifier { get; set; }

        [Required]
        [MaxLength(10)]
        public string? TaxIdentifierType { get; set; } = "CUIT";

        [MaxLength(3)]
        public string? CountryCode { get; set; } = "AR";

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Industry { get; set; }
    }
}
