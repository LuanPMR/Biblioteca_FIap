namespace Library.Application.DTOs.Requests;

public class RatingUpdateRequest
{
    public string Title { get; set; } = string.Empty;
    public int Score { get; set; }
    public string? Comment { get; set; }
    public DateTime RatedAt { get; set; }
    public List<int> GenreIds { get; set; } = [];
}

