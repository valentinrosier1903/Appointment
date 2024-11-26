using Appointment.Core.Aggregates.Customer;
using Appointment.Data.Repositories;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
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

        public async Task<CustomerDTO> CreateCustomerAsync(CustomerDTO dto)
        {
            var customer = CustomerMapper.ToModel(dto);
            customer= await _customerRepository.AddAsync(customer);
            return CustomerMapper.ToDto(customer);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new NotFoundException($"Customer with ID {id} not found.");

            await _customerRepository.DeleteAsync(customer);
        }

        public async Task<List<CustomerDTO>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return CustomerMapper.ToDtoList(customers);
        }

        public async Task<CustomerDTO> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new NotFoundException($"Customer with ID {id} not found.");

            return CustomerMapper.ToDto(customer);
        }

        public async Task<CustomerDTO> UpdateCustomerAsync(int id, CustomerDTO dto)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new NotFoundException($"Customer with ID {id} not found.");
            customer = CustomerMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
          return CustomerMapper.ToDto(await _customerRepository.UpdateAsync(customer));
        }

        Task<CustomerDTO> ICustomerService.UpdateCustomerAsync(int id, CustomerDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
