using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Data;

public class BowlingDbContext : DbContext
{
    public BowlingDbContext(DbContextOptions<BowlingDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameSession> GameSessions => Set<GameSession>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Turn> Turns => Set<Turn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameSession>(entity =>
        {
            entity.HasKey(e => e.GameSessionId);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(32);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.PlayerId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TurnOrder).IsRequired();

            entity.HasOne(e => e.GameSession)
                .WithMany(g => g.Players)
                .HasForeignKey(e => e.GameSessionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Turn>(entity =>
        {
            entity.HasKey(e => e.TurnRecordId);
            entity.Property(e => e.TurnId).IsRequired().HasMaxLength(4);
            entity.Property(e => e.TurnNumber).IsRequired();
            entity.Property(e => e.ScoreText).IsRequired().HasMaxLength(16);

            entity.HasOne(e => e.GameSession)
                .WithMany(g => g.Turns)
                .HasForeignKey(e => e.GameSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Player)
                .WithMany(p => p.Turns)
                .HasForeignKey(e => e.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.GameSessionId, e.PlayerId, e.TurnId }).IsUnique();
            entity.HasIndex(e => new { e.GameSessionId, e.PlayerId, e.TurnNumber }).IsUnique();
        });
    }
}