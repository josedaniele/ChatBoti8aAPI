namespace ChatBotAcaciaAPI.Data.Entities
{
    public class Admin : User
    {
        public Guid EnterpriseId { get; set; }
        public Enterprise Enterprise { get; set; } = null!;
    }
}
