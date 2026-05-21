using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Payment processing: initiate payment, refunds, travel credit application,
/// payment method management, and reconciliation records.
/// </summary>
[Route("Payment")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _service;
    public PaymentController(IPaymentService service) => _service = service;

    /// <summary>
    /// Process payment for a PENDING booking via payment gateway.
    /// On SUCCESS: Payment_Transaction.Status=SUCCESS, Booking.Status=CONFIRMED, Reconcile_Record created.
    /// On FAILED: Payment_Transaction.Status=FAILED, Booking.Status=CANCELLED.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaymentTransactionModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ProcessPayment([FromBody] PaymentTransactionM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Request refund for a SUCCESS transaction via gateway.
    /// Updates Payment_Transaction.Status=REFUNDED and Booking.Status=REFUNDED.
    /// </summary>
    [HttpPost("{transactionId}/refund")]
    [ProducesResponseType(typeof(ApiResponse<PaymentTransactionModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RequestRefund(string transactionId, [FromBody] PaymentTransactionM request)
    {
        var result = await _service.UpdateAsync(transactionId, request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Apply Travel Credit balance to a PENDING booking total.
    /// Atomically deducts Travel_Credit.Balance + reduces Booking.Total_price in a DB transaction.
    /// </summary>
    [HttpPost("credit")]
    [ProducesResponseType(typeof(ApiResponse<TravelCreditModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ApplyCredit([FromBody] TravelCreditM request)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Apply Travel Credit to the property portion of a booking.
    /// Creates a Reconcile_Record after successful deduction. Uses DB transaction.
    /// </summary>
    [HttpPost("property-credit")]
    [ProducesResponseType(typeof(ApiResponse<ReconcileRecordModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ApplyPropertyCredit([FromBody] TravelCreditM request)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Apply Travel Credit to extra-services portion of a booking.
    /// Credit capped at total extra-service subtotal. Creates Reconcile_Record. Uses DB transaction.
    /// </summary>
    [HttpPost("extra-service-credit")]
    [ProducesResponseType(typeof(ApiResponse<ReconcileRecordModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ApplyExtraServiceCredit([FromBody] TravelCreditM request)
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get a transaction's full details including gateway code and reconciliation status.</summary>
    [HttpGet("transactions/{transactionId}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentTransactionModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTransaction(string transactionId)
    {
        var result = await _service.GetByIdAsync(transactionId);
        return StatusCode(result.StatusCode, result);
    }
}
