namespace Repertorio.Api.DTOs.SetList;

public class SetlistMusicaResponseDTO
{
  public Guid MusicaId { get; set; }
  public string Nome { get; set; } = null!;
  public int Ordem { get; set; }
}
