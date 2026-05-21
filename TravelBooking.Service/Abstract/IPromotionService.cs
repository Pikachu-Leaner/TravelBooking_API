using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Promotion code management and referral link tracking</summary>
public interface IPromotionService
{
    Task<ApiResponse<IEnumerable<PromotionModel>>> GetAllAsync();
    Task<ApiResponse<PromotionModel>> GetByIdAsync(string id);
    Task<ApiResponse<PromotionModel>> CreateAsync(PromotionM request);
    Task<ApiResponse<PromotionModel>> UpdateAsync(string id, PromotionM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
