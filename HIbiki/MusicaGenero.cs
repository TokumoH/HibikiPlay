using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class MusicaGenero
    {
        public Musica Musica { get; set; }
        public int MusicaId { get; set; }
        public Genero Genero { get; set; }
        public int GeneroId { get; set; }
    }
}