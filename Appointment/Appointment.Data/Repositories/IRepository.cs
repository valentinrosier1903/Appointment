using System.Linq.Expressions;
using Appointment.Core.Common;

namespace Appointment.Data.Repositories
{
    public interface IRepository<T> where T : Entity
    {
        /// <summary>Include / filtre gibi özel sorgular için.</summary>
        IQueryable<T> Query();
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<List<T>> GetByFilterAsync(Expression<Func<T, bool>> filter);
        Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task<T> UpdateAsync(T entity);
        /// <summary>ISoftDeletable varlıklar işaretlenir, diğerleri silinir.</summary>
        Task DeleteAsync(T entity);
        void RemoveRange(IEnumerable<T> entities);
        Task SaveChangesAsync();
    }
}
