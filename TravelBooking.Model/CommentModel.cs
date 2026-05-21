namespace TravelBooking.Model;

public class CommentModel
{
    public string Comment_id { get; set; } = string.Empty;
    public string Review_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime? Created_date { get; set; }
}
