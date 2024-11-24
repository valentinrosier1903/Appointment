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
        Task AddAsync(T customer);
        Task UpdateAsync(T customer);
        Task DeleteAsync(T customer);
    }
}
