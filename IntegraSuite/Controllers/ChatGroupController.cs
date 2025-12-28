using IntegraSuite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatGroupController : ControllerBase
    {
        private readonly ChatApiClient _chatApiClient;
        private readonly ILogger<ChatGroupController> _logger;

        public ChatGroupController(ChatApiClient chatApiClient, ILogger<ChatGroupController> logger)
        {
            _chatApiClient = chatApiClient;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGroups()
        {
            try
            {
                var groups = await _chatApiClient.GetAllGroupsAsync();
                return Ok(groups);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all groups");
                return StatusCode(500, new { message = "Error retrieving groups" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PostGroup([FromBody] object group)
        {
            try
            {
                var result = await _chatApiClient.PostGroupAsync(group);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting group");
                return StatusCode(500, new { message = "Error creating group" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroup(string id)
        {
            try
            {
                var result = await _chatApiClient.DeleteGroupAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting group");
                return StatusCode(500, new { message = "Error deleting group" });
            }
        }
    }
}

