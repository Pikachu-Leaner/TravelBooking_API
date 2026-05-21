namespace TravelBooking.Model;

public class BookingTravelModel
{
    public string Booking_travel_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Travel_id { get; set; } = string.Empty;
    public int? Quantity { get; set; }
    public double? Unit_price { get; set; }
    public double? Subtotal { get; set; }
}
