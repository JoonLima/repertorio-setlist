using System.ComponentModel.DataAnnotations;

namespace Repertorio.Api.Application.DTOs.Musica;

public class CriarMusicaRequestDTO
{
    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = null!;

    [MaxLength(10)]
    public string? Tom { get; set; }

    public int? Bpm { get; set; }

    [MaxLength(100)]
    public string? Categoria { get; set; }

    [MaxLength(500)]
    public string? Observacoes { get; set; }

    public bool Favorito { get; set; }
}

