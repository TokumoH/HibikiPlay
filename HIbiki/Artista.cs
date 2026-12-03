using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Artista : BaseEntity
    {
        public string nome { get; set; }
        public ICollection<ArtistaGenero> ArtistaGeneros { get; set; }
        public ICollection<Album> Albuns { get; set; }
        public ICollection<MusicaFeatured> MusicaFeatureds { get; set; }
    }
}