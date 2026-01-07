namespace Repertorio.Api.DTOs.SetList;

public class SetlistResponseDTO
{
  public Guid Id { get; set; }
  public string Nome { get; set; } = null!;
  public DateTime DataCriacao { get; set; }
  public bool Ativo { get; set; }

  public IEnumerable<SetlistMusicaResponseDTO> Musicas { get; set; } = [];
}

