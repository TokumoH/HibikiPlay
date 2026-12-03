using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Reproducao : BaseEntity
    {
        public Usuario Usuario { get; set; }
        public int UsuarioId { get; set; }

        public Musica Musica { get; set; }
        public int MusicaId { get; set; }
        

        public DateTime data_hora { get; set; } = DateTime.UtcNow;
    }
}