namespace TravelBooking.Model;

public class MessageModel
{
    public string Message_id { get; set; } = string.Empty;
    public string Thread_id { get; set; } = string.Empty;
    public string Sender_id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Attachment_url { get; set; } = string.Empty;
    public bool? Is_read { get; set; }
    public DateTime? Sent_date { get; set; }
}
