using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiApp.Models
{
    public class ReproducaoViewModel
    {
        public int Id { get; set; }
        public string UsuarioNome { get; set; } = string.Empty;
        public string MusicaNome { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
    }
}
