using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class AlbumGenero
    {
        public Genero Genero { get; set; }
        public int GeneroId { get; set; }

        public Album Album { get; set; }
        public int AlbumId { get; set; }
    }
}