namespace TravelBooking.Model;

public class PaymentMethodModel
{
    public string Method_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Provider_name { get; set; } = string.Empty;
    public string Method_type { get; set; } = string.Empty;
    public string Card_number_masked { get; set; } = string.Empty;
    public bool? Is_default { get; set; }
}
