namespace Repertorio.Api.Domain.Entities;

public class Musica
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = null!;
    public string? Tom { get; private set; }
    public int? Bpm { get; private set; }
    public string? Categoria { get; private set; }
    public string? Observacoes { get; private set; }
    public bool Favorito { get; private set; }
    public ICollection<SetlistMusica> Setlists { get; set; } = [];

    protected Musica() { }

    public Musica(
        string nome,
        string? tom,
        int? bpm,
        string? categoria,
        string? observacoes,
        bool favorito = false)
    {
        Nome = nome;
        Tom = tom;
        Bpm = bpm;
        Categoria = categoria;
        Observacoes = observacoes;
        Favorito = favorito;
    }

    public void Atualizar(
        string nome,
        string? tom,
        int? bpm,
        string? categoria,
        string? observacoes,
        bool favorito)
    {
        Nome = nome;
        Tom = tom;
        Bpm = bpm;
        Categoria = categoria;
        Observacoes = observacoes;
        Favorito = favorito;
    }
}
