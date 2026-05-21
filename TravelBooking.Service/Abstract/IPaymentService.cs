using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Payment transactions and travel credit wallet</summary>
public interface IPaymentService
{
    Task<ApiResponse<IEnumerable<PaymentTransactionModel>>> GetAllAsync();
    Task<ApiResponse<PaymentTransactionModel>> GetByIdAsync(string id);
    Task<ApiResponse<PaymentTransactionModel>> CreateAsync(PaymentTransactionM request);
    Task<ApiResponse<PaymentTransactionModel>> UpdateAsync(string id, PaymentTransactionM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
