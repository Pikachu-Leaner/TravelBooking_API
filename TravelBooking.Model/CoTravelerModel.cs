namespace TravelBooking.Model;

public class CoTravelerModel
{
    public string Co_traveler_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public double? Split_amount { get; set; }
    public DateTime? Joined_date { get; set; }
}
