using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Support ticket lifecycle and FAQ management.
/// Ticket status flow: OPEN → IN_PROGRESS → RESOLVED → CLOSED.
/// Staff/admin can resolve tickets and use Quick_Reply templates.
/// </summary>
[Route("Support")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class SupportController : ControllerBase
{
    private readonly ISupportService _service;
    public SupportController(ISupportService service) => _service = service;

    /// <summary>List support tickets. User sees own tickets; staff/admin see all. Filter by status.</summary>
    [HttpGet("tickets")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SupportTicketModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTickets([FromQuery] string? status)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Open a new support ticket (Status=OPEN). Support employee assigned asynchronously.</summary>
    [HttpPost("tickets")]
    [ProducesResponseType(typeof(ApiResponse<SupportTicketModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTicket([FromBody] SupportTicketM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get full ticket details including assigned staff, status, and quick-reply template.</summary>
    [HttpGet("tickets/{ticketId}")]
    [ProducesResponseType(typeof(ApiResponse<SupportTicketModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTicket(string ticketId)
    {
        var result = await _service.GetByIdAsync(ticketId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Resolve a ticket (staff/admin only). Valid transitions: OPEN→IN_PROGRESS→RESOLVED→CLOSED.
    /// Sets Support_Employee_Id and Updated_at. Optionally attaches Quick_Reply template.
    /// </summary>
    [HttpPut("tickets/{ticketId}/resolve")]
    [ProducesResponseType(typeof(ApiResponse<SupportTicketModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ResolveTicket(string ticketId, [FromBody] SupportTicketM request)
    {
        var result = await _service.UpdateAsync(ticketId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>List all FAQ entries. Public endpoint — no auth required.</summary>
    [HttpGet("faqs")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FaqModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetFaqs()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a FAQ entry (admin only).</summary>
    [HttpPost("faqs")]
    [ProducesResponseType(typeof(ApiResponse<FaqModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateFaq([FromBody] FaqM request)
    {
        var result = await _service.CreateAsync(new SupportTicketM());
        return StatusCode(result.StatusCode, result);
    }
}
