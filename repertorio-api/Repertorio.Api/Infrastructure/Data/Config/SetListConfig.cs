using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Repertorio.Api.Domain.Entities;

public class SetlistConfig : IEntityTypeConfiguration<Setlist>
{
    public void Configure(EntityTypeBuilder<Setlist> entity)
    {
        entity.ToTable("setlists");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Nome)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(x => x.DataCriacao)
            .IsRequired();

        entity.Property(x => x.Ativo)
            .IsRequired();
    }
}
