namespace ChatBoti8aAPI.Data.Models.Notification
{
    public class NotificationPublicDto
    {
        public Guid Id { get; set; }

        public int DayOfMonth { get; set; }
        public bool IsRecurring { get; set; }
        public int? Periods { get; set; }
        public DateTime StartDate { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<NotificationRecipientDto> Recipients { get; set; } = new();
    }
}
