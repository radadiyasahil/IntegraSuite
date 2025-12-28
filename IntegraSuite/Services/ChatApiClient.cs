using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace IntegraSuite.Services
{
    public class ChatApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly ILogger<ChatApiClient> _logger;

        public ChatApiClient(HttpClient httpClient, IConfiguration configuration, ILogger<ChatApiClient> logger)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ChatApp:BaseUrl"] ?? "http://localhost:5000";
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            _logger = logger;
        }

        // Message endpoints
        public async Task<List<object>> GetAllMessagesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/message/getAllMessages");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<object>>() ?? new List<object>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all messages from ChatApp");
                throw;
            }
        }

        public async Task<List<string>> GetAllChatUsersAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/message?userId={userId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat users from ChatApp");
                throw;
            }
        }

        public async Task<List<object>> GetMessagesByGroupIdAsync(string groupId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/message/getMessagesByGroupId?groupId={groupId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<object>>() ?? new List<object>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting messages by group ID from ChatApp");
                throw;
            }
        }

        public async Task<List<object>> GetReceivedMessagesAsync(string receiverId, string loginUserId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/message/receivedMessage?receiverID={receiverId}&LoginUserId={loginUserId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<object>>() ?? new List<object>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting received messages from ChatApp");
                throw;
            }
        }

        public async Task<bool> PostMessageAsync(object message)
        {
            try
            {
                var json = JsonSerializer.Serialize(message);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/message", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting message to ChatApp");
                throw;
            }
        }

        public async Task DeleteMessageAsync(string id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/message?id={id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting message from ChatApp");
                throw;
            }
        }

        // Group endpoints
        public async Task<List<object>> GetAllGroupsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/group");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<object>>() ?? new List<object>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all groups from ChatApp");
                throw;
            }
        }

        public async Task<bool> PostGroupAsync(object group)
        {
            try
            {
                var json = JsonSerializer.Serialize(group);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/group", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting group to ChatApp");
                throw;
            }
        }

        public async Task<bool> DeleteGroupAsync(string id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/group/deleteGroup?id={id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting group from ChatApp");
                throw;
            }
        }
    }
}

