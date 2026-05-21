using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Service.Abstract;

namespace TravelBooking.API.Controllers;

/// <summary>
/// Wishlist management. Users can create wishlists and add Properties, Travels, or Extra Services.
/// Wishlist_Item.Item_type distinguishes: PROPERTY | TRAVEL | SERVICE.
/// Duplicate detection prevents adding the same item twice to the same list.
/// </summary>
[Route("Wishlist")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IEngagementService _service;
    public WishlistController(IEngagementService service) => _service = service;

    /// <summary>List all wishlists owned by the authenticated user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<WishlistModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWishlists()
    {
        var result = await _service.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a named wishlist. Set isShared=true for public visibility.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<WishlistModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateWishlist([FromBody] WishlistM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Add a PROPERTY to the wishlist (Item_type=PROPERTY). Checks Property.Status=ACTIVE.</summary>
    [HttpPost("{wishlistId}/items")]
    [ProducesResponseType(typeof(ApiResponse<WishlistModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddItem(string wishlistId, [FromBody] WishlistM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Add a TRAVEL listing to the wishlist (Item_type=TRAVEL). Checks Travel.Status=AVAILABLE.
    /// Returns 409 if travel already in this wishlist.
    /// </summary>
    [HttpPost("{wishlistId}/travel-items")]
    [ProducesResponseType(typeof(ApiResponse<WishlistModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddTravelItem(string wishlistId, [FromBody] WishlistM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Add an EXTRA SERVICE to the wishlist (Item_type=SERVICE). Checks Extra_Service.Status=ACTIVE.
    /// Returns 409 if service already in this wishlist.
    /// </summary>
    [HttpPost("{wishlistId}/service-items")]
    [ProducesResponseType(typeof(ApiResponse<WishlistModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddServiceItem(string wishlistId, [FromBody] WishlistM request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Remove any item (property/travel/service) from wishlist by itemId. Owner only.</summary>
    [HttpDelete("{wishlistId}/items/{itemId}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveItem(string wishlistId, string itemId)
    {
        var result = await _service.DeleteAsync(itemId);
        return StatusCode(result.StatusCode, result);
    }
}
