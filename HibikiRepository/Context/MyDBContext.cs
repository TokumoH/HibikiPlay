using HibikiDomain;
using HibikiRepository.Mapping;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Context
{
    public partial class MyDBContext : DbContext
    {
        public DbSet<Artista> Artista { get; set; }
        public DbSet<Album> Album { get; set; }
        public DbSet<Musica> Musica { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Genero> Genero { get; set; }
        public DbSet<Playlist> Playlist { get; set; }
        public DbSet<Reproducao> Reproducao { get; set; }
        public DbSet<MusicaGenero> MusicaGenero { get; set; }
        public DbSet<MusicaFeatured> MusicaFeatured { get; set; }
        public DbSet<MusicaPlaylist> MusicaPlaylist { get; set; }
        public DbSet<ArtistaGenero> ArtistaGenero { get; set; }
        public DbSet<AlbumGenero> AlbumGenero { get; set; }
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            Database.EnsureCreated();
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Genero>(new GeneroMap().Configure);
            modelBuilder.Entity<MusicaFeatured>(new MusicaFeaturedMap().Configure);
            modelBuilder.Entity<MusicaPlaylist>(new MusicaPlaylistMap().Configure);
            modelBuilder.Entity<ArtistaGenero>(new ArtistaGeneroMap().Configure);
            modelBuilder.Entity<AlbumGenero>(new AlbumGeneroMap().Configure);
            modelBuilder.Entity<MusicaGenero>(new MusicaGeneroMap().Configure);
            modelBuilder.Entity<Artista>(new ArtistaMap().Configure);
            modelBuilder.Entity<Album>(new AlbumMap().Configure);
            modelBuilder.Entity<Musica>(new MusicaMap().Configure);
            modelBuilder.Entity<Usuario>(new UsuarioMap().Configure);
            modelBuilder.Entity<Playlist>(new PlaylistMap().Configure);
            modelBuilder.Entity<Reproducao>(new ReproducaoMap().Configure);
        }
    }
}
