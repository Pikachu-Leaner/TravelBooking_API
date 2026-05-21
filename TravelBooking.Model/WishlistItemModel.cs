namespace TravelBooking.Model;
public class WishlistItemModel
{
    public string Item_id { get; set; } = string.Empty;
    public string Wishlist_id { get; set; } = string.Empty;
    public string? Property_id { get; set; }   // nullable — only set for PROPERTY type
    public string? Travel_id { get; set; }     // nullable — only set for TRAVEL type
    public string? Service_id { get; set; }    // nullable — only set for SERVICE type
    public string? Item_type { get; set; }     // PROPERTY | TRAVEL | SERVICE
    public string? Note { get; set; }
}
