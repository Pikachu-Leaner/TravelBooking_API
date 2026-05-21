using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Threaded messaging between users and hosters with quick-reply templates.</summary>
[Route("Messaging")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class MessageController : ControllerBase
{
    private readonly IMessageService _service;
    public MessageController(IMessageService service) => _service = service;

    /// <summary>List all message threads the authenticated user participates in.</summary>
    [HttpGet("threads")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MessageThreadModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetThreads()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new message thread. At least 2 participants required. Returns existing thread if duplicate set.</summary>
    [HttpPost("threads")]
    [ProducesResponseType(typeof(ApiResponse<MessageThreadModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateThread([FromBody] MessageThreadM request)
    {
        var result = await _service.CreateAsync(new MessageM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get all messages in a thread (chronological). Marks unread messages as read for caller.</summary>
    [HttpGet("threads/{threadId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MessageModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMessages(string threadId)
    {
        var result = await _service.GetByIdAsync(threadId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Send a message in a thread. Sender must be a Thread_Participant. Optionally attach file URL.</summary>
    [HttpPost("threads/{threadId}")]
    [ProducesResponseType(typeof(ApiResponse<MessageModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendMessage(string threadId, [FromBody] MessageM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }
}
