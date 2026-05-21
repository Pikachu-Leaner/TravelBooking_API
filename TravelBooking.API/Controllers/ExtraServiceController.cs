using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Add-on services offered by hosters — tours, transfers, meals, etc.</summary>
[Route("Extra-services")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public class ExtraServiceController : ControllerBase
{
    private readonly IExtraServiceService _service;
    public ExtraServiceController(IExtraServiceService service) => _service = service;

    /// <summary>List all ACTIVE extra services. Filter by hosterId or serviceType. Public endpoint.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ExtraServiceModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetExtraServices([FromQuery] string? hosterId, [FromQuery] string? serviceType)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get a specific extra service. Returns 403 if INACTIVE.</summary>
    [HttpGet("{serviceId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ExtraServiceModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetExtraService(string serviceId)
    {
        var result = await _service.GetByIdAsync(serviceId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create an add-on service (HOSTER role required).</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ExtraServiceModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateExtraService([FromBody] ExtraServiceM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update service details or status. Hoster-owned only.</summary>
    [HttpPatch("{serviceId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ExtraServiceModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateExtraService(string serviceId, [FromBody] ExtraServiceM request)
    {
        var result = await _service.UpdateAsync(serviceId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Soft-delete service (Status=INACTIVE). Blocked if referenced in active bookings.</summary>
    [HttpDelete("{serviceId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteExtraService(string serviceId)
    {
        var result = await _service.DeleteAsync(serviceId);
        return StatusCode(result.StatusCode, result);
    }
}
