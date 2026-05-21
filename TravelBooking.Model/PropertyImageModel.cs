namespace TravelBooking.Model;

public class PropertyImageModel
{
    public string Image_id { get; set; } = string.Empty;
    public string Property_id { get; set; } = string.Empty;
    public string Image_url { get; set; } = string.Empty;
    public bool? Is_primary { get; set; }
}
