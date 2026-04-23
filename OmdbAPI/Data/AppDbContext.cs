using Microsoft.EntityFrameworkCore;
using OmdbShared.Models;

namespace OmdbAPI.Data;

public class AppDbContext : DbContext
{
    public DbSet<SearchHistoryEntry> SearchHistory => Set<SearchHistoryEntry>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SearchHistoryEntry>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<SearchHistoryEntry>()
            .Property(x => x.Query)
            .IsRequired();

        modelBuilder.Entity<SearchHistoryEntry>()
            .Property(x => x.Timestamp)
            .IsRequired();
    }
}