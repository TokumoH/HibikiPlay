using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class ArtistaMap : IEntityTypeConfiguration<Artista>
    {
        public void Configure(EntityTypeBuilder<Artista> builder)
        {
            builder.ToTable("Artista");
            builder.HasKey(a => a.id);
            builder.HasIndex(a => a.id).IsUnique(true);
            builder.Property(a => a.nome).IsRequired(true).HasMaxLength(250);
            builder.Navigation(a => a.ArtistaGeneros).AutoInclude();
        }
    }
}
