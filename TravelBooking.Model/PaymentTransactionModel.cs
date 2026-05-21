namespace TravelBooking.Model;

public class PaymentTransactionModel
{
    public string Transaction_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string Method_id { get; set; } = string.Empty;
    public double? Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Payment_gateway { get; set; } = string.Empty;
    public string Transaction_code { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? Transaction_date { get; set; }
    public string Issue_description { get; set; } = string.Empty;
    public DateTime? Updated_at { get; set; }
}
