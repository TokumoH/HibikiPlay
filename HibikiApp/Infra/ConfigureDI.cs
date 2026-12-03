using HibikiApp.Cadastros;
using HibikiApp.Models;
using HibikiDomain;
using HibikiRepository.Base;
using HibikiServices.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HibikiApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services;
        public static IServiceProvider ServiceProvider;

        public static void Configure()
        {
            Services = new ServiceCollection();
            #region Banco de dados Injecao de Dependencias
            var strCon = File.ReadAllText("Config/ConfigDB.txt");
            Services.AddDbContext<HibikiRepository.Context.MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositorios Injecao de Dependencias
            Services.AddScoped<IBaseRepository<Genero>, BaseRepository<Genero>>();
            Services.AddScoped<IBaseRepository<Artista>, BaseRepository<Artista>>();
            Services.AddScoped<IBaseRepository<Album>, BaseRepository<Album>>();
            Services.AddScoped<IBaseRepository<Musica>, BaseRepository<Musica>>();
            Services.AddScoped<IBaseRepository<Usuario>, BaseRepository<Usuario>>();
            Services.AddScoped<IBaseRepository<Playlist>, BaseRepository<Playlist>>();
            Services.AddScoped<IBaseRepository<Reproducao>, BaseRepository<Reproducao>>();
            #endregion

            #region Servicos Injecao de Dependencia
            Services.AddScoped<IBaseService<Genero>, BaseService<Genero>>();
            Services.AddScoped<IBaseService<Artista>, BaseService<Artista>>();
            Services.AddScoped<IBaseService<Album>, BaseService<Album>>();
            Services.AddScoped<IBaseService<Musica>, BaseService<Musica>>();
            Services.AddScoped<IBaseService<Usuario>, BaseService<Usuario>>();
            Services.AddScoped<IBaseService<Playlist>, BaseService<Playlist>>();
            Services.AddScoped<IBaseService<Reproducao>, BaseService<Reproducao>>();
            #endregion

            #region AutoMapper Injecao de Dependencia
            Services.AddSingleton(new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Genero, GeneroViewModel>().ReverseMap();
                cfg.CreateMap<Artista, ArtistaViewModel>().ReverseMap();
                cfg.CreateMap<Usuario, UsuarioViewModel>().ReverseMap();
                cfg.CreateMap<Album, AlbumViewModel>()
                    .ForMember(dest => dest.ArtistaId, opt => opt.MapFrom(src => src.Artista.id))
                    .ForMember(dest => dest.ArtistaNome, opt => opt.MapFrom(src => src.Artista.nome))
                    .ReverseMap();
                cfg.CreateMap<Musica, MusicaViewModel>()
                    .ForMember(dest => dest.AlbumId, opt => opt.MapFrom(src => src.Album.id))
                    .ForMember(dest => dest.AlbumNome, opt => opt.MapFrom(src => src.Album.nome))
                    .ForMember(dest => dest.ArtistaId, opt => opt.MapFrom(src => src.Artista.id))
                    .ForMember(dest => dest.ArtistaNome, opt => opt.MapFrom(src => src.Artista.nome))
                    .ForMember(dest => dest.DataLancamento, opt => opt.MapFrom(src => src.data_lancamento.ToLocalTime()))
                    .ReverseMap()
                    .ForMember(dest => dest.data_lancamento, opt => opt.MapFrom(src => src.DataLancamento.ToUniversalTime()));
                cfg.CreateMap<Playlist, PlaylistViewModel>()
                    .ForMember(dest => dest.UsuarioId, opt => opt.MapFrom(src => src.Users.id))
                    .ForMember(dest => dest.UsuarioNome, opt => opt.MapFrom(src => src.Users.nome))
                    .ReverseMap();
                cfg.CreateMap<Reproducao, ReproducaoViewModel>()
                    .ForMember(dest => dest.UsuarioNome, opt => opt.MapFrom(src => src.Usuario.nome))
                    .ForMember(dest => dest.MusicaNome, opt => opt.MapFrom(src => src.Musica.nome))
                    .ForMember(dest => dest.DataHora, opt => opt.MapFrom(src => src.data_hora.ToLocalTime()))
                    .ReverseMap()
                    .ForMember(dest => dest.data_hora, opt => opt.MapFrom(src => src.DataHora.ToUniversalTime()));

            }, NullLoggerFactory.Instance).CreateMapper());
            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<CadastroGenero, CadastroGenero>();
            Services.AddTransient<CadastroArtista, CadastroArtista>();
            Services.AddTransient<CadastroAlbum, CadastroAlbum>();
            Services.AddTransient<CadastroMusica, CadastroMusica>();
            Services.AddTransient<CadastroUsuario, CadastroUsuario>();
            Services.AddTransient<CadastroPlaylist, CadastroPlaylist>();
            Services.AddTransient<FormPlayer, FormPlayer>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
