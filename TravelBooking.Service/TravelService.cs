using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Travel listing CRUD</summary>
public class TravelService : ITravelService
{
    private readonly ITravelRepository _repository;

    public TravelService(ITravelRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<TravelModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<TravelModel>>.Success(items);
    }

    public async Task<ApiResponse<TravelModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<TravelModel>.Fail("Not found", 404)
            : ApiResponse<TravelModel>.Success(item);
    }

    public async Task<ApiResponse<TravelModel>> CreateAsync(TravelM request)
    {
        var entity = new TravelModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<TravelModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<TravelModel>> UpdateAsync(string id, TravelM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<TravelModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<TravelModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
