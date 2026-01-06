using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Repertorio.Api.Domain.Entities;

public class MusicaConfig : IEntityTypeConfiguration<Musica>
{
    public void Configure(EntityTypeBuilder<Musica> entity)
    {
        entity.ToTable("musicas");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Nome)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(x => x.Tom)
            .HasMaxLength(50);

        entity.Property(x => x.Categoria)
            .HasMaxLength(100);

        entity.Property(x => x.Observacoes)
            .HasMaxLength(500);

        entity.Property(x => x.Favorito)
            .IsRequired();
    }
}
