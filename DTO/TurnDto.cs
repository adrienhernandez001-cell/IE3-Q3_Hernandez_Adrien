namespace BowlingApi.DTO;

public class TurnDto
{
    public string TurnId { get; set; } = string.Empty;
    public int TurnNumber { get; set; }
    public string ScoreText { get; set; } = " ";
}