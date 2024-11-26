using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Repositories.Interfaces
{
    public interface ICustomerRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> AddAsync(T customer);
        Task<T> UpdateAsync(T customer);
        Task DeleteAsync(T customer);
        Task<List<T>> GetByFilterAsync(Func<T, bool> filter);

    }
}
