using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models.Notification
{
    public class CreateNotificationDto
    {
        [Range(1, 28, ErrorMessage = "El dia del mes debe estar entre 1 y 28")]
        public int DayOfMonth { get; set; }

        public bool IsRecurring { get; set; } = false;

        [Range(1, int.MaxValue, ErrorMessage = "El periodo debe ser mayor a 0")]
        public int? Periods { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El mensaje es obligatorio")]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        [MinLength(1, ErrorMessage = "Debe haber al menos un destinatario")]
        public List<Guid> WspUserIds { get; set; } = new();
    }
}
