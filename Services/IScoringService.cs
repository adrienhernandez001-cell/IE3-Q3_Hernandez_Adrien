namespace BowlingApi.Services;

public record FrameRollOutcome(IReadOnlyList<int> Rolls, bool IsComplete);

public interface IScoringService
{
    FrameRollOutcome ParseAndValidateFrame(int turnNumber, string scoreText);
    int CalculateTotalScore(IEnumerable<(int TurnNumber, string ScoreText)> turns);
}