namespace Repertorio.Api.Repositories.Musicas;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repertorio.Api.Domain.Entities;
using Repertorio.Api.Infrastructure.Data.Context;
using Repertorio.Api.Infrastructure.Interfaces;

public class MusicaRepository : IMusicaRepository
{
    private readonly AppDbContext _context;

    public MusicaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Musica> CriarAsync(Musica musica)
    {
        _context.Musicas.Add(musica);
        await _context.SaveChangesAsync();
        return musica;
    }

    public async Task<Musica?> ObterPorIdAsync(Guid id)
    {
        return await _context.Musicas.FindAsync(id);
    }

    public async Task<IEnumerable<Musica>> ObterTodosAsync()
    {
        return await _context.Musicas.AsNoTracking().ToListAsync();
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Musica musica)
    {
        _context.Musicas.Remove(musica);
        await _context.SaveChangesAsync();
    }
}
