using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Role and permission RBAC management</summary>
public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;

    public RoleService(IRoleRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<RoleModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<RoleModel>>.Success(items);
    }

    public async Task<ApiResponse<RoleModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<RoleModel>.Fail("Not found", 404)
            : ApiResponse<RoleModel>.Success(item);
    }

    public async Task<ApiResponse<RoleModel>> CreateAsync(RoleM request)
    {
        var entity = new RoleModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<RoleModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<RoleModel>> UpdateAsync(string id, RoleM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<RoleModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<RoleModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
