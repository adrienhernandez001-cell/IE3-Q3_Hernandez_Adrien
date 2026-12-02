using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly BowlingDbContext _db;

    public PlayerRepository(BowlingDbContext db)
    {
        _db = db;
    }

    public async Task AddPlayersAsync(IEnumerable<Player> players, CancellationToken cancellationToken = default)
    {
        await _db.Players.AddRangeAsync(players, cancellationToken);
    }

    public async Task<Player?> GetPlayerAsync(Guid gameSessionId, Guid playerId, CancellationToken cancellationToken = default)
    {
        return await _db.Players
            .FirstOrDefaultAsync(p => p.GameSessionId == gameSessionId && p.PlayerId == playerId, cancellationToken);
    }
}