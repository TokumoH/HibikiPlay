using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class MusicaMap : IEntityTypeConfiguration<Musica>
    {
        public void Configure(EntityTypeBuilder<Musica> builder)
        {
            builder.ToTable("Musica");
            builder.HasKey(m => m.id);
            builder.Property(m => m.nome).IsRequired(true).HasMaxLength(250);
            builder.HasIndex(m => m.nome).IsUnique(false);
            builder.Property(m => m.duracao).IsRequired(true);
            builder.Property(m => m.arquivo).IsRequired(false).HasMaxLength(250);
            builder.HasIndex(m => m.arquivo).IsUnique();
            builder.Property(m => m.cover).IsRequired(false).HasMaxLength(250);
            builder.Property(m => m.data_lancamento).IsRequired(true).HasDefaultValueSql("now()");
            builder.Navigation(m => m.Artista).AutoInclude();
            builder.Navigation(m => m.Album).AutoInclude();
            builder.Navigation(m => m.MusicaGeneros).AutoInclude();
            builder.Navigation(m => m.MusicaFeatureds).AutoInclude();

        }
    }
}
