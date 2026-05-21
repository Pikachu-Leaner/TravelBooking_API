using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Wishlists, browsing history, reward points, loyalty tier management</summary>
public interface IEngagementService
{
    Task<ApiResponse<IEnumerable<WishlistModel>>> GetAllAsync();
    Task<ApiResponse<WishlistModel>> GetByIdAsync(string id);
    Task<ApiResponse<WishlistModel>> CreateAsync(WishlistM request);
    Task<ApiResponse<WishlistModel>> UpdateAsync(string id, WishlistM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
