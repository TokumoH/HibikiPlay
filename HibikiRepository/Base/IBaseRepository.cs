using HibikiDomain.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Base
{
    public interface IBaseRepository<TypeEntity> where TypeEntity : IBaseEntity
    {
        void Create(TypeEntity entity);
        TypeEntity ReadById(int id);
        IList<TypeEntity> ReadAll();
        void Update(TypeEntity entity);
        void Delete(int id);
    }
}
