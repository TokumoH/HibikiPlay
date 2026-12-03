using HibikiDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Mapping
{
    public class MusicaPlaylistMap : IEntityTypeConfiguration<MusicaPlaylist>
    {
        public void Configure(EntityTypeBuilder<MusicaPlaylist> builder)
        {
            builder.ToTable("MusicaPlaylist");
            builder.HasKey(mp => new { mp.MusicaId, mp.PlaylistId });
            builder.HasOne(mp => mp.Musica)
                .WithMany(m => m.MusicaPlaylists)
                .HasForeignKey(mp => mp.MusicaId);
            builder.HasOne(mp => mp.Playlist)
                .WithMany(p => p.MusicaPlaylists)
                .HasForeignKey(mp => mp.PlaylistId);
        }
    }
}
