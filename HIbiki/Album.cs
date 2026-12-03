using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Album : BaseEntity
    {
        public ICollection<Musica> Musicas { get; set; }

        public Artista Artista { get; set; }

        public string nome { get; set; }

        public Uri cover { get; set; }
        public ICollection<AlbumGenero> AlbumGeneros { get; set; }
    }
}