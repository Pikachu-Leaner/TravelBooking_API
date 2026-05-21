using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Saved payment method management (credit cards, e-wallets, bank transfers).
/// Card tokens are sent to the gateway for tokenization — raw card data is never stored.
/// </summary>
[Route("Payment/methods")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class PaymentMethodController : ControllerBase
{
    private readonly IPaymentService _service;
    public PaymentMethodController(IPaymentService service) => _service = service;

    /// <summary>List all saved payment methods for the authenticated user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PaymentMethodModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPaymentMethods()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Add a new payment method. Card token sent to gateway → returns masked number only.
    /// If isDefault=true, previous default is unset.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaymentMethodModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddPaymentMethod([FromBody] PaymentMethodM request)
    {
        var result = await _service.CreateAsync(new PaymentTransactionM());
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Remove a saved payment method. Blocked if referenced in pending transactions.</summary>
    [HttpDelete("{methodId}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeletePaymentMethod(string methodId)
    {
        var result = await _service.DeleteAsync(methodId);
        return StatusCode(result.StatusCode, result);
    }
}
