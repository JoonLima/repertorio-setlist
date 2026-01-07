using Repertorio.Api.Domain.Entities;

namespace Repertorio.Api.Infrastructure.Interfaces;

public interface ISetlistRepository
{
  Task CriarAsync(Setlist setlist);
  Task<Setlist?> ObterPorIdAsync(Guid id);
  Task<IEnumerable<Setlist>> ObterTodosAsync();
  Task ExcluirAsync(Setlist setlist);
  Task SalvarAlteracoesAsync();

  // SetlistMusica
  Task<bool> MusicaJaExisteAsync(Guid setlistId, Guid musicaId);
  Task AdicionarMusicaAsync(SetlistMusica setlistMusica);
  Task RemoverMusicaAsync(SetlistMusica setlistMusica);
  Task<SetlistMusica?> ObterSetlistMusicaAsync(Guid setlistId, Guid musicaId);
}
