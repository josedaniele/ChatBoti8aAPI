using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models.Enterprise
{
    public class EditEnterpriseDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Industry { get; set; }
    }
}
