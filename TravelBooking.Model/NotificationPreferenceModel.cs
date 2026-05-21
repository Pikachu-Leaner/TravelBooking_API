namespace TravelBooking.Model;

public class NotificationPreferenceModel
{
    public string Preference_id { get; set; } = string.Empty;
    public string User_id { get; set; } = string.Empty;
    public bool? Allow_email { get; set; }
    public bool? Allow_sms { get; set; }
    public bool? Allow_push { get; set; }
}
