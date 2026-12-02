using BowlingApi.Data;

namespace BowlingApi.Repositories;

public interface IPlayerRepository
{
    Task AddPlayersAsync(IEnumerable<Player> players, CancellationToken cancellationToken = default);
    Task<Player?> GetPlayerAsync(Guid gameSessionId, Guid playerId, CancellationToken cancellationToken = default);
}