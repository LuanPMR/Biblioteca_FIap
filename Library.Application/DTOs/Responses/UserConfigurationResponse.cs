namespace Library.Application.DTOs.Responses;

public class UserConfigurationResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Theme { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = string.Empty;
    public bool ReceiveNotifications { get; set; }
    public DateTime CreatedAt { get; set; }
}

