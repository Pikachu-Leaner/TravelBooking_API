namespace TravelBooking.Model;

public class ReconcileRecordModel
{
    public string Reconcile_id { get; set; } = string.Empty;
    public string Transaction_id { get; set; } = string.Empty;
    public bool? Match_status { get; set; }
    public double? Tax_amount { get; set; }
    public string Currency_type { get; set; } = string.Empty;
    public double? Exchange_rate { get; set; }
    public DateTime? Saved_date { get; set; }
}
