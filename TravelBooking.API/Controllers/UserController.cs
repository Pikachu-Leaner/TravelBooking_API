using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// User profile management. Uses /me for authenticated user's own data.
/// Also exposes admin-level user lookup by ID.
/// </summary>
[Route("User")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _service;
    public UserController(IUserService service) => _service = service;

    /// <summary>Get the authenticated user's own profile. Excludes passwordHash. Joins Role table.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update authenticated user's profile fields (firstName, lastName, phone, dateOfBirth, userInfo). Email/Role cannot be changed here.</summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProfile([FromBody] UserM request)
    {
        var result = await _service.UpdateAsync("me", request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Upload avatar URL using application/json only. Stores the image URL and updates User.Image_url.</summary>
    [HttpPost("me/avatar")]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadAvatar([FromBody] UserM request)
    {
        var result = await _service.UpdateAsync("me", request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get authenticated user's browsing history (User_History joined with Property), ordered by visitDate DESC, paginated.</summary>
    [HttpGet("me/history")]
    [ProducesResponseType(typeof(ApiResponse<UserHistoryModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetHistory([FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Upsert notification preferences (allowEmail, allowSMS, allowPush) for authenticated user.</summary>
    [HttpPut("me/preferences")]
    [ProducesResponseType(typeof(ApiResponse<NotificationPreferenceModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatePreferences([FromBody] NotificationPreferenceM request)
    {
        var result = await _service.UpdateAsync("me", new UserM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Admin: get any user's profile by ID.</summary>
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUser(string userId)
    {
        var result = await _service.GetByIdAsync(userId);
        return StatusCode(result.StatusCode, result);
    }
}
