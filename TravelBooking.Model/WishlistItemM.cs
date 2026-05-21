namespace TravelBooking.Model;
public class WishlistItemM
{
    public string Wishlist_id { get; set; } = string.Empty;
    public string? Property_id { get; set; }
    public string? Travel_id { get; set; }
    public string? Service_id { get; set; }
    public string? Item_type { get; set; }  // PROPERTY | TRAVEL | SERVICE
    public string? Note { get; set; }
}
