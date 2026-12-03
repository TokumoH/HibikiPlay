using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class PlaylistMap : IEntityTypeConfiguration<Playlist>
    {
        public void Configure(EntityTypeBuilder<Playlist> builder)
        {
            builder.ToTable("Playlist");
            builder.HasKey(p => p.id);
            builder.HasIndex(p => p.id).IsUnique(true);
            builder.Property(p => p.nome).IsRequired(true).HasMaxLength(250);
            builder.Property(p => p.cover).IsRequired(true).HasMaxLength(250);
            builder.HasOne(p => p.Users).WithMany(u => u.Playlists).IsRequired(true);
            builder.Navigation(p => p.Users).AutoInclude();
            builder.Navigation(p => p.MusicaPlaylists).AutoInclude();
        }
    }
}
