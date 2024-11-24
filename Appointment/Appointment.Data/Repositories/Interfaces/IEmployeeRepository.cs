using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Repositories.Interfaces
{
    public interface IEmployeeRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T employee);
        Task UpdateAsync(T employee);
        Task DeleteAsync(T employee);
    }
}
