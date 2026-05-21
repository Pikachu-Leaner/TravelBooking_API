namespace TravelBooking.Model;

public class RewardPointModel
{
    public string Point_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public int? Total_points { get; set; }
    public string Tier_id { get; set; } = string.Empty;
}
