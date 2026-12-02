using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Repositories;

public class TurnRepository : ITurnRepository
{
    private readonly BowlingDbContext _db;

    public TurnRepository(BowlingDbContext db)
    {
        _db = db;
    }

    public async Task AddTurnsAsync(IEnumerable<Turn> turns, CancellationToken cancellationToken = default)
    {
        await _db.Turns.AddRangeAsync(turns, cancellationToken);
    }

    public async Task<List<Turn>> GetPlayerTurnsAsync(Guid gameSessionId, Guid playerId, CancellationToken cancellationToken = default)
    {
        return await _db.Turns
            .Where(t => t.GameSessionId == gameSessionId && t.PlayerId == playerId)
            .OrderBy(t => t.TurnNumber)
            .ToListAsync(cancellationToken);
    }

    public Task UpdateTurnAsync(Turn turn, CancellationToken cancellationToken = default)
    {
        _db.Turns.Update(turn);
        return Task.CompletedTask;
    }
}