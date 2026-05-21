namespace TravelBooking.Model;

public class TravelCreditModel
{
    public string Credit_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public double? Balance { get; set; }
    public DateTime? Last_updated { get; set; }
}
