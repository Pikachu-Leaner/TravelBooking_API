namespace TravelBooking.Model;

public class TravelModel
{
    public string Travel_id { get; set; } = string.Empty;
    public string Travel_type { get; set; } = string.Empty;
    public string Provider_name { get; set; } = string.Empty;
    public string Departure_location { get; set; } = string.Empty;
    public string Arrival_location { get; set; } = string.Empty;
    public DateTime? Departure_time { get; set; }
    public DateTime? Arrival_time { get; set; }
    public double? Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? Updated_at { get; set; }
}
