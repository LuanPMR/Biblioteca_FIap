namespace Library.Application.DTOs.Requests;

public class UserConfigurationRequest
{
    public int UserId { get; set; }
    public string Theme { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = string.Empty;
    public bool ReceiveNotifications { get; set; }
}

