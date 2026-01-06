namespace Repertorio.Api.Domain.Entities;

public class Setlist
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = null!;
    public DateTime DataCriacao { get; set; }
    public bool Ativo { get; set; }
    public ICollection<SetlistMusica> Musicas { get; set; } = [];

}
