namespace Repertorio.Api.DTOs.SetList;

public class ReordenarMusicaSetlistRequestDTO
{
  public Guid MusicaId { get; set; }
  public int NovaOrdem { get; set; }
}
