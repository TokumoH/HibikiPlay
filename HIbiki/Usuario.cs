using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Usuario : BaseEntity
    {
        public string nome { get; set; }

        public string email { get; set; }

        public string senha { get; set; }
        public ICollection<Reproducao> Reproducoes { get; set; }
        public ICollection<Playlist> Playlists { get; set; }
    }
}