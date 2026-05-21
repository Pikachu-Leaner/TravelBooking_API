using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Review and comment management</summary>
public class ReviewService : IReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<ReviewModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<ReviewModel>>.Success(items);
    }

    public async Task<ApiResponse<ReviewModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<ReviewModel>.Fail("Not found", 404)
            : ApiResponse<ReviewModel>.Success(item);
    }

    public async Task<ApiResponse<ReviewModel>> CreateAsync(ReviewM request)
    {
        var entity = new ReviewModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<ReviewModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<ReviewModel>> UpdateAsync(string id, ReviewM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<ReviewModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<ReviewModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
