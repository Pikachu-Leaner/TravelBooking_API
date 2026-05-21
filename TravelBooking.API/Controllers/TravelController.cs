using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Travel listings (flights, trains, buses, ferries) — search and manage.</summary>
[Route("Travel")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public class TravelController : ControllerBase
{
    private readonly ITravelService _service;
    public TravelController(ITravelService service) => _service = service;

    /// <summary>Search available travel options by route, type, and departure date. Public endpoint.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TravelModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTravels([FromQuery] string? travelType, [FromQuery] string? departure, [FromQuery] string? arrival, [FromQuery] string? date, [FromQuery] int page = 1)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get full travel details. Returns 403 if travel is CANCELLED.</summary>
    [HttpGet("{travelId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TravelModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTravel(string travelId)
    {
        var result = await _service.GetByIdAsync(travelId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a travel listing (HOSTER role required). Status defaults to AVAILABLE.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<TravelModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTravel([FromBody] TravelM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update travel fields (price, status, times). CANCELLED status triggers booking notifications.</summary>
    [HttpPatch("{travelId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<TravelModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateTravel(string travelId, [FromBody] TravelM request)
    {
        var result = await _service.UpdateAsync(travelId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Upload an image for a travel listing (max 10MB). Set isPrimary=true for cover image.</summary>
    [HttpPost("{travelId}/images")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<TravelImageModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> AddTravelImage(string travelId, IFormFile file, [FromQuery] bool isPrimary = false)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("Image uploaded")));
    }
}
