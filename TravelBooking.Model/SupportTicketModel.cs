namespace TravelBooking.Model;

public class SupportTicketModel
{
    public string Ticket_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public string Support_Employee_Id { get; set; } = string.Empty;
    public string Issue_description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? Created_date { get; set; }
    public string Quick_reply_id { get; set; } = string.Empty;
    public DateTime? Updated_at { get; set; }
}
