using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain
{
    public class Album : BaseEntity
    {
        public Musica Musica
        {
            get => default;
            set
            {
            }
        }

        public Artista Artista
        {
            get => default;
            set
            {
            }
        }

        public string nome
        {
            get => default;
            set
            {
            }
        }

        public string cover
        {
            get => default;
            set
            {
            }
        }
    }
}