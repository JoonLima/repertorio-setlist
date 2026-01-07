using AutoMapper;
using Repertorio.Api.Application.DTOs.Musica;
using Repertorio.Api.Application.Interfaces;
using Repertorio.Api.Domain.Entities;
using Repertorio.Api.Infrastructure.Interfaces;
using Repertorio.Api.Repositories.Musicas;

namespace Repertorio.Api.Application.Services;

public class MusicaService : IMusicaService
{
    private readonly IMusicaRepository _repository;
    private readonly IMapper _mapper;

    public MusicaService(IMusicaRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<MusicaResponseDTO> CriarAsync(CriarMusicaRequestDTO request)
    {
        var musica = new Musica(
            request.Nome,
            request.Tom,
            request.Bpm,
            request.Categoria,
            request.Observacoes,
            request.Favorito
        );

        await _repository.CriarAsync(musica);

        return _mapper.Map<MusicaResponseDTO>(musica);
    }

    public async Task<bool> EditarAsync(Guid id, EditarMusicaRequestDTO request)
    {
        var musica = await _repository.ObterPorIdAsync(id);

        if (musica is null) return false;

        musica.Atualizar(
            request.Nome,
            request.Tom,
            request.Bpm,
            request.Categoria,
            request.Observacoes,
            request.Favorito
        );

        await _repository.SalvarAlteracoesAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(Guid id)
    {
        var musica = await _repository.ObterPorIdAsync(id);

        if (musica is null) return false;

        await _repository.ExcluirAsync(musica);
        return true;
    }

    public async Task<MusicaResponseDTO?> ObterPorIdAsync(Guid id)
    {
        var musica = await _repository.ObterPorIdAsync(id);

        if (musica is null) return null;

        return _mapper.Map<MusicaResponseDTO>(musica);
    }

    public async Task<IEnumerable<MusicaResponseDTO>> ObterTodosAsync()
    {
        var musicas = await _repository.ObterTodosAsync();

        return _mapper.Map<IEnumerable<MusicaResponseDTO>>(musicas);
    }
}
