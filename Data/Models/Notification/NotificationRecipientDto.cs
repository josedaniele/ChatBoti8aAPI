namespace ChatBoti8aAPI.Data.Models.Notification
{
    public class NotificationRecipientDto
    {
        public Guid WspUserId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
