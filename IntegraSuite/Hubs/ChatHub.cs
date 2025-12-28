using Microsoft.AspNetCore.SignalR;

namespace IntegraSuite.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(object message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message);
        }

        public async Task JoinGroup(string groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId);
        }

        public async Task LeaveGroup(string groupId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupId);
        }

        public async Task SendMessageToGroup(string groupId, object message)
        {
            await Clients.Group(groupId).SendAsync("ReceiveMessage", message);
        }

        public async Task SendMessageToUser(string userId, object message)
        {
            await Clients.User(userId).SendAsync("ReceiveMessage", message);
        }
    }
}

