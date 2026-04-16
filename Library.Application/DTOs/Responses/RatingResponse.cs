namespace Library.Application.DTOs.Responses;

public class RatingResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Score { get; set; }
    public string? Comment { get; set; }
    public DateTime RatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<GenreResponse> Genres { get; set; } = [];
}

