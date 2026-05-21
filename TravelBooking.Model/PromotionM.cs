namespace TravelBooking.Model;

public class PromotionM
{
    public string Promotion_id { get; set; } = string.Empty;
    public string Promo_code { get; set; } = string.Empty;
    public int? Discount_type { get; set; }
    public double? Discount_amount { get; set; }
}
