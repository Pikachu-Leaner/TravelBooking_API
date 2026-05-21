namespace TravelBooking.Model;

public class UserHistoryM
{
    public string History_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Property_id { get; set; } = string.Empty;
    public DateTime? Visit_date { get; set; }
}
