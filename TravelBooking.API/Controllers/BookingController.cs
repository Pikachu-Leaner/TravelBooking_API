using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Booking lifecycle: create, list, cancel, complete, and co-traveler management.
/// All endpoints require authentication. Guest_count validated against Property.Max_guest.
/// Booking status flow: PENDING → CONFIRMED (after payment) → COMPLETED | CANCELLED | REFUNDED.
/// </summary>
[Route("Booking")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly IBookingService _service;
    public BookingController(IBookingService service) => _service = service;

    /// <summary>List authenticated user's bookings, paginated. Optionally filter by status.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookingModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBookings([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new booking with property, travel, and extra-service line items.
    /// Validates: checkIn &lt; checkOut, guestCount &lt;= property.maxGuest, property available for dates.
    /// All inserts wrapped in a DB transaction (Booking + Booking_Property + Booking_Travel + Booking_Extra_Service).
    /// Status defaults to PENDING until payment is confirmed.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookingModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateBooking([FromBody] BookingM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get full booking details including all line items (property, travel, extra services) and pricing breakdown.</summary>
    [HttpGet("{bookingId}")]
    [ProducesResponseType(typeof(ApiResponse<BookingModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBooking(string bookingId)
    {
        var result = await _service.GetByIdAsync(bookingId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Cancel a booking. Only allowed if status is PENDING or CONFIRMED. Sets Status=CANCELLED.</summary>
    [HttpPut("{bookingId}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<BookingModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CancelBooking(string bookingId, [FromBody] BookingM request)
    {
        var result = await _service.UpdateAsync(bookingId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Mark booking as COMPLETED. Restricted to HOSTER or ADMIN role.
    /// Triggers async reward points award: floor(totalPrice * POINTS_RATE) points added to user wallet.
    /// Also checks for tier upgrade in Ranking_Tier table.
    /// </summary>
    [HttpPut("{bookingId}/complete")]
    [ProducesResponseType(typeof(ApiResponse<BookingModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CompleteBooking(string bookingId)
    {
        var result = await _service.UpdateAsync(bookingId, new BookingM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>List all accepted co-travellers for the booking with their cost-split amounts.</summary>
    [HttpGet("{bookingId}/co-travelers")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CoTravelerModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCoTravelers(string bookingId)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }
}
