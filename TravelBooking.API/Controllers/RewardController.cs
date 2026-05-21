using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Reward points and loyalty tier management.
/// Points are awarded automatically when a booking is COMPLETED (async event handler).
/// Tier upgrades are checked against Ranking_Tier.Required_points after each award.
/// </summary>
[Route("Rewards-ranking")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class RewardController : ControllerBase
{
    private readonly IEngagementService _service;
    public RewardController(IEngagementService service) => _service = service;

    /// <summary>
    /// Get authenticated user's reward points, current tier, and points needed for next tier.
    /// Joins Reward_Point with Ranking_Tier. Returns default (0 points, no tier) if wallet not yet created.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<RewardPointModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetRewards()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }
}
