using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Extra service management for hosters</summary>
public interface IExtraServiceService
{
    Task<ApiResponse<IEnumerable<ExtraServiceModel>>> GetAllAsync();
    Task<ApiResponse<ExtraServiceModel>> GetByIdAsync(string id);
    Task<ApiResponse<ExtraServiceModel>> CreateAsync(ExtraServiceM request);
    Task<ApiResponse<ExtraServiceModel>> UpdateAsync(string id, ExtraServiceM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
