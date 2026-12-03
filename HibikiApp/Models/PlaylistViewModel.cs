using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiApp.Models
{
    public class PlaylistViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string UsuarioNome { get; set; } = string.Empty;
    }
}
