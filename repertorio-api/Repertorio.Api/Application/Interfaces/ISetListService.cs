using Repertorio.Api.DTOs.SetList;

namespace Repertorio.Api.Application.Interfaces;

public interface ISetlistService
{
  Task<SetlistResponseDTO> CriarAsync(CriarSetlistRequestDTO request);
  Task<bool> EditarAsync(Guid id, EditarSetlistRequestDTO request);
  Task<bool> ExcluirAsync(Guid id);

  Task<SetlistResponseDTO?> ObterPorIdAsync(Guid id);
  Task<IEnumerable<SetlistResumoResponseDTO>> ObterTodosAsync();

  Task<bool> AdicionarMusicaAsync(Guid setlistId, AdicionarMusicaSetlistRequestDTO request);
  Task<bool> RemoverMusicaAsync(Guid setlistId, Guid musicaId);
}
