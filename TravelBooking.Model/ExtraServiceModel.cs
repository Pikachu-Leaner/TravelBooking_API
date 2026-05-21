namespace TravelBooking.Model;

public class ExtraServiceModel
{
    public string Extra_service_id { get; set; } = string.Empty;
    public string Hoster_id { get; set; } = string.Empty;
    public string Service_name { get; set; } = string.Empty;
    public string Service_type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double? Price { get; set; }
    public double? Duration_hours { get; set; }
    public string Status { get; set; } = string.Empty;
}
