using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Repertorio.Api.Domain.Entities;

public class SetlistMusicaConfig : IEntityTypeConfiguration<SetlistMusica>
{
    public void Configure(EntityTypeBuilder<SetlistMusica> entity)
    {
        entity.ToTable("setlist_musicas");

        entity.HasKey(x => new { x.SetlistId, x.MusicaId });

        entity.Property(x => x.Ordem)
            .IsRequired();

        entity.HasOne(x => x.Setlist)
            .WithMany(s => s.Musicas)
            .HasForeignKey(x => x.SetlistId);

        entity.HasOne(x => x.Musica)
            .WithMany(m => m.Setlists)
            .HasForeignKey(x => x.MusicaId);
    }
}
