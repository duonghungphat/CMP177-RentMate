using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Project.Core.Interfaces.Persistence;  
using Project.Core.Models;
using Project.Data.Context;

namespace Project.Data.Repository
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IQueryable<T> BuildQuery(Expression<Func<T, bool>> predicate)
            => _dbSet.AsNoTracking().Where(predicate);

        public async Task<T?> GetByIdAsync(int id)
            => await _dbSet.FindAsync(id);

        public async Task<List<T>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            if (idList.Count == 0) return new List<T>();
            return await _dbSet.Where(x => idList.Contains(x.Id)).ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _dbSet.AnyAsync(x => x.Id == id);

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public void Update(T entity) => _dbSet.Update(entity);
        public void Delete(T entity) => _dbSet.Remove(entity);
    }
}