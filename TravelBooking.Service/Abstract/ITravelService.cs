using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Travel listing CRUD</summary>
public interface ITravelService
{
    Task<ApiResponse<IEnumerable<TravelModel>>> GetAllAsync();
    Task<ApiResponse<TravelModel>> GetByIdAsync(string id);
    Task<ApiResponse<TravelModel>> CreateAsync(TravelM request);
    Task<ApiResponse<TravelModel>> UpdateAsync(string id, TravelM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
