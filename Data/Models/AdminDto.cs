using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models
{
    public class AdminDto: UserDto
    {
        [Required]
        public Guid EnterpriseId { get; set; }
    }
}
