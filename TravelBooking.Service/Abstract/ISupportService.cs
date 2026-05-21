using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Support ticket lifecycle and FAQ management.</summary>
public interface ISupportService
{
    Task<ApiResponse<IEnumerable<SupportTicketModel>>> GetAllAsync();
    Task<ApiResponse<SupportTicketModel>> GetByIdAsync(string id);
    Task<ApiResponse<SupportTicketModel>> CreateAsync(SupportTicketM request);
    Task<ApiResponse<SupportTicketModel>> UpdateAsync(string id, SupportTicketM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
