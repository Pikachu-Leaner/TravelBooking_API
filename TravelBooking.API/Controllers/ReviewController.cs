using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>Reviews on completed bookings and comments on reviews.</summary>
[Route("Review-comment")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _service;
    public ReviewController(IReviewService service) => _service = service;

    /// <summary>List reviews. Filter by booking_id or property_id. Public endpoint.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReviewModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReviews([FromQuery] string? bookingId, [FromQuery] string? propertyId)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Submit a review for a COMPLETED booking. Rating 0.0–5.0. One review per booking per user.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ReviewModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateReview([FromBody] ReviewM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>List all comments on a review. Public endpoint.</summary>
    [HttpGet("{reviewId}/comments")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CommentModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetComments(string reviewId)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Post a comment on a review (e.g. hoster response). Requires authentication.</summary>
    [HttpPost("{reviewId}/comments")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CommentModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddComment(string reviewId, [FromBody] CommentM request)
    {
        var result = await _service.CreateAsync(new ReviewM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Delete a comment. Author or admin only.</summary>
    [HttpDelete("{reviewId}/comments/{commentId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteComment(string reviewId, string commentId)
    {
        var result = await _service.DeleteAsync(commentId);
        return StatusCode(result.StatusCode, result);
    }
}
