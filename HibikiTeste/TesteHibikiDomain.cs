using HibikiDomain;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace HibikiTeste
{
    [TestClass]
    public sealed class TesteHibikiDomain
    {
        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        [TestMethod]
        public void TesteGenero()
        {
            var genero = new Genero
            {
                id = 1,
                nome = "Indie Rock"
            };
            var json = JsonSerializer.Serialize(genero, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }
        [TestMethod]
        public void TesteMusica()
        {
            var genero = new Genero
            {
                id = 1,
                nome = "Indie Rock"
            };
            var musica = new Musica
            {
                id = 1,
                nome = "Bad Decisions",
                MusicaGeneros = new List<MusicaGenero>
                {
                    new MusicaGenero
                    {
                        Genero = genero,
                        GeneroId = genero.id,
                        MusicaId = 1
                    }
                },
                cover = new Uri("https://example.com/capas/bad_decisions.png")
            };
            var json = JsonSerializer.Serialize(musica, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

        [TestMethod]
        public void TesteAlbum()
        {
            var genero = new Genero
            {
                id = 1,
                nome = "Indie Rock"
            };
            var album = new Album
            {
                id = 1,
                nome = "The New Abnormal",
                AlbumGeneros = new List<AlbumGenero>
                {
                    new AlbumGenero
                    {
                        Genero = genero,
                        GeneroId = genero.id,
                        AlbumId = 1
                    }
                },
                cover = new Uri("https://upload.wikimedia.org/wikipedia/en/0/0c/The_Strokes_-_The_New_Abnormal.png")

            };
            var json = JsonSerializer.Serialize(album, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

        [TestMethod]
        public void TesteArtista()
        {
            var genero = new Genero
            {
                id = 1,
                nome = "Indie Rock"
            };
            var artista = new Artista
            {
                id = 1,
                nome = "The Strokes",
                ArtistaGeneros = new List<ArtistaGenero>
                {
                    new ArtistaGenero
                    {
                        Genero = genero,
                        GeneroId = genero.id,
                        ArtistaId = 1
                    }
                }
            };
            var json = JsonSerializer.Serialize(artista, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

        [TestMethod]
        public void TesteUsuario()
        {
            var usuario = new Usuario
            {
                id = 1,
                nome = "Ana Souza",
                email = "ana@email.com",
                senha = "senha1234"
            };
            var json = JsonSerializer.Serialize(usuario, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

        [TestMethod]
        public void TestePlaylist()
        {
            var usuario = new Usuario
            {
                id = 1,
                nome = "Ana Souza",
                email = "ana@email.com",
                senha = "senha1234"
            };
            var musica = new Musica
            {
                id = 1,
                nome = "Bad Decisions",
                duracao = new TimeSpan(0, 4, 53),
                arquivo = new Uri("file:///C:/Musicas/bad_decisions.mp3"),
                data_lancamento = DateTime.UtcNow
            };
            var playlist = new Playlist
            {
                id = 1,
                nome = "Favoritas",
                Users = usuario,
                cover = new Uri("https://example.com/capas/favoritas.png"),
                MusicaPlaylists = new List<MusicaPlaylist>
                {
                    new MusicaPlaylist
                    {
                        Musica = musica,
                        MusicaId = musica.id,
                        PlaylistId = 1,
                        Posicao = 1,
                        data_adicao = DateTime.UtcNow
                    }
                }
            };
            var json = JsonSerializer.Serialize(playlist, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

        [TestMethod]
        public void TesteReproducao()
        {
            var usuario = new Usuario
            {
                id = 1,
                nome = "Ana Souza",
                email = "ana@email.com",
                senha = "senha1234"
            };
            var musica = new Musica
            {
                id = 1,
                nome = "Bad Decisions",
                duracao = new TimeSpan(0, 4, 53),
                arquivo = new Uri("file:///C:/Musicas/bad_decisions.mp3"),
                data_lancamento = DateTime.UtcNow
            };
            var reproducao = new Reproducao
            {
                id = 1,
                Usuario = usuario,
                UsuarioId = usuario.id,
                Musica = musica,
                MusicaId = musica.id,
                data_hora = DateTime.UtcNow
            };
            var json = JsonSerializer.Serialize(reproducao, OptionsJson());
            Debug.WriteLine(json);
            Assert.IsNotNull(json);
        }

    }
}
