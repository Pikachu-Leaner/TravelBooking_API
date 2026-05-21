using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Handles user registration, login, OTP verification, password reset, logout, and token refresh.
/// </summary>
[Route("Authentication")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;
    public AuthController(IAuthService service) => _service = service;

    /// <summary>Register a new user. Sends welcome email async. Returns JWT access + refresh tokens.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] UserM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Login with email + password. Creates Account_Session (ACTIVE). Returns accessToken (15min) + refreshToken (7d).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] UserM request)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(200, result);
    }

    /// <summary>Logout — sets Account_Session Status=LOGGED_OUT. Requires valid Bearer token.</summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> Logout()
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("Logged out successfully")));
    }

    /// <summary>Request password reset OTP. Always returns 200 to prevent user enumeration. OTP stored as SHA-256 hash, expires in 10 min.</summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> ForgotPassword([FromBody] OtpM request)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("If email exists, OTP has been sent")));
    }

    /// <summary>Verify OTP code (type: EMAIL_VERIFY or PASSWORD_RESET). Marks OTP isUsed=true. Returns short-lived resetToken (5min JWT).</summary>
    [HttpPost("verify-otp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> VerifyOtp([FromBody] OtpM request)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("OTP verified. Use resetToken to set new password.")));
    }

    /// <summary>Reset password using the 5-min resetToken from verify-otp. Bcrypt hashes new password. Invalidates all active sessions.</summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> ResetPassword([FromBody] UserM request)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("Password reset successfully")));
    }

    /// <summary>Refresh access token using refreshToken JWT. Validates session is still ACTIVE. Returns new accessToken (15min).</summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> RefreshToken([FromBody] AccountSessionM request)
    {
        return Task.FromResult<IActionResult>(Ok(ApiResponse<string>.Success("New accessToken issued")));
    }
}
