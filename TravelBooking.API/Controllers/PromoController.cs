using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Promotion code management and application.
/// Validates active date range, usage limits, and minimum order amount.
/// Discount types: PERCENT or FIXED.
/// </summary>
[Route("Promotions-referrals/promotions")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class PromoController : ControllerBase
{
    private readonly IPromotionService _service;
    public PromoController(IPromotionService service) => _service = service;

    /// <summary>List active promotions. Admins see all; users see only active within-date promos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PromotionModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPromotions()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Apply a promo code to a PENDING booking.
    /// Validates: code exists + active + within dates + used_count &lt; max_uses + booking.total >= min_order.
    /// Atomically increments Used_count and reduces Booking.Total_price.
    /// </summary>
    [HttpPost("apply")]
    [ProducesResponseType(typeof(ApiResponse<PromotionModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ApplyPromo([FromBody] PromotionM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new promotion code (admin only). Promo_code must be unique.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PromotionModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreatePromotion([FromBody] PromotionM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }
}
