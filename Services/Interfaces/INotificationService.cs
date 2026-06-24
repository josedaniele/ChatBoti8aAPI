using ChatBoti8aAPI.Data.Entities;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface INotificationService
    {
        Task<Guid> CreateAsync(Notification notification);
        Task<Notification?> GetByIdAsync(Guid id);
        Task<List<Notification>> GetAllAsync();
        Task UpdateAsync(Notification notification);
        Task DeleteAsync(Guid id);

        Task ProcessPendingNotificationsAsync(DateTime now);
    }
}
