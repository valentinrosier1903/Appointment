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
        Task<T> AddAsync(T employee);
        Task<T> UpdateAsync(T employee);
        Task DeleteAsync(T employee);
    }
}
