namespace TravelBooking.Model;

public class OtpModel
{
    public string OTP_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string User_email { get; set; } = string.Empty;
    public string OTP_code_hash { get; set; } = string.Empty;
    public string OTP_type { get; set; } = string.Empty;
    public DateTime? Expiry_date { get; set; }
    public bool? Is_used { get; set; }
    public DateTime? Created_at { get; set; }
}
