using Microsoft.EntityFrameworkCore;

namespace Ellen.Database;

public sealed class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<PlayerEntity> Players => Set<PlayerEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountEntity>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(value => value.Aid);
            entity.Property(value => value.Aid).UseAutoincrement();
            entity.Property(value => value.Username).HasMaxLength(512);
            entity.Property(value => value.NormalizedUsername).HasMaxLength(512);
            entity.HasIndex(value => value.NormalizedUsername).IsUnique().HasFilter("NormalizedUsername <> ''");
            entity.HasIndex(value => value.Mobile).IsUnique().HasFilter("Mobile <> ''");
        });
        modelBuilder.Entity<PlayerEntity>(entity =>
        {
            entity.ToTable("players");
            entity.HasKey(value => value.Uid);
            entity.Property(value => value.Uid).UseAutoincrement();
            entity.Property(value => value.Data).HasColumnType("BLOB");
            entity.HasIndex(value => new { value.AccountId, value.ChannelId }).IsUnique();
            entity.HasOne<AccountEntity>().WithMany().HasForeignKey(value => value.AccountId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
