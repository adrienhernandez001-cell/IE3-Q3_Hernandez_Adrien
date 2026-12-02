namespace BowlingApi.Data;

public class Turn
{
    public Guid TurnRecordId { get; set; }
    public string TurnId { get; set; } = string.Empty;
    public int TurnNumber { get; set; }
    public Guid GameSessionId { get; set; }
    public GameSession? GameSession { get; set; }
    public Guid PlayerId { get; set; }
    public Player? Player { get; set; }
    public string ScoreText { get; set; } = " ";
}