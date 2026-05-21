namespace TravelBooking.Model;

public class BookingExtraServiceModel
{
    public string Booking_extra_service_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Extra_service_id { get; set; } = string.Empty;
    public int? Quantity { get; set; }
    public double? Unit_price { get; set; }
    public double? Subtotal { get; set; }
}
