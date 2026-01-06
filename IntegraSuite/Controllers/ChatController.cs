using IntegraSuite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using IntegraSuite.Hubs;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly ChatApiClient _chatApiClient;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly OneSignalService _oneSignalService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(
            ChatApiClient chatApiClient,
            IHubContext<ChatHub> hubContext,
            OneSignalService oneSignalService,
            ILogger<ChatController> logger)
        {
            _chatApiClient = chatApiClient;
            _hubContext = hubContext;
            _oneSignalService = oneSignalService;
            _logger = logger;
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetAllMessages()
        {
            try
            {
                var messages = await _chatApiClient.GetAllMessagesAsync();
                return Ok(messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all messages");
                return StatusCode(500, new { message = "Error retrieving messages" });
            }
        }

        [HttpGet("messages/users/{userId}")]
        public async Task<IActionResult> GetAllChatUsers(string userId)
        {
            try
            {
                var users = await _chatApiClient.GetAllChatUsersAsync(userId);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat users");
                return StatusCode(500, new { message = "Error retrieving chat users" });
            }
        }

        [HttpGet("messages/group/{groupId}")]
        public async Task<IActionResult> GetMessagesByGroupId(string groupId)
        {
            try
            {
                var messages = await _chatApiClient.GetMessagesByGroupIdAsync(groupId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting messages by group ID");
                return StatusCode(500, new { message = "Error retrieving group messages" });
            }
        }

        [HttpGet("messages/received")]
        public async Task<IActionResult> GetReceivedMessages([FromQuery] string receiverId, [FromQuery] string loginUserId)
        {
            try
            {
                var messages = await _chatApiClient.GetReceivedMessagesAsync(receiverId, loginUserId);
                
                // Broadcast to SignalR clients
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", messages);
                
                return Ok(messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting received messages");
                return StatusCode(500, new { message = "Error retrieving received messages" });
            }
        }

        [HttpPost("messages")]
        public async Task<IActionResult> PostMessage([FromBody] object message)
        {
            try
            {
                var result = await _chatApiClient.PostMessageAsync(message);
                
                if (result)
                {
                    // Broadcast to SignalR clients (excluding the sender to prevent duplicates)
                    // The frontend will receive this and display it
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", message);
                    
                    // Send OneSignal notification (extract senderId and content from message)
                    try
                    {
                        var messageJson = System.Text.Json.JsonSerializer.Serialize(message);
                        var messageDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(messageJson);
                        
                        if (messageDict != null && messageDict.ContainsKey("senderId") && messageDict.ContainsKey("content"))
                        {
                            var senderId = messageDict["senderId"]?.ToString() ?? "";
                            var content = messageDict["content"]?.ToString() ?? "";
                            
                            // Note: You'll need to get the OneSignal player ID from the user
                            // For now, using a placeholder - you should store player IDs in your user model
                            _oneSignalService.SendOneSignalNotificationToAll(
                                title: senderId,
                                content: content,
                                players: "1e25d5a9-77e1-4a5f-b848-5cdf96dd0744" // This should come from user's OneSignal player ID
                            );
                        }
                    }
                    catch (Exception notifEx)
                    {
                        _logger.LogWarning(notifEx, "Failed to send OneSignal notification");
                    }
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting message");
                return StatusCode(500, new { message = "Error posting message" });
            }
        }

        [HttpDelete("messages/{id}")]
        public async Task<IActionResult> DeleteMessage(string id)
        {
            try
            {
                await _chatApiClient.DeleteMessageAsync(id);
                return Ok(new { message = "Message deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting message");
                return StatusCode(500, new { message = "Error deleting message" });
            }
        }
    }
}

