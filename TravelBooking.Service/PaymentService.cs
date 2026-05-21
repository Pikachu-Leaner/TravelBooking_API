using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Payment transactions and travel credit wallet</summary>
public class PaymentService : IPaymentService
{
    private readonly IPaymentTransactionRepository _repository;

    public PaymentService(IPaymentTransactionRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<PaymentTransactionModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<PaymentTransactionModel>>.Success(items);
    }

    public async Task<ApiResponse<PaymentTransactionModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<PaymentTransactionModel>.Fail("Not found", 404)
            : ApiResponse<PaymentTransactionModel>.Success(item);
    }

    public async Task<ApiResponse<PaymentTransactionModel>> CreateAsync(PaymentTransactionM request)
    {
        var entity = new PaymentTransactionModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<PaymentTransactionModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<PaymentTransactionModel>> UpdateAsync(string id, PaymentTransactionM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<PaymentTransactionModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<PaymentTransactionModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
