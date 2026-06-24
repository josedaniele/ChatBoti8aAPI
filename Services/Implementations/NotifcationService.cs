using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly SystemContext _context;
        private readonly IWhatsAppService _whatsAppService;

        public NotificationService(SystemContext context, IWhatsAppService whatsAppService)
        {
            _context = context;
            _whatsAppService = whatsAppService;
        }

        public async Task<Guid> CreateAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification.Id;
        }

        public async Task<Notification?> GetByIdAsync(Guid id)
        {
            return await _context.Notifications
                .Include(n => n.Recipients)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<List<Notification>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.Recipients)
                .ToListAsync();
        }

        public async Task UpdateAsync(Notification notification)
        {
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            Notification entity = await _context.Notifications.FindAsync(id);
            if (entity == null) return;

            _context.Notifications.Remove(entity);
            await _context.SaveChangesAsync();
        }
        public async Task ProcessPendingNotificationsAsync(DateTime now)
        {
            int day = now.Day;

            List<Notification> notifications = await _context.Notifications
                .Include(n => n.Recipients)
                .Where(n =>
                    n.IsActive &&
                    n.DayOfMonth == day &&
                    n.StartDate <= now
                )
                .ToListAsync();

            foreach (Notification notification in notifications)
            {
                foreach (NotificationRecipient recipient in notification.Recipients)
                {
                    await _whatsAppService.SendTextAsync(
                        recipient.WhatsAppPhoneNumber,
                        notification.Message
                    );
                }

                if (!notification.IsRecurring)
                {
                    notification.IsActive = false;
                }

                if (notification.Periods.HasValue)
                {
                    notification.Periods--;

                    if (notification.Periods <= 0)
                        notification.IsActive = false;
                }
            }

            await _context.SaveChangesAsync();
        }


    }
}
