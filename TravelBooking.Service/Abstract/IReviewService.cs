using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Review and comment management</summary>
public interface IReviewService
{
    Task<ApiResponse<IEnumerable<ReviewModel>>> GetAllAsync();
    Task<ApiResponse<ReviewModel>> GetByIdAsync(string id);
    Task<ApiResponse<ReviewModel>> CreateAsync(ReviewM request);
    Task<ApiResponse<ReviewModel>> UpdateAsync(string id, ReviewM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
