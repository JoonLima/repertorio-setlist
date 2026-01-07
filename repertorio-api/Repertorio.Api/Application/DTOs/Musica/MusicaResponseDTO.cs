namespace Repertorio.Api.Application.DTOs.Musica;

public class MusicaResponseDTO
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = null!;
    public string? Tom { get; set; }
    public int? Bpm { get; set; }
    public string? Categoria { get; set; }
    public string? Observacoes { get; set; }
    public bool Favorito { get; set; }
}

