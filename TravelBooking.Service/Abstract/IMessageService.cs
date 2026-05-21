using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Threaded messaging between users</summary>
public interface IMessageService
{
    Task<ApiResponse<IEnumerable<MessageModel>>> GetAllAsync();
    Task<ApiResponse<MessageModel>> GetByIdAsync(string id);
    Task<ApiResponse<MessageModel>> CreateAsync(MessageM request);
    Task<ApiResponse<MessageModel>> UpdateAsync(string id, MessageM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
