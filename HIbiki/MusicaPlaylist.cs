using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class MusicaPlaylist
    {
        public Playlist Playlist { get; set; }
        public int PlaylistId { get; set; }

        public Musica Musica { get; set; }
        public int MusicaId { get; set; }
        public DateTime data_adicao { get; set; }

        public int Posicao { get; set; }
    }
}