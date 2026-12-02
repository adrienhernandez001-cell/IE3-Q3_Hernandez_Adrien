namespace BowlingApi.DTO;

public class StartGameResponse
{
    public Guid GameId { get; set; }
    public Guid SessionId { get; set; }
    public string Status { get; set; } = "InProgress";
    public List<PlayerDto> Players { get; set; } = new();
}