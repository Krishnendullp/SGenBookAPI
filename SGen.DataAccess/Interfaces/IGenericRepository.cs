using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
       public IQueryable<T> SearchAllAsync(Expression<Func<T, bool>> predicate = null,
                                                      Func<IQueryable<T>, IQueryable<T>> include = null);
       public  Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null,
                                                                     Func<IQueryable<T>, IQueryable<T>> include = null);
       public Task<T?> GetByIdAsync(params object[] keyValues);
       public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
       public Task AddAsync(T entity);
       public void Update(T entity);
       public void Remove(T entity);
    }
}
