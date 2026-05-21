namespace TravelBooking.Model;

public class BookingModel
{
    public string Booking_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public DateTime? Booking_date { get; set; }
    public DateTime? Check_in_date { get; set; }
    public DateTime? Check_out_date { get; set; }
    public double? Total_price { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Booking_note { get; set; } = string.Empty;
    public int? Guest_count { get; set; }
    public string Promotion_id { get; set; } = string.Empty;
    public DateTime? Created_at { get; set; }
    public DateTime? Updated_at { get; set; }
}
