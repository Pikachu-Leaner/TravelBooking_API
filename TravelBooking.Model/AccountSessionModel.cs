namespace TravelBooking.Model;

public class AccountSessionModel
{
    public string Session_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public DateTime? Login_time { get; set; }
    public DateTime? Logout_time { get; set; }
    public string Status { get; set; } = string.Empty;
}
