using Appointment.Core.Aggregates.Customer;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Implementations
{
    public class CustomerService:ICustomerService
    {
        private readonly ICustomerRepository<Customer> _customerRepository;
        public CustomerService(ICustomerRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }
    }
}
