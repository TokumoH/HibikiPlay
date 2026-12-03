using HibikiDomain.Base;
using HibikiRepository.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiRepository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        protected readonly MyDBContext _myDBContext;
        public BaseRepository(MyDBContext myDBContext)
        {
            _myDBContext = myDBContext;
            //_myDBContext.Set<TypeEntity>();
        }
        public void Create(TypeEntity entity)
        {
            _myDBContext.Set<TypeEntity>().Add(entity);
            try
            {
                _myDBContext.SaveChanges();
            }
            catch
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }
        public void Update(TypeEntity entity)
        {
            if (_myDBContext.Entry(entity).State == EntityState.Detached)
            {
                _myDBContext.Set<TypeEntity>().Update(entity);
            }
            try
            {
                _myDBContext.SaveChanges();
            }
            catch
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }

        public void Delete(int id)
        {
            _myDBContext.Set<TypeEntity>().Remove(ReadById(id));
            _myDBContext.SaveChanges();
        }

        public IList<TypeEntity> ReadAll()
        {
            var dbContext = _myDBContext.Set<TypeEntity>().AsQueryable();
            return dbContext.ToList();
        }

        public TypeEntity ReadById(int id)
        {
            var dbContext = _myDBContext.Set<TypeEntity>().AsQueryable();
            return dbContext.FirstOrDefault(x => x.id == id);
        }
     
    }
}
