using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ADMIN,BUSINESS,CUSTOMER,EMPLOYEE")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet("GetAppointment")] 
        public async Task<IActionResult> GetAppointment(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            return Ok(appointment);
        }

        [HttpGet("GetAllAppointments")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _appointmentService.GetAllAppointmentAsync();
            return Ok(appointments);
        }

        [HttpPost("GetAllAppointments")]
        public async Task<IActionResult> GetAllAppointments([FromBody] AppointmentQueryRequest request)
        {
            var appointments = await _appointmentService.GetAllAppointmentAsync(request);
            return Ok(appointments);
        }

        [HttpPost("CreateAppointment")]
        public async Task<ServiceResponse<bool>> CreateAppointment(BusinessAppointmentDTO dto)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                await _appointmentService.CreateAppointmentAsync(dto);
                response.Success = true;
                response.Data = true;
                response.Message = "Appointment created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Data = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPut("UpdateAppointment")]
        public async Task<ServiceResponse<bool>> UpdateAppointment(int id, BusinessAppointmentDTO dto)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                await _appointmentService.UpdateAppointmentAsync(id, dto);
                response.Success = true;
                response.Data = true;
                response.Message = "Appointment updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Data = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpDelete("DeleteAppointment")]
        public async Task<ServiceResponse<bool>> DeleteAppointment(int id)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                await _appointmentService.DeleteAppointmentsync(id);
                response.Success = true;
                response.Data = true;
                response.Message = "Appointment deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Data = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
} 