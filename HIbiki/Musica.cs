using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Musica : BaseEntity
    {
        public ICollection<MusicaGenero> MusicaGeneros { get; set; }
        public ICollection<MusicaPlaylist> MusicaPlaylists { get; set; }

        public Album Album { get; set; }

        public ICollection<Reproducao> Reproducoes { get; set; }

        public Artista Artista { get; set; }
        public ICollection<MusicaFeatured> MusicaFeatureds { get; set; }

        public string nome { get; set; }

        public System.Uri? cover { get; set; }

        public TimeSpan duracao { get; set; }

        public Uri arquivo { get; set; }

        public DateTime data_lancamento { get; set; }
        
    }
}
