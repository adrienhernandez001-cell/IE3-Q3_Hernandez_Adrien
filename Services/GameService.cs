using BowlingApi.Data;
using BowlingApi.DTO;
using BowlingApi.Repositories;

namespace BowlingApi.Services;

public class GameService : IGameService
{
    private readonly IGameRepository _gameRepository;
    private readonly IPlayerRepository _playerRepository;
    private readonly ITurnRepository _turnRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IScoringService _scoringService;

    public GameService(
        IGameRepository gameRepository,
        IPlayerRepository playerRepository,
        ITurnRepository turnRepository,
        IUnitOfWork unitOfWork,
        IScoringService scoringService)
    {
        _gameRepository = gameRepository;
        _playerRepository = playerRepository;
        _turnRepository = turnRepository;
        _unitOfWork = unitOfWork;
        _scoringService = scoringService;
    }

    public async Task<StartGameResponse> StartGameAsync(RegisterPlayersRequest request, CancellationToken cancellationToken = default)
    {
        var cleanedNames = request.Players
            .Select(name => name?.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .ToList();

        if (cleanedNames.Count == 0)
            throw new ArgumentException("At least one valid player name is required.");

        var sessionId = Guid.NewGuid();
        var gameSession = new GameSession
        {
            GameSessionId = sessionId,
            Status = "InProgress"
        };

        var players = new List<Player>();
        var turns = new List<Turn>();

        for (int i = 0; i < cleanedNames.Count; i++)
        {
            var player = new Player
            {
                PlayerId = Guid.NewGuid(),
                GameSessionId = sessionId,
                Name = cleanedNames[i],
                TurnOrder = i + 1
            };
            players.Add(player);

            for (int frame = 1; frame <= 10; frame++)
            {
                turns.Add(new Turn
                {
                    TurnRecordId = Guid.NewGuid(),
                    TurnId = $"T{frame}",
                    GameSessionId = sessionId,
                    PlayerId = player.PlayerId,
                    TurnNumber = frame,
                    ScoreText = " "
                });
            }
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await _gameRepository.AddSessionAsync(gameSession, cancellationToken);
            await _playerRepository.AddPlayersAsync(players, cancellationToken);
            await _turnRepository.AddTurnsAsync(turns, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        return new StartGameResponse
        {
            GameId = sessionId,
            SessionId = sessionId,
            Status = gameSession.Status,
            Players = players
                .OrderBy(p => p.TurnOrder)
                .Select(p => new PlayerDto
                {
                    PlayerId = p.PlayerId,
                    Name = p.Name,
                    TurnOrder = p.TurnOrder
                })
                .ToList()
        };
    }

    public async Task<ScoreboardResponseDto> RecordTurnAsync(Guid gameId, RecordTurnRequest request, CancellationToken cancellationToken = default)
    {
        var session = await _gameRepository.GetSessionWithDetailsAsync(gameId, cancellationToken)
            ?? throw new KeyNotFoundException($"Game session '{gameId}' was not found.");

        if (string.Equals(session.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Cannot record a turn for a completed game.");

        var player = session.Players.FirstOrDefault(p => p.PlayerId == request.PlayerId)
            ?? throw new KeyNotFoundException($"Player '{request.PlayerId}' was not found in game '{gameId}'.");

        var turn = ResolvePlayerTurn(session.Turns, player.PlayerId, request.TurnId)
            ?? throw new KeyNotFoundException($"Turn '{request.TurnId}' was not found for player '{player.PlayerId}'.");

        _ = _scoringService.ParseAndValidateFrame(turn.TurnNumber, request.ScoreText);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            turn.ScoreText = request.ScoreText.Trim();
            await _turnRepository.UpdateTurnAsync(turn, cancellationToken);

            var allCompleted = session.Players.All(p =>
                session.Turns
                    .Where(t => t.PlayerId == p.PlayerId)
                    .Count(t => IsTurnComplete(t.TurnNumber, t.ScoreText)) == 10);

            if (allCompleted)
            {
                session.Status = "Completed";
                await _gameRepository.UpdateSessionAsync(session, cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        var updatedSession = await _gameRepository.GetSessionWithDetailsAsync(gameId, cancellationToken)
            ?? session;

        return BuildScoreboard(updatedSession);
    }

    public async Task<ScoreboardResponseDto> GetScoreboardAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        var session = await _gameRepository.GetSessionWithDetailsAsync(gameId, cancellationToken)
            ?? throw new KeyNotFoundException($"Game session '{gameId}' was not found.");

        return BuildScoreboard(session);
    }

    private static Turn? ResolvePlayerTurn(IEnumerable<Turn> turns, Guid playerId, string turnId)
    {
        var playerTurns = turns.Where(t => t.PlayerId == playerId).ToList();
        var trimmedId = turnId?.Trim() ?? string.Empty;

        var directMatch = playerTurns.FirstOrDefault(t =>
            string.Equals(t.TurnId, trimmedId, StringComparison.OrdinalIgnoreCase));
        if (directMatch is not null)
            return directMatch;

        var numericPart = trimmedId.StartsWith("T", StringComparison.OrdinalIgnoreCase)
            ? trimmedId[1..]
            : trimmedId;

        if (int.TryParse(numericPart, out int turnNumber))
            return playerTurns.FirstOrDefault(t => t.TurnNumber == turnNumber);

        return null;
    }

    private bool IsTurnComplete(int turnNumber, string scoreText)
    {
        if (string.IsNullOrWhiteSpace(scoreText))
            return false;

        try
        {
            return _scoringService.ParseAndValidateFrame(turnNumber, scoreText).IsComplete;
        }
        catch
        {
            return false;
        }
    }

    private ScoreboardResponseDto BuildScoreboard(GameSession session)
    {
        var playerDtos = session.Players
            .OrderBy(p => p.TurnOrder)
            .Select(player =>
            {
                var playerTurns = session.Turns
                    .Where(t => t.PlayerId == player.PlayerId)
                    .OrderBy(t => t.TurnNumber)
                    .ToList();

                int totalScore = _scoringService.CalculateTotalScore(
                    playerTurns.Select(t => (t.TurnNumber, t.ScoreText)));

                return new ScoreboardPlayerDto
                {
                    PlayerId = player.PlayerId,
                    PlayerName = player.Name,
                    TurnOrder = player.TurnOrder,
                    TotalScore = totalScore,
                    Turns = playerTurns.Select(t => new TurnDto
                    {
                        TurnId = t.TurnId,
                        TurnNumber = t.TurnNumber,
                        ScoreText = t.ScoreText
                    }).ToList()
                };
            })
            .ToList();

        return new ScoreboardResponseDto
        {
            GameId = session.GameSessionId,
            SessionId = session.GameSessionId,
            Status = session.Status,
            Players = playerDtos
        };
    }
}