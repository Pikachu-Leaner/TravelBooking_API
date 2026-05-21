namespace TravelBooking.Model;

public class ReconcileRecordM
{
    public string Reconcile_id { get; set; } = string.Empty;
    public string Transaction_id { get; set; } = string.Empty;
    public bool? Match_status { get; set; }
    public double? Tax_amount { get; set; }
}
