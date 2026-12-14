using System.Linq.Expressions;
using Appointment.Core.Common;
using Appointment.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : Entity
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> Set;

        public Repository(AppDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public IQueryable<T> Query() => Set;

        public async Task<T?> GetByIdAsync(int id) => await Set.FirstOrDefaultAsync(e => e.No == id);

        public Task<List<T>> GetAllAsync() => Set.ToListAsync();

        public Task<List<T>> GetByFilterAsync(Expression<Func<T, bool>> filter) => Set.Where(filter).ToListAsync();

        public Task<bool> AnyAsync(Expression<Func<T, bool>> filter) => Set.AnyAsync(filter);

        public async Task<T> AddAsync(T entity)
        {
            await Set.AddAsync(entity);
            await Context.SaveChangesAsync();
            return entity;
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await Set.AddRangeAsync(entities);
            await Context.SaveChangesAsync();
        }

        public async Task<T> UpdateAsync(T entity)
        {
            if (Context.Entry(entity).State == EntityState.Detached)
                Set.Update(entity);
            await Context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            if (entity is ISoftDeletable softDeletable)
                softDeletable.IsDeleted = true;
            else
                Set.Remove(entity);
            await Context.SaveChangesAsync();
        }

        public void RemoveRange(IEnumerable<T> entities) => Set.RemoveRange(entities);

        public Task SaveChangesAsync() => Context.SaveChangesAsync();
    }
}
