using BowlingApi.Data;

namespace BowlingApi.Repositories;

public interface IGameRepository
{
    Task AddSessionAsync(GameSession session, CancellationToken cancellationToken = default);
    Task<GameSession?> GetSessionWithDetailsAsync(Guid gameSessionId, CancellationToken cancellationToken = default);
    Task UpdateSessionAsync(GameSession session, CancellationToken cancellationToken = default);
}