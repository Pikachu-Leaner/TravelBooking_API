using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Extra service management for hosters</summary>
public class ExtraServiceService : IExtraServiceService
{
    private readonly IExtraServiceRepository _repository;

    public ExtraServiceService(IExtraServiceRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<ExtraServiceModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<ExtraServiceModel>>.Success(items);
    }

    public async Task<ApiResponse<ExtraServiceModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<ExtraServiceModel>.Fail("Not found", 404)
            : ApiResponse<ExtraServiceModel>.Success(item);
    }

    public async Task<ApiResponse<ExtraServiceModel>> CreateAsync(ExtraServiceM request)
    {
        var entity = new ExtraServiceModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<ExtraServiceModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<ExtraServiceModel>> UpdateAsync(string id, ExtraServiceM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<ExtraServiceModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<ExtraServiceModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
