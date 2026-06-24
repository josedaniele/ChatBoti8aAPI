namespace ChatBoti8aAPI.Data.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public string Address { get; set; }
        public string? TgiAccountNumber { get; set; }
        public string? TgiManagementCode { get; set; }
        public Guid? WspUserId { get; set; }
        public WspUser? WspUser { get; set; }
        public Guid EnterpriseId { get; set; }
        public Enterprise Enterprise { get; set; } = null!;
    }
}
