using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class AlbumMap : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.ToTable("Album");
            builder.HasKey(a => a.id);
            builder.Property(a => a.nome).IsRequired(true).HasMaxLength(250);
            builder.Property(a => a.cover).IsRequired(true);
            builder.HasOne(a => a.Artista).WithMany(ar => ar.Albuns).IsRequired(true);
            builder.Navigation(a => a.Artista).AutoInclude();
            builder.Navigation(a => a.AlbumGeneros).AutoInclude();
        }
    
    }
}
