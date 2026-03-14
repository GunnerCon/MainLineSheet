using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;


namespace MainLineSheet.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly ILogger<NotificationHub> _logger;

        public NotificationHub(ILogger<NotificationHub> logger)
        {
            _logger = logger;
        }

        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }

        public override async Task OnConnectedAsync()
        {
            var role = Context.User?.FindFirst("role")?.Value;
            var accountId = Context.User?.FindFirst("uid")?.Value;

            if (!string.IsNullOrEmpty(accountId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{accountId}");
            }
            if (!string.IsNullOrEmpty(role))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, role);
            }
            await base.OnConnectedAsync();
        }
    }
}