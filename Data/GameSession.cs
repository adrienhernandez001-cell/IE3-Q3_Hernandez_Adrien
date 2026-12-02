namespace BowlingApi.Data;

public class GameSession
{
    public Guid GameSessionId { get; set; }
    public string Status { get; set; } = "InProgress";
    public List<Player> Players { get; set; } = new();
    public List<Turn> Turns { get; set; } = new();
}