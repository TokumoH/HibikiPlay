using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(u => u.id);
            builder.HasIndex(u => u.id).IsUnique(true);
            builder.Property(u => u.nome).IsRequired(true).HasMaxLength(250);
            builder.HasIndex(u => u.nome).IsUnique();
            builder.Property(u => u.email).IsRequired(true).HasMaxLength(250);
            builder.HasIndex(u => u.email).IsUnique(true);
            builder.Property(u => u.senha).IsRequired(true).HasMaxLength(250);
        }
    }
}
