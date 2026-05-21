using TravelBooking.Core.Common;
using TravelBooking.Model;
namespace TravelBooking.Service.Abstract;
/// <summary>Trip invitations and co-traveler cost-split management</summary>
public interface ITripSharingService
{
    Task<ApiResponse<IEnumerable<TripInvitationModel>>> GetAllAsync();
    Task<ApiResponse<TripInvitationModel>> GetByIdAsync(string id);
    Task<ApiResponse<TripInvitationModel>> CreateAsync(TripInvitationM request);
    Task<ApiResponse<TripInvitationModel>> UpdateAsync(string id, TripInvitationM request);
    Task<ApiResponse<bool>> DeleteAsync(string id);
}
