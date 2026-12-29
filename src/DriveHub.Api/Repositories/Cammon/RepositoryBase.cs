using DriveHub.Api.Common;
using DriveHub.Api.Data;

namespace DriveHub.Api.Repositories.Cammon
{
    public abstract class RepositoryBase<T> where T : EntityBase
    {
        protected readonly AppDbContext _context;

        protected RepositoryBase(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            // _context.Set<T>() pega o DbSet da entidade genérica T
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
    }
}
