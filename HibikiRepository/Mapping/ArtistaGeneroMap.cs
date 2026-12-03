using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class ArtistaGeneroMap : IEntityTypeConfiguration<ArtistaGenero>
    {
        public void Configure(EntityTypeBuilder<ArtistaGenero> builder)
        {
            builder.ToTable("ArtistaGenero");
            builder.HasKey(ag => new { ag.ArtistaId, ag.GeneroId });
            builder.HasOne(ag => ag.Artista)
                .WithMany(a => a.ArtistaGeneros)
                .HasForeignKey(ag => ag.ArtistaId);
            builder.HasOne(ag => ag.Genero)
                .WithMany(g => g.ArtistaGeneros)
                .HasForeignKey(ag => ag.GeneroId);
        }
    }
}
