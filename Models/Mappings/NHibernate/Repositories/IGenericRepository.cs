using System;
using System.Collections.Generic;

namespace ProjetoOdonto.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        T GetById(Guid id);
        IEnumerable<T> GetAll();
        void Save(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
