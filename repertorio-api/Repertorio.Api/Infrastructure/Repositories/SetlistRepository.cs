using Microsoft.EntityFrameworkCore;
using Repertorio.Api.Domain.Entities;
using Repertorio.Api.Infrastructure.Data.Context;
using Repertorio.Api.Infrastructure.Interfaces;

namespace Repertorio.Api.Repositories.Setlists;

public class SetlistRepository : ISetlistRepository
{
  private readonly AppDbContext _context;

  public SetlistRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task CriarAsync(Setlist setlist)
  {
    await _context.Setlists.AddAsync(setlist);
    await _context.SaveChangesAsync();
  }

  public async Task<Setlist?> ObterPorIdAsync(Guid id)
  {
    return await _context.Setlists
        .Include(s => s.Musicas)
            .ThenInclude(sm => sm.Musica)
        .FirstOrDefaultAsync(s => s.Id == id);
  }

  public async Task<IEnumerable<Setlist>> ObterTodosAsync()
  {
    return await _context.Setlists
        .Include(s => s.Musicas)
        .ToListAsync();
  }

  public async Task ExcluirAsync(Setlist setlist)
  {
    _context.Setlists.Remove(setlist);
    await _context.SaveChangesAsync();
  }

  public async Task SalvarAlteracoesAsync()
  {
    await _context.SaveChangesAsync();
  }

  // -------- SetlistMusica --------

  public async Task<bool> MusicaJaExisteAsync(Guid setlistId, Guid musicaId)
  {
    return await _context.SetlistMusicas
        .AnyAsync(sm => sm.SetlistId == setlistId && sm.MusicaId == musicaId);
  }

  public async Task AdicionarMusicaAsync(SetlistMusica setlistMusica)
  {
    await _context.SetlistMusicas.AddAsync(setlistMusica);
    await _context.SaveChangesAsync();
  }

  public async Task RemoverMusicaAsync(SetlistMusica setlistMusica)
  {
    _context.SetlistMusicas.Remove(setlistMusica);
    await _context.SaveChangesAsync();
  }

  public async Task<SetlistMusica?> ObterSetlistMusicaAsync(Guid setlistId, Guid musicaId)
  {
    return await _context.SetlistMusicas
        .FirstOrDefaultAsync(sm =>
            sm.SetlistId == setlistId &&
            sm.MusicaId == musicaId);
  }
}
