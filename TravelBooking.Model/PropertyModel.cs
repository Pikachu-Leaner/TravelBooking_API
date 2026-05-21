namespace TravelBooking.Model;

public class PropertyModel
{
    public string Property_id { get; set; } = string.Empty;
    public string Hoster_id { get; set; } = string.Empty;
    public string Property_name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int? Country { get; set; }
    public string Description { get; set; } = string.Empty;
    public double? Price_per_night { get; set; }
    public int? Max_guest { get; set; }
    public DateTime? Checkin_time { get; set; }
    public DateTime? Checkout_time { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? Created_at { get; set; }
    public DateTime? Updated_at { get; set; }
}
