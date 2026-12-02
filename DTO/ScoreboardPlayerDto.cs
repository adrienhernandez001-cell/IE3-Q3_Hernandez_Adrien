namespace BowlingApi.DTO;

public class ScoreboardPlayerDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int TurnOrder { get; set; }
    public int TotalScore { get; set; }
    public List<TurnDto> Turns { get; set; } = new();
}