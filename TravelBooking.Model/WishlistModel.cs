namespace TravelBooking.Model;

public class WishlistModel
{
    public string Wishlist_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Wishlist_name { get; set; } = string.Empty;
    public bool? Is_shared { get; set; }
}
