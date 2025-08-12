using Logistics.Datas;
using Logistics.Models;
using Logistics.Service.Interfaces;

namespace Logistics.Service
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateNotificationAsync(int userId, string message)
        {
            var noti = new Notifications
            {
                UserId = userId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(noti);
            await _context.SaveChangesAsync();
        }
    }
}
