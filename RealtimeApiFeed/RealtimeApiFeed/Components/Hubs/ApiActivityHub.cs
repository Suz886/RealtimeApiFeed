using Microsoft.AspNetCore.SignalR;

namespace RealtimeApiFeed.Components.Hubs
{
    public class ApiActivityHub : Hub
    {
        public async Task JoinActivityFeed()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "ApiActivity");
        }
    }
}