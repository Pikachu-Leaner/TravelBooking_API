using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Trip invitations and co-traveler management</summary>
public class TripSharingService : ITripSharingService
{
    private readonly ITripInvitationRepository _repository;

    public TripSharingService(ITripInvitationRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<TripInvitationModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<TripInvitationModel>>.Success(items);
    }

    public async Task<ApiResponse<TripInvitationModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<TripInvitationModel>.Fail("Not found", 404)
            : ApiResponse<TripInvitationModel>.Success(item);
    }

    public async Task<ApiResponse<TripInvitationModel>> CreateAsync(TripInvitationM request)
    {
        var entity = new TripInvitationModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<TripInvitationModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<TripInvitationModel>> UpdateAsync(string id, TripInvitationM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<TripInvitationModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<TripInvitationModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
