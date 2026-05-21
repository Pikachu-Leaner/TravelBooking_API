using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>User profile management</summary>
public interface IUserService
{
    Task<ApiResponse<IEnumerable<UserModel>>> GetAllAsync();
    Task<ApiResponse<UserModel>> GetByIdAsync(string id);
    Task<ApiResponse<UserModel>> CreateAsync(UserM request);
    Task<ApiResponse<UserModel>> UpdateAsync(string id, UserM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
