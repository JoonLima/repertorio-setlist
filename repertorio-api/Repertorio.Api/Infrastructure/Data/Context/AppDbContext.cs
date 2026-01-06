using Microsoft.EntityFrameworkCore;
using Repertorio.Api.Domain.Entities;

namespace Repertorio.Api.Infrastructure.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Musica> Musicas => Set<Musica>();
    public DbSet<Setlist> Setlists => Set<Setlist>();
    public DbSet<SetlistMusica> SetlistMusicas => Set<SetlistMusica>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
