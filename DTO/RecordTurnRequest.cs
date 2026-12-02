namespace BowlingApi.DTO;

public class RecordTurnRequest
{
    public Guid? GameId { get; set; }
    public Guid? SessionId { get; set; }
    public Guid PlayerId { get; set; }
    public string TurnId { get; set; } = string.Empty;
    public string ScoreText { get; set; } = string.Empty;
}