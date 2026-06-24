namespace ChatBoti8aAPI.Data.Entities
{
    public class NotificationRecipient
    {
        public Guid Id { get; set; }

        public Guid NotificationId { get; set; }
        public Notification Notification { get; set; }
        public Guid WspUserId { get; set; }
        public WspUser WspUser { get; set; }
        public string WhatsAppPhoneNumber { get; set; } = string.Empty;
    }
}
