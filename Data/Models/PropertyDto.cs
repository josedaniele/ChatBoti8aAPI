using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models
{
    public class PropertyDto
    {
        [Required]
        public string Address { get; set; }
        public string? TgiAccountNumber { get; set; }
        public string? TgiManagementCode { get; set; }
        public Guid? WspUserId { get; set; }
    }
}
