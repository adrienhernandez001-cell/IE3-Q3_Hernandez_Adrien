using BowlingApi.Data;

namespace BowlingApi.Repositories;

public interface ITurnRepository
{
    Task AddTurnsAsync(IEnumerable<Turn> turns, CancellationToken cancellationToken = default);
    Task<List<Turn>> GetPlayerTurnsAsync(Guid gameSessionId, Guid playerId, CancellationToken cancellationToken = default);
    Task UpdateTurnAsync(Turn turn, CancellationToken cancellationToken = default);
}