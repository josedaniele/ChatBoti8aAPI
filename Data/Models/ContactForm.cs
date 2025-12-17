using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models
{
    public class ContactForm
    {
        public string Name { get; set; } = string.Empty;
        public string Town { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } 
        [Required]
        public string Message { get; set; }
    }
}
