using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Data.Models
{
    public class WspUserPublicDto
    {
        public string PhoneNumber { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public Guid EnterpriseId { get; set; }
        public string EnterpriseName { get; set; }


    }
}
