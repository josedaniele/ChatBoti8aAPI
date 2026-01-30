using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models
{
    public class ContactForm
    {
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        [StringLength(100)]
        public string Town { get; set; } = string.Empty;
        [StringLength(100)]
        public string State { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } 
        [Required]
        [StringLength(2000, MinimumLength = 10)]
        public string Message { get; set; }
    }
}
