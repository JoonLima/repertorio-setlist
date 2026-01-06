namespace Repertorio.Api.Domain.Entities;

public class SetlistMusica
{
    public Guid SetlistId { get; set; }
    public Setlist Setlist { get; set; } = null!;

    public Guid MusicaId { get; set; }
    public Musica Musica { get; set; } = null!;

    public int Ordem { get; set; }
}
