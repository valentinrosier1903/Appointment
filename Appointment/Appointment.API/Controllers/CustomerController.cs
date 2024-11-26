using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _CustomerService;

        public CustomerController(ICustomerService customerService)
        {
            _CustomerService = customerService;
        }
        #region Customer Controller

        [HttpGet("GetCustomer")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var Customer = await _CustomerService.GetCustomerByIdAsync(id);
            return Ok(Customer);
        }

        [HttpGet("GetCustomerAll")]
        public async Task<IActionResult> GetCustomerAll()
        {
            var Customer = await _CustomerService.GetAllCustomersAsync();
            return Ok(Customer);
        }
        [HttpPost("CreateCustomer")]
        public async Task<ServiceResponse<CustomerDTO>> CreateCustomer(CustomerDTO dto)
        {
            var servismodel = new ServiceResponse<CustomerDTO>();
            try
            {
                var customer = await _CustomerService.CreateCustomerAsync(dto);
                servismodel.Success = true;
                servismodel.Data = customer;
            }
            catch (Exception)
            {

                throw;
            }

            return servismodel;
        }
        [HttpPut("UpdateCustomer")]
        public async Task<ServiceResponse<bool>> UpdateCustomer(int id, CustomerDTO dto)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _CustomerService.UpdateCustomerAsync(id, dto);
                servismodel.Success = true;
                servismodel.Message = "Customer updated successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Customer updated error.";
                servismodel.Data = false;
            }
            return servismodel;
        }

        [HttpDelete("DeleteCustomer")]
        public async Task<ServiceResponse<bool>> DeleteCustomer(int id)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _CustomerService.DeleteCustomerAsync(id);
                servismodel.Success = true;
                servismodel.Message = "Customer deleted successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Customer deleted error.";
                servismodel.Data = false;
            }
            return servismodel;
        }
        #endregion
    }
}
