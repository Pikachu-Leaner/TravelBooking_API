using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Promotion codes and referral tracking</summary>
public class PromotionService : IPromotionService
{
    private readonly IPromotionRepository _repository;

    public PromotionService(IPromotionRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<PromotionModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<PromotionModel>>.Success(items);
    }

    public async Task<ApiResponse<PromotionModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<PromotionModel>.Fail("Not found", 404)
            : ApiResponse<PromotionModel>.Success(item);
    }

    public async Task<ApiResponse<PromotionModel>> CreateAsync(PromotionM request)
    {
        var entity = new PromotionModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<PromotionModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<PromotionModel>> UpdateAsync(string id, PromotionM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<PromotionModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<PromotionModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
