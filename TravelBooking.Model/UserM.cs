namespace TravelBooking.Model;
public class UserM
{
    public string User_id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string First_name { get; set; } = string.Empty;
    public string Last_name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Image_url { get; set; }
    public string? Role_id { get; set; }
}
