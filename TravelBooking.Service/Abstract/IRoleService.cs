using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Role and permission RBAC management</summary>
public interface IRoleService
{
    Task<ApiResponse<IEnumerable<RoleModel>>> GetAllAsync();
    Task<ApiResponse<RoleModel>> GetByIdAsync(string id);
    Task<ApiResponse<RoleModel>> CreateAsync(RoleM request);
    Task<ApiResponse<RoleModel>> UpdateAsync(string id, RoleM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
