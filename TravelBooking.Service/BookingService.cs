using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Booking lifecycle management</summary>
public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;

    public BookingService(IBookingRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<BookingModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<BookingModel>>.Success(items);
    }

    public async Task<ApiResponse<BookingModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<BookingModel>.Fail("Not found", 404)
            : ApiResponse<BookingModel>.Success(item);
    }

    public async Task<ApiResponse<BookingModel>> CreateAsync(BookingM request)
    {
        var entity = new BookingModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<BookingModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<BookingModel>> UpdateAsync(string id, BookingM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<BookingModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<BookingModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
