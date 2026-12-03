using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class ReproducaoMap : IEntityTypeConfiguration<Reproducao>
    {
        public void Configure(EntityTypeBuilder<Reproducao> builder)
        {
            builder.ToTable("Reproducao");
            builder.HasOne(r => r.Musica)
                .WithMany(m => m.Reproducoes)
                .HasForeignKey(r => r.MusicaId);
            builder.HasOne(u => u.Usuario)
                .WithMany(u => u.Reproducoes)
                .HasForeignKey(r => r.UsuarioId);
            builder.HasKey(r => r.id);
            builder.HasIndex(r => r.id).IsUnique(true);
            builder.Property(r => r.data_hora).IsRequired(true).HasDefaultValueSql("now()");
            builder.Navigation(r => r.Usuario).AutoInclude();
            builder.Navigation(r => r.Musica).AutoInclude();
        }
    }
}
