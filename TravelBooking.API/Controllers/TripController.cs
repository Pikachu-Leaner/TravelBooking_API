using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Trip sharing — send invitations to co-travellers, accept or decline.
/// Accept creates a Co_Traveler record. Decline notifies the inviter async.
/// Invitation status flow: PENDING → ACCEPTED | DECLINED | EXPIRED.
/// </summary>
[Route("Trip-sharing")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class TripController : ControllerBase
{
    private readonly ITripSharingService _service;
    public TripController(ITripSharingService service) => _service = service;

    /// <summary>
    /// Send a trip invitation to a user by email. Only booking owner can invite.
    /// Checks for duplicate PENDING invite. Sends email async. Status=PENDING.
    /// </summary>
    [HttpPost("invitations")]
    [ProducesResponseType(typeof(ApiResponse<TripInvitationModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendInvitation([FromBody] TripInvitationM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Accept a trip invitation. Validates invitee email matches JWT user.
    /// On accept: Trip_Invitation.Status=ACCEPTED, inserts Co_Traveler record.
    /// Expired invitations return 400.
    /// </summary>
    [HttpPut("invitations/{invitationId}/accept")]
    [ProducesResponseType(typeof(ApiResponse<CoTravelerModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AcceptInvitation(string invitationId)
    {
        var result = await _service.UpdateAsync(invitationId, new TripInvitationM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Decline a trip invitation. Cannot decline if already ACCEPTED or EXPIRED.
    /// Sets Status=DECLINED. Notifies inviter async via email.
    /// </summary>
    [HttpPut("invitations/{invitationId}/decline")]
    [ProducesResponseType(typeof(ApiResponse<TripInvitationModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeclineInvitation(string invitationId, [FromBody] TripInvitationM request)
    {
        var result = await _service.UpdateAsync(invitationId, request);
        return StatusCode(result.StatusCode, result);
    }
}
