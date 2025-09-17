using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Data.Models
{
    public class WspUserPublicDto:WspUserDto
    {
        public Guid EnterpriseId { get; set; }
        public string EnterpriseName { get; set; }


    }
}
