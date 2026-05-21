namespace TravelBooking.Model;

public class TripInvitationModel
{
    public string Invitation_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Inviter_id { get; set; } = string.Empty;
    public string Invitee_email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? Sent_date { get; set; }
}
