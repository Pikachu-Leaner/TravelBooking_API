namespace TravelBooking.Model;

public class PromotionModel
{
    public string Promotion_id { get; set; } = string.Empty;
    public string Promo_code { get; set; } = string.Empty;
    public int? Discount_type { get; set; }
    public double? Discount_amount { get; set; }
    public string Max_uses { get; set; } = string.Empty;
    public int? Used_count { get; set; }
    public string Per_user_limit { get; set; } = string.Empty;
    public double? Min_order_amount { get; set; }
    public bool? Is_active { get; set; }
    public DateTime? Start_date { get; set; }
    public DateTime? End_date { get; set; }
}
