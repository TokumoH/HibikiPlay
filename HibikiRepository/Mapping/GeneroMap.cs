using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class GeneroMap : IEntityTypeConfiguration<Genero>
    {
        public void Configure(EntityTypeBuilder<Genero> builder)
        {
            builder.ToTable("Genero");
            builder.HasKey(g => g.id);
            builder.HasIndex(g => g.id).IsUnique(true);
            builder.Property(g => g.nome).IsRequired(true).HasMaxLength(250);
            builder.HasIndex(g => g.nome).IsUnique();
        }
    }
}
