using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Genero : BaseEntity
    {
        public string nome { get; set; }
        public ICollection<AlbumGenero> AlbumGeneros { get; set; }
        public ICollection<ArtistaGenero> ArtistaGeneros { get; set; }
        public ICollection<MusicaGenero> MusicaGeneros { get; set; }
    }
}