namespace TravelBooking.Model;

public class ReferralModel
{
    public string Referral_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Referred_user_id { get; set; } = string.Empty;
    public string Referral_link { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? Created_date { get; set; }
}
