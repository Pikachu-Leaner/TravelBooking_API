using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Referral link generation and tracking.
/// Each user gets one referral link (reuses existing PENDING).
/// Status: PENDING → COMPLETED (when referred user completes first booking) | EXPIRED.
/// </summary>
[Route("Promotions-referrals/referrals")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class ReferralController : ControllerBase
{
    private readonly IPromotionService _service;
    public ReferralController(IPromotionService service) => _service = service;

    /// <summary>List referrals initiated by the authenticated user including status and referral link.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReferralModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReferrals()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Generate a unique referral link for the authenticated user.
    /// If a PENDING referral already exists, returns the existing link.
    /// Slug = uuid + userId. Status=PENDING until referred user completes first booking.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ReferralModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateReferral()
    {
        var result = await _service.CreateAsync(new PromotionM());
        return StatusCode(result.StatusCode, result);
    }
}
