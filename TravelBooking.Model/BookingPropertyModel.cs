namespace TravelBooking.Model;

public class BookingPropertyModel
{
    public string Booking_property_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Property_id { get; set; } = string.Empty;
    public double? Unit_price { get; set; }
    public int? Nights { get; set; }
    public double? Subtotal { get; set; }
}
