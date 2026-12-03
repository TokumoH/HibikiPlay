using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class MusicaFeaturedMap : IEntityTypeConfiguration<MusicaFeatured>
    {
        public void Configure(EntityTypeBuilder<MusicaFeatured> builder)
        {
            builder.ToTable("MusicaFeatured");
            builder.HasKey(mf => new { mf.MusicaId, mf.ArtistaId });
            builder.HasOne(mf => mf.Musica)
                .WithMany(m => m.MusicaFeatureds)
                .HasForeignKey(mf => mf.MusicaId);
            builder.HasOne(mf => mf.Artista)
                .WithMany(a => a.MusicaFeatureds)
                .HasForeignKey(mf => mf.ArtistaId);
        }
    }
}
