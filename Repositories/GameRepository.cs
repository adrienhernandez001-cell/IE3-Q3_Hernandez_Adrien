using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Repositories;

public class GameRepository : IGameRepository
{
    private readonly BowlingDbContext _db;

    public GameRepository(BowlingDbContext db)
    {
        _db = db;
    }

    public async Task AddSessionAsync(GameSession session, CancellationToken cancellationToken = default)
    {
        await _db.GameSessions.AddAsync(session, cancellationToken);
    }

    public async Task<GameSession?> GetSessionWithDetailsAsync(Guid gameSessionId, CancellationToken cancellationToken = default)
    {
        return await _db.GameSessions
            .Include(g => g.Players)
            .Include(g => g.Turns)
            .FirstOrDefaultAsync(g => g.GameSessionId == gameSessionId, cancellationToken);
    }

    public Task UpdateSessionAsync(GameSession session, CancellationToken cancellationToken = default)
    {
        _db.GameSessions.Update(session);
        return Task.CompletedTask;
    }
}