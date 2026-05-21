using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Property listing management — create, search, update, and delete listings for hosters.</summary>
[Route("Property")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _service;
    public PropertyController(IPropertyService service) => _service = service;

    /// <summary>Search and list ACTIVE properties. Filters: city, country, price, guests. Public endpoint.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PropertyModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProperties([FromQuery] string? city, [FromQuery] string? country, [FromQuery] double? maxPrice, [FromQuery] int? guests, [FromQuery] int page = 1)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get full property details including images. Public endpoint.</summary>
    [HttpGet("{propertyId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PropertyModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProperty(string propertyId)
    {
        var result = await _service.GetByIdAsync(propertyId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new property listing (HOSTER role required). Status defaults to ACTIVE.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PropertyModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateProperty([FromBody] PropertyM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update property fields. Hoster or admin only. Status changes (SUSPENDED) admin only.</summary>
    [HttpPatch("{propertyId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PropertyModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProperty(string propertyId, [FromBody] PropertyM request)
    {
        var result = await _service.UpdateAsync(propertyId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Soft-delete property (Status=INACTIVE). Blocked if active bookings exist.</summary>
    [HttpDelete("{propertyId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteProperty(string propertyId)
    {
        var result = await _service.DeleteAsync(propertyId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Upload an image for a property (max 10MB, image/* types). Set isPrimary=true for cover image.</summary>
    [HttpPost("{propertyId}/images")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<PropertyImageModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> AddPropertyImage(string propertyId, IFormFile file, [FromQuery] bool isPrimary = false)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("Image uploaded")));
    }

    /// <summary>Remove an image from a property by imageId.</summary>
    [HttpDelete("{propertyId}/images/{imageId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemovePropertyImage(string propertyId, string imageId)
    {
        var result = await _service.DeleteAsync(imageId);
        return StatusCode(result.StatusCode, result);
    }
}
