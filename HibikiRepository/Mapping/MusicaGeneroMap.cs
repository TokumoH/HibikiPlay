using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class MusicaGeneroMap : IEntityTypeConfiguration<MusicaGenero>
    {
        public void Configure(EntityTypeBuilder<MusicaGenero> builder)
        {
            builder.ToTable("MusicaGenero");
            builder.HasKey(mg => new { mg.MusicaId, mg.GeneroId });
            builder.HasOne(mg => mg.Musica)
                .WithMany(m => m.MusicaGeneros)
                .HasForeignKey(mg => mg.MusicaId);
            builder.HasOne(mg => mg.Genero)
                .WithMany(g => g.MusicaGeneros)
                .HasForeignKey(mg => mg.GeneroId);
        }
    }
}
