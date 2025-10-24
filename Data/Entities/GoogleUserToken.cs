using System.ComponentModel.DataAnnotations.Schema;

namespace ChatBoti8aAPI.Data.Entities
{
    public class GoogleUserToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid EnterpriseID { get; set; }
        [ForeignKey(nameof(EnterpriseID))]
        public Enterprise Enterprise { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime AccessTokenExpiresAt { get; set; }
    }
}
