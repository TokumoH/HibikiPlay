using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class AlbumGeneroMap : IEntityTypeConfiguration<AlbumGenero>
    {
        public void Configure(EntityTypeBuilder<AlbumGenero> builder)
        {
            builder.ToTable("AlbumGenero");
            builder.HasKey(ag => new { ag.AlbumId, ag.GeneroId });
            builder.HasOne(ag => ag.Album)
                .WithMany(a => a.AlbumGeneros)
                .HasForeignKey(ag => ag.AlbumId);
            builder.HasOne(ag => ag.Genero)
                .WithMany(g => g.AlbumGeneros)
                .HasForeignKey(ag => ag.GeneroId);
        }
    }
}
