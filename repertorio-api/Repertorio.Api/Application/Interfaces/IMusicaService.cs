using Repertorio.Api.Application.DTOs.Musica;

namespace Repertorio.Api.Application.Interfaces;

public interface IMusicaService
{
    Task<MusicaResponseDTO> CriarAsync(CriarMusicaRequestDTO request);
    Task<bool> EditarAsync(Guid id, EditarMusicaRequestDTO request);
    Task<bool> ExcluirAsync(Guid id);
    Task<MusicaResponseDTO?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<MusicaResponseDTO>> ObterTodosAsync();
}
