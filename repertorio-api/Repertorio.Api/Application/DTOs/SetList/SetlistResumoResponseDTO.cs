namespace Repertorio.Api.DTOs.SetList;

public class SetlistResumoResponseDTO
{
  public Guid Id { get; set; }
  public string Nome { get; set; } = null!;
  public bool Ativo { get; set; }
  public int TotalMusicas { get; set; }
}
