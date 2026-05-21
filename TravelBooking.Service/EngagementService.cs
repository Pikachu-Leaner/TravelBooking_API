using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Wishlists, reward points, browsing history</summary>
public class EngagementService : IEngagementService
{
    private readonly IWishlistRepository _repository;

    public EngagementService(IWishlistRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<WishlistModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<WishlistModel>>.Success(items);
    }

    public async Task<ApiResponse<WishlistModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<WishlistModel>.Fail("Not found", 404)
            : ApiResponse<WishlistModel>.Success(item);
    }

    public async Task<ApiResponse<WishlistModel>> CreateAsync(WishlistM request)
    {
        var entity = new WishlistModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<WishlistModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<WishlistModel>> UpdateAsync(string id, WishlistM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<WishlistModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<WishlistModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
