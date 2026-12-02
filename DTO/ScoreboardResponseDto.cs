namespace BowlingApi.DTO;

public class ScoreboardResponseDto
{
    public Guid GameId { get; set; }
    public Guid SessionId { get; set; }
    public string Status { get; set; } = "InProgress";
    public List<ScoreboardPlayerDto> Players { get; set; } = new();
}