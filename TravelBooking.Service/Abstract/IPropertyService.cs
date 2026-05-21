using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Property listing CRUD and search</summary>
public interface IPropertyService
{
    Task<ApiResponse<IEnumerable<PropertyModel>>> GetAllAsync();
    Task<ApiResponse<PropertyModel>> GetByIdAsync(string id);
    Task<ApiResponse<PropertyModel>> CreateAsync(PropertyM request);
    Task<ApiResponse<PropertyModel>> UpdateAsync(string id, PropertyM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
