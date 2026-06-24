namespace ChatBoti8aAPI.Data.Models.Property
{
    public class EditPropertyDto
    {
        public Guid Id { get; set; }
        public string Address { get; set; }
        public string? TgiAccountNumber { get; set; }
        public string? TgiManagementCode { get; set; }
        public Guid? WspUserId { get; set; }
    }
}
