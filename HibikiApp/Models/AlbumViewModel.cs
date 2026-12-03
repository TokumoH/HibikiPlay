using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiApp.Models
{
    public class AlbumViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int ArtistaId { get; set; }
        public string ArtistaNome { get; set; } = string.Empty;
    }
}
