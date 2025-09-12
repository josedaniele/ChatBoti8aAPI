using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Data.Models
{
    public class WspUserDto
    {
        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; } = null!;
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? LastName { get; set; }
        [Required]
        public Guid EnterpriseId { get; set; }
    }
}
