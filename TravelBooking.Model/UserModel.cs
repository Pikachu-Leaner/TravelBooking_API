namespace TravelBooking.Model;
public class UserModel
{
    public string User_id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password_Hash { get; set; } = string.Empty;
    public string First_name { get; set; } = string.Empty;
    public string Last_name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Image_url { get; set; }
    public string? User_info { get; set; }
    public DateOnly? Date_of_birth { get; set; }
    public string? Role_id { get; set; }
    public DateTime? Created_at { get; set; }
    public DateTime? Updated_at { get; set; }
}
