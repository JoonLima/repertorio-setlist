using AutoMapper;
using Repertorio.Api.Application.Interfaces;
using Repertorio.Api.Domain.Entities;
using Repertorio.Api.DTOs.SetList;
using Repertorio.Api.Infrastructure.Interfaces;
using Repertorio.Api.Repositories.Musicas;
using Repertorio.Api.Repositories.Setlists;

namespace Repertorio.Api.Application.Services;

public class SetlistService : ISetlistService
{
  private readonly ISetlistRepository _setlistRepository;
  private readonly IMusicaRepository _musicaRepository;
  private readonly IMapper _mapper;

  public SetlistService(
      ISetlistRepository setlistRepository,
      IMusicaRepository musicaRepository,
      IMapper mapper)
  {
    _setlistRepository = setlistRepository;
    _musicaRepository = musicaRepository;
    _mapper = mapper;
  }

  // ---------- Setlist ----------

  public async Task<SetlistResponseDTO> CriarAsync(CriarSetlistRequestDTO request)
  {
    var setlist = new Setlist
    {
      Id = Guid.NewGuid(),
      Nome = request.Nome,
      DataCriacao = DateTime.UtcNow,
      Ativo = true
    };

    await _setlistRepository.CriarAsync(setlist);

    return _mapper.Map<SetlistResponseDTO>(setlist);
  }

  public async Task<bool> EditarAsync(Guid id, EditarSetlistRequestDTO request)
  {
    var setlist = await _setlistRepository.ObterPorIdAsync(id);
    if (setlist is null) return false;

    if (request.Nome is not null)
      setlist.Nome = request.Nome;

    if (request.Ativo.HasValue)
      setlist.Ativo = request.Ativo.Value;

    await _setlistRepository.SalvarAlteracoesAsync();
    return true;
  }

  public async Task<bool> ExcluirAsync(Guid id)
  {
    var setlist = await _setlistRepository.ObterPorIdAsync(id);
    if (setlist is null) return false;

    await _setlistRepository.ExcluirAsync(setlist);
    return true;
  }

  public async Task<SetlistResponseDTO?> ObterPorIdAsync(Guid id)
  {
    var setlist = await _setlistRepository.ObterPorIdAsync(id);
    if (setlist is null) return null;

    return _mapper.Map<SetlistResponseDTO>(setlist);
  }

  public async Task<IEnumerable<SetlistResumoResponseDTO>> ObterTodosAsync()
  {
    var setlists = await _setlistRepository.ObterTodosAsync();
    return _mapper.Map<IEnumerable<SetlistResumoResponseDTO>>(setlists);
  }

  // ---------- Músicas no Setlist ----------

  public async Task<bool> AdicionarMusicaAsync(
      Guid setlistId,
      AdicionarMusicaSetlistRequestDTO request)
  {
    var setlist = await _setlistRepository.ObterPorIdAsync(setlistId);

    if (setlist is null) return false;

    var musicaJaExisteNoSetList = await _setlistRepository.MusicaJaExisteAsync(
        setlistId,
        request.MusicaId);

    if (musicaJaExisteNoSetList) return false;

    var setlistMusica = new SetlistMusica
    {
      SetlistId = setlistId,
      MusicaId = request.MusicaId,
      Ordem = request.Ordem
    };

    await _setlistRepository.AdicionarMusicaAsync(setlistMusica);
    return true;
  }

  public async Task<bool> RemoverMusicaAsync(Guid setlistId, Guid musicaId)
  {
    var setlistMusica = await _setlistRepository
        .ObterSetlistMusicaAsync(setlistId, musicaId);

    if (setlistMusica is null) return false;

    await _setlistRepository.RemoverMusicaAsync(setlistMusica);
    return true;
  }
}
