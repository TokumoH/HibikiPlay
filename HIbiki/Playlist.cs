using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Playlist : BaseEntity
    {
        public Usuario Users { get; set; }
        public ICollection<MusicaPlaylist> MusicaPlaylists { get; set; }

        public string nome { get; set; }

        public Uri cover { get; set; }
        
    }
}