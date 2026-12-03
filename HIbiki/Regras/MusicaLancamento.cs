using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiDomain.Regras
{
    public static class MusicaLancamento
    {
        public static bool EstaLancada(Musica musica) =>
           musica.data_lancamento <= DateTime.UtcNow && musica.arquivo is not null;

        public static void AdicionarArquivo(Musica musica, Uri arquivo)
        {
            musica.arquivo = arquivo;

            if (musica.data_lancamento < DateTime.UtcNow)
                musica.data_lancamento = DateTime.UtcNow;
        }
    }
}
