using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _EmployeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _EmployeeService = employeeService;
        }
        #region Employee Controller

        [HttpGet("GetEmployee")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var Employee = await _EmployeeService.GetEmployeeByIdAsync(id);
            return Ok(Employee);
        }

        [HttpGet("GetEmployeeAll")]
        public async Task<IActionResult> GetEmployeeAll()
        {
            var Employee = await _EmployeeService.GetAllEmployeesAsync();
            return Ok(Employee);
        }
        [HttpPost("CreateEmployee")]
        public async Task<ServiceResponse<EmployeeDTO>> CreateEmployee(EmployeeDTO dto)
        {
            var servismodel = new ServiceResponse<EmployeeDTO>();
            try
            {
                var employee = await _EmployeeService.CreateEmployeeAsync(dto);
                servismodel.Success = true;
                servismodel.Data = employee;
            }
            catch (Exception)
            {

                throw;
            }
            return servismodel;
        }
        [HttpPut("UpdateEmployee")]
        public async Task<ServiceResponse<bool>> UpdateEmployee(int id, EmployeeDTO dto)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _EmployeeService.UpdateEmployeeAsync(id, dto);
                servismodel.Success = true;
                servismodel.Message = "Employee updated successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Employee updated error.";
                servismodel.Data = false;
            }
            return servismodel;
        }

        [HttpDelete("DeleteEmployee")]
        public async Task<ServiceResponse<bool>> DeleteEmployee(int id)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _EmployeeService.DeleteEmployeeAsync(id);
                servismodel.Success = true;
                servismodel.Message = "Employee deleted successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Employee deleted error.";
                servismodel.Data = false;
            }
            return servismodel;
        }
        #endregion
    }
}
