namespace TravelBooking.Model;

public class RankingTierModel
{
    public string Tier_id { get; set; } = string.Empty;
    public string Tier_name { get; set; } = string.Empty;
    public int? Required_points { get; set; }
}
