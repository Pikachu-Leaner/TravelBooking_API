namespace TravelBooking.Model;

public class BookingM
{
    public string Booking_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public DateTime? Booking_date { get; set; }
    public DateTime? Check_in_date { get; set; }
}
