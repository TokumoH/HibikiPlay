using AutoMapper;
using FluentValidation;
using HibikiDomain;
using HibikiDomain.Base;
using HibikiRepository.Base;
using HibikiRepository.Context;
using HibikiServices.Base;
using HibikiServices.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HibikiTeste
{
    [TestClass]
    [DoNotParallelize]
    public class TesteHibikiService
    {
        private ServiceCollection services;
        public ServiceProvider configureServices()
        {
            var conStr = $"Host=localhost;Port=5432;Username=postgres;Password=45682;Database=HibikiDB;"; 

            services = new ServiceCollection();
            services.AddDbContext<MyDBContext>(options => options.UseNpgsql(conStr));

            services.AddScoped<IBaseRepository<Genero>, BaseRepository<Genero>>();
            services.AddScoped<IBaseRepository<Artista>, BaseRepository<Artista>>();
            services.AddScoped<IBaseRepository<Usuario>, BaseRepository<Usuario>>();
            services.AddScoped<IBaseRepository<Album>, BaseRepository<Album>>();
            services.AddScoped<IBaseRepository<Musica>, BaseRepository<Musica>>();
            services.AddScoped<IBaseRepository<Playlist>, BaseRepository<Playlist>>();
            services.AddScoped<IBaseRepository<Reproducao>, BaseRepository<Reproducao>>();

            services.AddScoped<IBaseService<Genero>, BaseService<Genero>>();
            services.AddScoped<IBaseService<Artista>, BaseService<Artista>>();
            services.AddScoped<IBaseService<Usuario>, BaseService<Usuario>>();
            services.AddScoped<IBaseService<Album>, BaseService<Album>>();
            services.AddScoped<IBaseService<Musica>, BaseService<Musica>>();
            services.AddScoped<IBaseService<Playlist>, BaseService<Playlist>>();
            services.AddScoped<IBaseService<Reproducao>, BaseService<Reproducao>>();

     
            services.AddSingleton(new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Genero, Genero>();
                cfg.CreateMap<Artista, Artista>();
                cfg.CreateMap<Usuario, Usuario>();
                cfg.CreateMap<Album, Album>()
                    .ForMember(d => d.Artista, o => o.Ignore())
                    .AfterMap((s, d) => d.Artista = s.Artista);
                cfg.CreateMap<Musica, Musica>()
                    .ForMember(d => d.Album, o => o.Ignore())
                    .ForMember(d => d.Artista, o => o.Ignore())
                    .AfterMap((s, d) => { d.Album = s.Album; d.Artista = s.Artista; });
                cfg.CreateMap<Playlist, Playlist>()
                    .ForMember(d => d.Users, o => o.Ignore())
                    .AfterMap((s, d) => d.Users = s.Users);
                cfg.CreateMap<Reproducao, Reproducao>()
                    .ForMember(d => d.Musica, o => o.Ignore())
                    .AfterMap((s, d) => d.Musica = s.Musica);
            }, NullLoggerFactory.Instance).CreateMapper());

            return services.BuildServiceProvider();
        }

        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
        }

       
        private void Apagar<TypeEntity>(int id) where TypeEntity : IBaseEntity
        {
            if (id <= 0) return;
            try
            {
                var service = configureServices().GetService<IBaseService<TypeEntity>>();
                service.Delete(id);
            }
            catch
            {
                
            }
        }

       
        private Musica NovaMusica(string nome, string? arquivo, DateTime dataLancamento)
        {
            var artista = new Artista { nome = "Arctic Monkeys" };
            var album = new Album
            {
                nome = "Álbum de " + nome,
                Artista = artista,
                cover = new Uri("https://example.com/capas/album.png")
            };
            return new Musica
            {
                nome = nome,
                duracao = new TimeSpan(0, 4, 0),
                arquivo = arquivo is null ? null : new Uri(arquivo),
                cover = new Uri("https://example.com/capas/musica.png"),
                data_lancamento = dataLancamento,
                Album = album,
                Artista = artista
            };
        }

        [TestMethod]
        public void testGeneroService()
        {
            var serviceProvider = configureServices();
            var generoService = serviceProvider.GetService<IBaseService<Genero>>();
            int generoId = 0;
            try
            {
                var genero = new Genero { nome = "Jazz" };
                var result = generoService.Create<Genero, Genero, GeneroValidator>(genero);
                generoId = result.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));

                var lido = generoService.ReadById<Genero>(result.id);
                Assert.AreEqual("Jazz", lido.nome);
            }
            finally
            {
                Apagar<Genero>(generoId);
            }
        }

        [TestMethod]
        public void testArtistaService()
        {
            var serviceProvider = configureServices();
            var artistaService = serviceProvider.GetService<IBaseService<Artista>>();
            int artistaId = 0;
            try
            {
                var artista = new Artista { nome = "Arctic Monkeys" };
                var result = artistaService.Create<Artista, Artista, ArtistaValidator>(artista);
                artistaId = result.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Artista>(artistaId);
            }
        }

        [TestMethod]
        public void testUsuarioService()
        {
            var serviceProvider = configureServices();
            var usuarioService = serviceProvider.GetService<IBaseService<Usuario>>();
            int usuarioId = 0;
            try
            {
                var usuario = new Usuario { nome = "Bruno Lima", email = "bruno@email.com", senha = "senha1234" };
                var result = usuarioService.Create<Usuario, Usuario, UsuarioValidator>(usuario);
                usuarioId = result.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Usuario>(usuarioId);
            }
        }

        [TestMethod]
        public void testUsuarioInvalido()
        {
            var serviceProvider = configureServices();
            var usuarioService = serviceProvider.GetService<IBaseService<Usuario>>();
            var usuario = new Usuario { nome = "Sem Email", email = "isso-nao-e-email", senha = "123" };

            Assert.ThrowsExactly<ValidationException>(() =>
                usuarioService.Create<Usuario, Usuario, UsuarioValidator>(usuario));
        }

        [TestMethod]
        public void testAlbumService()
        {
            var serviceProvider = configureServices();
            var albumService = serviceProvider.GetService<IBaseService<Album>>();
            int albumId = 0, artistaId = 0;
            try
            {
                var album = new Album
                {
                    nome = "AM",
                    Artista = new Artista { nome = "Arctic Monkeys" },
                    cover = new Uri("https://example.com/capas/am.png")
                };
                var result = albumService.Create<Album, Album, AlbumValidator>(album);
                albumId = result.id;
                artistaId = result.Artista.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Album>(albumId);
                Apagar<Artista>(artistaId);
            }
        }

        [TestMethod]
        public void testMusicaService()
        {
            var serviceProvider = configureServices();
            var musicaService = serviceProvider.GetService<IBaseService<Musica>>();
            int musicaId = 0, albumId = 0, artistaId = 0;
            try
            {
                var musica = NovaMusica("Do I Wanna Know?", "file:///C:/Musicas/teste_servico_do_i_wanna_know.mp3", DateTime.UtcNow);
                var result = musicaService.Create<Musica, Musica, MusicaValidator>(musica);
                musicaId = result.id;
                albumId = result.Album.id;
                artistaId = result.Artista.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Musica>(musicaId);
                Apagar<Album>(albumId);
                Apagar<Artista>(artistaId);
            }
        }

        [TestMethod]
        public void testMusicaPreLancamentoSemArquivo()
        {
            var serviceProvider = configureServices();
            var musicaService = serviceProvider.GetService<IBaseService<Musica>>();
            int musicaId = 0, albumId = 0, artistaId = 0;
            try
            {
                var musica = NovaMusica("Música Futura", null, DateTime.UtcNow.AddDays(10));
                var result = musicaService.Create<Musica, Musica, MusicaValidator>(musica);
                musicaId = result.id;
                albumId = result.Album.id;
                artistaId = result.Artista.id;
                Assert.IsNull(result.arquivo);
            }
            finally
            {
                Apagar<Musica>(musicaId);
                Apagar<Album>(albumId);
                Apagar<Artista>(artistaId);
            }
        }

        [TestMethod]
        public void testPlaylistService()
        {
            var serviceProvider = configureServices();
            var playlistService = serviceProvider.GetService<IBaseService<Playlist>>();
            int playlistId = 0, usuarioId = 0;
            try
            {
                var playlist = new Playlist
                {
                    nome = "Para estudar",
                    cover = new Uri("https://example.com/capas/estudar.png"),
                    Users = new Usuario { nome = "Carla Dias", email = "carla@email.com", senha = "senha1234" }
                };
                var result = playlistService.Create<Playlist, Playlist, PlaylistValidator>(playlist);
                playlistId = result.id;
                usuarioId = result.Users.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Playlist>(playlistId);
                Apagar<Usuario>(usuarioId);
            }
        }

        [TestMethod]
        public void testReproducaoService()
        {
            var serviceProvider = configureServices();
            var reproducaoService = serviceProvider.GetService<IBaseService<Reproducao>>();
            var musicaService = serviceProvider.GetService<IBaseService<Musica>>();
            var usuarioService = serviceProvider.GetService<IBaseService<Usuario>>();
            int reproducaoId = 0, musicaId = 0, albumId = 0, artistaId = 0, usuarioId = 0;
            try
            {
                var usuario = usuarioService.Create<Usuario, Usuario, UsuarioValidator>(
                    new Usuario { nome = "Diego Rocha", email = "diego@email.com", senha = "senha1234" });
                usuarioId = usuario.id;

                var musicaCriada = musicaService.Create<Musica, Musica, MusicaValidator>(
                    NovaMusica("505", "file:///C:/Musicas/teste_servico_505.mp3", DateTime.UtcNow.AddMinutes(-1)));
                musicaId = musicaCriada.id;
                albumId = musicaCriada.Album.id;
                artistaId = musicaCriada.Artista.id;

                // a Reproducao precisa da Musica carregada pelo repositório (para o validador ver data e arquivo)
                var musica = serviceProvider.GetService<IBaseRepository<Musica>>().ReadById(musicaId);
                var reproducao = new Reproducao
                {
                    UsuarioId = usuario.id,
                    MusicaId = musica.id,
                    Musica = musica
                };
                var result = reproducaoService.Create<Reproducao, Reproducao, ReproducaoValidator>(reproducao);
                reproducaoId = result.id;
                Console.WriteLine(JsonSerializer.Serialize(result, OptionsJson()));
                Assert.IsTrue(result.id > 0);
            }
            finally
            {
                Apagar<Reproducao>(reproducaoId);
                Apagar<Musica>(musicaId);
                Apagar<Album>(albumId);
                Apagar<Artista>(artistaId);
                Apagar<Usuario>(usuarioId);
            }
        }

        [TestMethod]
        public void testReproducaoMusicaNaoLancada()
        {
            var serviceProvider = configureServices();
            var reproducaoService = serviceProvider.GetService<IBaseService<Reproducao>>();
            var musicaService = serviceProvider.GetService<IBaseService<Musica>>();
            var usuarioService = serviceProvider.GetService<IBaseService<Usuario>>();
            int musicaId = 0, albumId = 0, artistaId = 0, usuarioId = 0;
            try
            {
                var usuario = usuarioService.Create<Usuario, Usuario, UsuarioValidator>(
                    new Usuario { nome = "Elisa Prado", email = "elisa@email.com", senha = "senha1234" });
                usuarioId = usuario.id;

                var musicaCriada = musicaService.Create<Musica, Musica, MusicaValidator>(
                    NovaMusica("Lançamento Futuro", null, DateTime.UtcNow.AddDays(10)));
                musicaId = musicaCriada.id;
                albumId = musicaCriada.Album.id;
                artistaId = musicaCriada.Artista.id;

                var musica = serviceProvider.GetService<IBaseRepository<Musica>>().ReadById(musicaId);
                var reproducao = new Reproducao
                {
                    UsuarioId = usuario.id,
                    MusicaId = musica.id,
                    Musica = musica
                };

                // música em pré-lançamento não pode ser reproduzida
                Assert.ThrowsExactly<ValidationException>(() =>
                    reproducaoService.Create<Reproducao, Reproducao, ReproducaoValidator>(reproducao));
            }
            finally
            {
                Apagar<Musica>(musicaId);
                Apagar<Album>(albumId);
                Apagar<Artista>(artistaId);
                Apagar<Usuario>(usuarioId);
            }
        }
    }
}
