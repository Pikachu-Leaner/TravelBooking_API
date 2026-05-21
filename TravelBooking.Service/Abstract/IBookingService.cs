using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Booking lifecycle management</summary>
public interface IBookingService
{
    Task<ApiResponse<IEnumerable<BookingModel>>> GetAllAsync();
    Task<ApiResponse<BookingModel>> GetByIdAsync(string id);
    Task<ApiResponse<BookingModel>> CreateAsync(BookingM request);
    Task<ApiResponse<BookingModel>> UpdateAsync(string id, BookingM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
