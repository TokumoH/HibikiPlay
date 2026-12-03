using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class ArtistaGenero
    {
        public Artista Artista { get; set; }
        public int ArtistaId { get; set; }

        public Genero Genero { get; set; }
        public int GeneroId { get; set; }
    }
}