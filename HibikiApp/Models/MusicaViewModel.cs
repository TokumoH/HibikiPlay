using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiApp.Models
{
    public class MusicaViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string ArtistaNome { get; set; } = string.Empty;
        public string AlbumNome { get; set; } = string.Empty;
        public TimeSpan Duracao { get; set; }
        public DateTime DataLancamento { get; set; }
        public int ArtistaId { get; set; }
        public int AlbumId { get; set; }
    }
}
