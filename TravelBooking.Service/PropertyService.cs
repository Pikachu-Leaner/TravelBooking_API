using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Property listing CRUD and search</summary>
public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repository;

    public PropertyService(IPropertyRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<PropertyModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<PropertyModel>>.Success(items);
    }

    public async Task<ApiResponse<PropertyModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<PropertyModel>.Fail("Not found", 404)
            : ApiResponse<PropertyModel>.Success(item);
    }

    public async Task<ApiResponse<PropertyModel>> CreateAsync(PropertyM request)
    {
        var entity = new PropertyModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<PropertyModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<PropertyModel>> UpdateAsync(string id, PropertyM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<PropertyModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<PropertyModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
