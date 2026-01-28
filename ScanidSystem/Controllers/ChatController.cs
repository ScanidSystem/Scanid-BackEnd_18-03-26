using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ScanidSystem.Controllers
{
    [Route("api/[controller]")]
    [Route("api/chat")]
    //[Authorize]
    //[ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        // GET: api/<ChatController>
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }


        [HttpPost("start")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Start([FromForm] StartConversationRequest request)
        {
            //if (request == null)
            //    return BadRequest("Invalid request");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //if (!long.TryParse(userIdClaim.Value, out var userId))
            //    return Unauthorized("Invalid UserId");

            var conversationId = await _chatService.StartConversationAsync(request);
            return Ok(new { conversationId });
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromForm] SendMessageRequest request)
        {
            //var userId = long.Parse(
            //    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            // uncomment this code 
            //if (conversationId == 0)
            //    return BadRequest("Invalid request");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //if (!long.TryParse(userIdClaim.Value, out var userId))
            //    return Unauthorized("Invalid UserId");

            await _chatService.SendMessageAsync(1, request);
            return Ok();
        }

        [HttpGet("messages/{conversationId}")]
        public async Task<IActionResult> Messages(
            long conversationId,
            int page = 1,
            int size = 20)
        {

            //if (conversationId == 0)
            //    return BadRequest("Invalid request");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //if (!long.TryParse(userIdClaim.Value, out var userId))
            //    return Unauthorized("Invalid UserId");

            return Ok(await _chatService.GetMessagesAsync(conversationId, page, size));
        }

        [HttpPost("read/{conversationId}")]
        public async Task<IActionResult> Read(long conversationId)
        {
            //var userId = long.Parse(
            //    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            // uncomment this code 
            //if (conversationId == 0)
            //    return BadRequest("Invalid request");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //if (!long.TryParse(userIdClaim.Value, out var userId))
            //    return Unauthorized("Invalid UserId");

            await _chatService.MarkReadAsync(conversationId, 1);
            return Ok();
        }

        [HttpDelete("messageDelete/{messageId}")]
        public async Task<IActionResult> Delete(long messageId)
        {
            //var userId = long.Parse(
            //    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            //if (messageId == 0)
            //    return BadRequest("Invalid request");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            //if (userIdClaim == null)
            //    return Unauthorized("UserId claim missing");

            //if (!long.TryParse(userIdClaim.Value, out var userId))
            //    return Unauthorized("Invalid UserId");

            await _chatService.DeleteMessageAsync(messageId, 1);
            return Ok();
        }
    }
}
