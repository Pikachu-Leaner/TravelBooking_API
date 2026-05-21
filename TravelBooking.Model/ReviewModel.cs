namespace TravelBooking.Model;

public class ReviewModel
{
    public string Review_id { get; set; } = string.Empty;
    public string Booking_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Review_content { get; set; } = string.Empty;
    public DateTime? Created_date { get; set; }
    public double? Rating_score { get; set; }
    public string Rating_description { get; set; } = string.Empty;
}
