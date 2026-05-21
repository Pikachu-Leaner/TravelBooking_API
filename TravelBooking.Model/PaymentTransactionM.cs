namespace TravelBooking.Model;

public class PaymentTransactionM
{
    public string Transaction_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Method_id { get; set; } = string.Empty;
    public double? Amount { get; set; }
}
