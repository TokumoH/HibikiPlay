using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class MusicaFeatured
    {
        public Musica Musica { get; set; }
        public int MusicaId { get; set; }

        public Artista Artista { get; set; }
        public int ArtistaId { get; set; }
    }
}