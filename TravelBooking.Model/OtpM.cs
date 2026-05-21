namespace TravelBooking.Model;
public class OtpM
{
    public string? User_email { get; set; }
    public string? OTP_code { get; set; }
    public string? OTP_type { get; set; }  // EMAIL_VERIFY | PASSWORD_RESET
}
