using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models.WspUser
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
        public bool HasGlobalAccess { get; set; } = false;
    }
}
