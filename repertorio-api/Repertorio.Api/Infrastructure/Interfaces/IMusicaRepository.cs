using Repertorio.Api.Domain.Entities;

namespace Repertorio.Api.Infrastructure.Interfaces;

public interface IMusicaRepository
{
    Task<Musica> CriarAsync(Musica musica);
    Task<Musica?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Musica>> ObterTodosAsync();
    Task SalvarAlteracoesAsync();
    Task ExcluirAsync(Musica musica);
}

