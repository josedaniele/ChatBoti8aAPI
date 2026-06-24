namespace ChatBoti8aAPI.Data.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }

        public int DayOfMonth { get; set; }

        public bool IsRecurring { get; set; }

        public int? Periods { get; set; }

        public DateTime StartDate { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<NotificationRecipient> Recipients { get; set; } = new();

        public bool IsActive { get; set; } = true;
    }
}
