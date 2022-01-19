using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Servicenear.Data.Infrastructure
{
    public interface IRepository<T>
    {
        T Get(int Id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);  
    }
}
