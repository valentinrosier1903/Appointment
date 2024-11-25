using Appointment.Core.Aggregates.Appointment;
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
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository<BusinessAppointment> _businessAppointmentRepository;

        public AppointmentService(IAppointmentRepository<BusinessAppointment> businessappointmentRepository)
        {
            _businessAppointmentRepository = businessappointmentRepository;
        }

        public Task CreateAppointmentAsync(BusinessAppointmentDTO dto)
        {
            var model = BusinessAppointmentMapper.ToModel(dto);
            return _businessAppointmentRepository.AddAsync(model);
        }

        public async Task DeleteAppointmentsync(int id)
        {
            var businessapp = await _businessAppointmentRepository.GetByIdAsync(id);
            if (businessapp == null)
                throw new NotFoundException($"Business Appointment with ID {id} not found.");

            await _businessAppointmentRepository.DeleteAsync(businessapp);
        }

        public async Task<List<BusinessAppointmentDTO>> GetAllAppointmentAsync()
        {
            var businessappointments = await _businessAppointmentRepository.GetAllAsync();
            return BusinessAppointmentMapper.ToDtoList(businessappointments);
        }

        public async Task<BusinessAppointmentDTO> GetAppointmentByIdAsync(int id)
        {
            var businessAppointment = await _businessAppointmentRepository.GetByIdAsync(id);
            if (businessAppointment == null)
                throw new NotFoundException($"Business with ID {id} not found.");

            return BusinessAppointmentMapper.ToDto(businessAppointment);
        }

        public async Task UpdateAppointmentAsync(int id, BusinessAppointmentDTO dto)
        {
            var businessapp = await _businessAppointmentRepository.GetByIdAsync(id);
            if (businessapp == null)
                throw new NotFoundException($"Business Appointment with ID {id} not found.");
            businessapp = BusinessAppointmentMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            await _businessAppointmentRepository.UpdateAsync(businessapp);
        }
    }
}
