using HibikiDomain;
using HibikiRepository.Mapping;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HibikiTeste
{
    [TestClass]
    [DoNotParallelize]
    public class TesteHibikiRepository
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
            public MyDBContext()
            {
                Database.EnsureCreated();
            }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                base.OnConfiguring(optionsBuilder);
                var server = "localhost";
                var port = "5432";
                var username = "postgres";
                var password = "45682"; 
                var database = "HibikiDB";
                var conStr = $"Host={server};Port={port};User Id={username};Password={password};Database={database};";
                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseNpgsql(conStr);
                }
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

        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
        }

   
        private Genero ObterGenero(MyDBContext db, string nome)
        {
            var genero = db.Genero.FirstOrDefault(g => g.nome == nome);
            if (genero == null)
            {
                genero = new Genero { nome = nome };
                db.Genero.Add(genero);
                db.SaveChanges();
            }
            return genero;
        }

        private Artista ObterArtista(MyDBContext db)
        {
            var artista = db.Artista.FirstOrDefault(a => a.nome == "The Strokes");
            if (artista == null)
            {
                artista = new Artista { nome = "The Strokes" };
                db.Artista.Add(artista);
                db.SaveChanges();
            }
            return artista;
        }

        private Usuario ObterUsuario(MyDBContext db)
        {
            var usuario = db.Usuario.FirstOrDefault(u => u.email == "ana@email.com");
            if (usuario == null)
            {
                usuario = new Usuario { nome = "Ana Souza", email = "ana@email.com", senha = "senha1234" };
                db.Usuario.Add(usuario);
                db.SaveChanges();
            }
            return usuario;
        }

        private Musica ObterMusica(MyDBContext db)
        {
            var arquivo = new Uri("file:///C:/Musicas/bad_decisions.mp3");
            var musica = db.Musica.FirstOrDefault(m => m.arquivo == arquivo);
            if (musica == null)
            {
                var artista = ObterArtista(db);
                var genero = ObterGenero(db, "Indie Rock");
                var album = new Album
                {
                    nome = "The New Abnormal",
                    Artista = artista,
                    cover = new Uri("https://upload.wikimedia.org/wikipedia/en/0/0c/The_Strokes_-_The_New_Abnormal.png"),
                    AlbumGeneros = new List<AlbumGenero>
                    {
                        new AlbumGenero { Genero = genero }
                    }
                };
                musica = new Musica
                {
                    nome = "Bad Decisions",
                    duracao = new TimeSpan(0, 4, 53),
                    arquivo = arquivo,
                    cover = new Uri("https://upload.wikimedia.org/wikipedia/en/0/0c/The_Strokes_-_The_New_Abnormal.png"),
                    Album = album,
                    Artista = artista,
                    MusicaGeneros = new List<MusicaGenero>
                    {
                        new MusicaGenero { Genero = genero }
                    }
                };
                db.Musica.Add(musica);
                db.SaveChanges();
            }
            return musica;
        }

        [TestMethod]
        public void CriarBanco()
        {
            using (var db = new MyDBContext())
            {
                ObterGenero(db, "Indie Rock");
                ObterGenero(db, "Pop");
                ObterGenero(db, "Rap");
                ObterArtista(db);
                ObterUsuario(db);
            }
        }

        [TestMethod]
        public void CriarAlbumMusica()
        {
            using (var db = new MyDBContext())
            {
                var musica = ObterMusica(db);
                Console.WriteLine(JsonSerializer.Serialize(musica, OptionsJson()));
                Assert.IsTrue(musica.id > 0);
            }
        }

        [TestMethod]
        public void CriarPlaylist()
        {
            using (var db = new MyDBContext())
            {
                var playlist = new Playlist
                {
                    nome = "Favoritas",
                    Users = ObterUsuario(db),
                    cover = new Uri("https://example.com/capas/favoritas.png"),
                    MusicaPlaylists = new List<MusicaPlaylist>
                    {
                        new MusicaPlaylist
                        {
                            Musica = ObterMusica(db),
                            Posicao = 1,
                            data_adicao = DateTime.UtcNow
                        }
                    }
                };
                db.Playlist.Add(playlist);
                db.SaveChanges();
                Console.WriteLine(JsonSerializer.Serialize(playlist, OptionsJson()));
                Assert.IsTrue(playlist.id > 0);
            }
        }

        [TestMethod]
        public void CriarReproducao()
        {
            using (var db = new MyDBContext())
            {
                var reproducao = new Reproducao
                {
                    Usuario = ObterUsuario(db),
                    Musica = ObterMusica(db)
                };
                db.Reproducao.Add(reproducao);
                db.SaveChanges();
                Console.WriteLine(JsonSerializer.Serialize(reproducao, OptionsJson()));
                Assert.IsTrue(reproducao.id > 0);
            }
        }

        [TestMethod]
        public void ListarGenero()
        {
            using (var db = new MyDBContext())
            {
                foreach (var item in db.Genero)
                {
                    Console.WriteLine(JsonSerializer.Serialize(item, OptionsJson()));
                }
            }
        }

        [TestMethod]
        public void ListarMusica()
        {
            using (var db = new MyDBContext())
            {
                foreach (var item in db.Musica)
                {
                    Console.WriteLine(JsonSerializer.Serialize(item, OptionsJson()));
                }
            }
        }
    }
}
