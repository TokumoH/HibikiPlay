using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HibikiDomain.Base
{
    public abstract class BaseEntity : IBaseEntity
    {
        public int id { get; set; }
    }
}