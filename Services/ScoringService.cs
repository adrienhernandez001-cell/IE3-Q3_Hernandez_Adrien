namespace BowlingApi.Services;

public class ScoringService : IScoringService
{
    public FrameRollOutcome ParseAndValidateFrame(int turnNumber, string scoreText)
    {
        if (turnNumber is < 1 or > 10)
            throw new ArgumentException("Turn number must be between 1 and 10.", nameof(turnNumber));

        if (string.IsNullOrWhiteSpace(scoreText) || scoreText == " ")
            throw new ArgumentException("ScoreText cannot be empty or incomplete.", nameof(scoreText));

        var trimmed = scoreText.Trim();
        var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (turnNumber < 10)
            return ParseFrames1To9(parts);

        return ParseFrame10(parts);
    }

    public int CalculateTotalScore(IEnumerable<(int TurnNumber, string ScoreText)> turns)
    {
        var orderedTurns = turns
            .Where(t => !string.IsNullOrWhiteSpace(t.ScoreText))
            .OrderBy(t => t.TurnNumber)
            .ToList();

        if (orderedTurns.Count == 0)
            return 0;

        var frameOutcomes = new Dictionary<int, FrameRollOutcome>();
        foreach (var (turnNumber, scoreText) in orderedTurns)
        {
            frameOutcomes[turnNumber] = ParseAndValidateFrame(turnNumber, scoreText);
        }

        var flatRolls = new List<(int Frame, int Pins)>();
        for (int f = 1; f <= 10; f++)
        {
            if (!frameOutcomes.TryGetValue(f, out var outcome))
                break;

            foreach (var pins in outcome.Rolls)
                flatRolls.Add((f, pins));
        }

        int total = 0;
        int rollIndex = 0;

        for (int frame = 1; frame <= 9; frame++)
        {
            if (!frameOutcomes.TryGetValue(frame, out var outcome) || !outcome.IsComplete)
                break;

            if (outcome.Rolls.Count == 1 && outcome.Rolls[0] == 10)
            {
                int next1 = rollIndex + 1 < flatRolls.Count ? flatRolls[rollIndex + 1].Pins : 0;
                int next2 = rollIndex + 2 < flatRolls.Count ? flatRolls[rollIndex + 2].Pins : 0;
                total += 10 + next1 + next2;
                rollIndex += 1;
            }
            else if (outcome.Rolls.Count == 2 && outcome.Rolls[0] + outcome.Rolls[1] == 10)
            {
                int next1 = rollIndex + 2 < flatRolls.Count ? flatRolls[rollIndex + 2].Pins : 0;
                total += 10 + next1;
                rollIndex += 2;
            }
            else if (outcome.Rolls.Count == 2)
            {
                total += outcome.Rolls[0] + outcome.Rolls[1];
                rollIndex += 2;
            }
        }

        if (frameOutcomes.TryGetValue(10, out var tenth) && tenth.IsComplete)
        {
            int tenthSum = tenth.Rolls.Sum();
            total += Math.Min(tenthSum, 30);
        }

        return Math.Min(total, 300);
    }

    private static FrameRollOutcome ParseFrames1To9(string[] parts)
    {
        if (parts.Length == 1)
        {
            if (parts[0] != "X")
                throw new ArgumentException("Single token in frames 1-9 must be 'X'.");

            return new FrameRollOutcome([10], true);
        }

        if (parts.Length == 2)
        {
            int first = ParsePinDigit(parts[0], "First roll");

            if (parts[1] == "/")
            {
                int second = 10 - first;
                return new FrameRollOutcome([first, second], true);
            }

            int secondPins = ParsePinDigit(parts[1], "Second roll");
            if (first + secondPins >= 10)
                throw new ArgumentException("Open frame pin sum must be less than 10; use '/' for a spare.");

            return new FrameRollOutcome([first, secondPins], true);
        }

        throw new ArgumentException("Invalid scoreText format for frames 1-9.");
    }

    private static FrameRollOutcome ParseFrame10(string[] parts)
    {
        if (parts.Length is < 2 or > 3)
            throw new ArgumentException("Frame 10 must have 2 or 3 roll tokens.");

        if (parts[0] == "X")
        {
            int b = ParseFrame10BonusOrRoll(parts[1]);
            if (parts.Length == 2)
                return new FrameRollOutcome([10, b], false);

            int c = ParseFrame10BonusOrRoll(parts[2]);
            return new FrameRollOutcome([10, b, c], true);
        }

        int first = ParsePinDigit(parts[0], "Frame 10 first roll");

        if (parts.Length >= 2 && parts[1] == "/")
        {
            if (parts.Length != 3)
                throw new ArgumentException("Frame 10 spare requires a bonus roll.");

            int sparePins = 10 - first;
            int bonus = ParseFrame10BonusOrRoll(parts[2]);
            return new FrameRollOutcome([first, sparePins, bonus], true);
        }

        if (parts.Length != 2)
            throw new ArgumentException("Open frame in frame 10 cannot have a third roll.");

        int second = ParsePinDigit(parts[1], "Frame 10 second roll");
        if (first + second >= 10)
            throw new ArgumentException("Frame 10 open frame sum must be less than 10; use '/' for a spare.");

        return new FrameRollOutcome([first, second], true);
    }

    private static int ParseFrame10BonusOrRoll(string token)
    {
        if (token == "X")
            return 10;

        return ParsePinDigit(token, "Frame 10 roll");
    }

    private static int ParsePinDigit(string token, string label)
    {
        if (!int.TryParse(token, out int pins) || pins is < 0 or > 9)
            throw new ArgumentException($"{label} must be a single digit 0-9.");

        return pins;
    }
}