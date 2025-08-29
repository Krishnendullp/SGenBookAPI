using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Interfaces;
using System;
using System.Linq.Expressions;


namespace SGen.DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ISgenDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ISgenDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null, 
                                                                    Func<IQueryable<T>, IQueryable<T>> include = null) 
        { 
            IQueryable<T> query = _dbSet; 

            if (predicate != null) query = query.Where(predicate); 

            if (include != null) query = include(query);
            
            return await query.ToListAsync(); 
        }
        public IQueryable<T> SearchAllAsync(Expression<Func<T, bool>> predicate = null,
                                                    Func<IQueryable<T>, IQueryable<T>> include = null)
        {
            IQueryable<T> query = _dbSet;

            if (predicate != null)
                query = query.Where(predicate);

            if (include != null)
                query = include(query);

            return query; // IQueryable হিসেবে ফেরত
        }
        public async Task<T?> GetByIdAsync(params object[] keyValues)
        {
            return await _dbSet.FindAsync(keyValues);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async void Update(T entity)
        {
            var existing = await _dbSet.FindAsync(entity);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(entity);
            }

            await _context.SaveChangesAsync();

        }

        public async void Remove(T entity)
        {
            // প্রথমে PK দিয়ে DB থেকে entity আনবো
            var existing = await _dbSet.FindAsync(entity);

            if (existing != null)
            {
                // IsActive column আছে কিনা dynamically check করবো
                var isActiveProp = existing.GetType().GetProperty("IsActive");

                if (isActiveProp != null)
                {
                    // Soft delete — IsActive = false করে দিচ্ছি
                    isActiveProp.SetValue(existing, false);

                    // Entity update mark করছি
                    _context.Entry(existing).State = EntityState.Modified;
                }
                else
                {
                    // যদি IsActive না থাকে, তাহলে Hard delete
                    _dbSet.Remove(existing);
                }

                await _context.SaveChangesAsync();
            }
        }

    }
}
