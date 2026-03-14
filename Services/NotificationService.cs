using MainLineSheet.Data;
//using MainLineSheet.DTOs;
using MainLineSheet.Hubs;
using MainLineSheet.Models;
using MainLineSheet.Data;
using MainLineSheet.Hubs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Services
{
    public class NotificationService
    {
        private readonly AppDBContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<Notification> _logger;

        public NotificationService(AppDBContext context, IHubContext<NotificationHub> hubContext, ILogger<Notification> logger)
        {
            _context = context;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<Notification> CreateNotificationAsync(string type, 
                                                                string typeSheet,
                                                                int sheetId,
                                                                string message,
                                                                int accountId)
        {
            var notification = new Notification
            {
                Message = message,
                Type = type,
                AccountId = accountId,
                CreatedAt = TimeHelper.NowVietnam(),
                TypeSheet = typeSheet,
                SheetId = sheetId
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            // 🔔 Gửi realtime qua SignalR
            if (accountId != 0)
            {
                _logger.LogInformation("📢 Sending notification to user-{AccountId}: {Message}", accountId, message);

                await _hubContext.Clients.Group($"user-{accountId}")
                    .SendAsync("ReceiveNotification", notification);

                _logger.LogInformation("✅ Notification sent to user-{AccountId}", accountId);
            }
            else
            {
                _logger.LogInformation("📢 Sending notification to ALL: {Message}", message);

                await _hubContext.Clients.All
                    .SendAsync("ReceiveNotification", notification);

                _logger.LogInformation("✅ Notification sent to ALL");
            }

            return notification;
        }

        public async Task<List<Notification>> GetNotificationsByUserAsync(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return new List<Notification>();

            return await _context.Notifications
                .Where(n => n.AccountId == accountId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Notification>> GetUnreadNotificationsAsync(int accountId)
        {
            return await _context.Notifications
                .Where(n => n.AccountId == accountId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);

            if (notification == null)
                return false;

            notification.IsRead = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int accountId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.AccountId == accountId);

            if (notification == null) return false;

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }
         
        public async Task MarkAllAsReadAsync(int accountId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.AccountId == accountId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteNotificationAsync(int accountid, int notificationid)
        {
            var noti = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationid && n.AccountId == accountid);

            if (noti == null) return false;

            _context.Notifications.Remove(noti);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAllNotificationsAsync(int accountId)
        {
            var notis = await _context.Notifications
                .Where(n => n.AccountId == accountId)
                .ToListAsync();

            _context.Notifications.RemoveRange(notis);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
