using BowlingApi.DTO;

namespace BowlingApi.Services;

public interface IGameService
{
    Task<StartGameResponse> StartGameAsync(RegisterPlayersRequest request, CancellationToken cancellationToken = default);
    Task<ScoreboardResponseDto> RecordTurnAsync(Guid gameId, RecordTurnRequest request, CancellationToken cancellationToken = default);
    Task<ScoreboardResponseDto> GetScoreboardAsync(Guid gameId, CancellationToken cancellationToken = default);
}