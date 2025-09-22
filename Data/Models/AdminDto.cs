using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Data.Models
{
    public class AdminDto: UserDto
    {
        [Required]
        public Guid EnterpriseId { get; set; }
    }
}
