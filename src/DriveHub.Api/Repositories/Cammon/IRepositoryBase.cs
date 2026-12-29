using DriveHub.Api.Common;

namespace DriveHub.Api.Repositories.Cammon
{
    public interface IRepositoryBase<T> where T : EntityBase
    {
        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        Task<bool> SaveChangesAsync();
        void Remove(T entity);
    }
}
