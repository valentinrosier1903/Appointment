using Appointment.Core.Aggregates.Business;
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
    public class BusinessServicesService:IBusinessServicesService
    {
        private readonly IBusinessRepository<BusinessService> _businessServiceRepository;

        public BusinessServicesService(IBusinessRepository<BusinessService> businessServiceRepository)
        {
            _businessServiceRepository = businessServiceRepository;
        }

        public async Task CreateBusinessServiceAsync(BusinessServiceDTO dto)
        {
            var businessservice = BusinessServiceMapper.ToModel(dto);
            await _businessServiceRepository.AddAsync(businessservice);
        }

        public async Task DeleteBusinessServiceAsync(int id)
        {
            var businessservice = await _businessServiceRepository.GetByIdAsync(id);
            if (businessservice == null)
                throw new NotFoundException($"Business Service with ID {id} not found.");

            await _businessServiceRepository.DeleteAsync(businessservice);
        }

        public async Task<List<BusinessServiceDTO>> GetAllBusinessServicesAsync()
        {
            var businessServices = await _businessServiceRepository.GetAllAsync();
            return BusinessServiceMapper.ToDtoList(businessServices);
        }

        public async Task<BusinessServiceDTO> GetBusinessServiceByIdAsync(int id)
        {
            var businessservice = await _businessServiceRepository.GetByIdAsync(id);
            if (businessservice == null)
                throw new NotFoundException($"Business Service with ID {id} not found.");

            return BusinessServiceMapper.ToDto(businessservice);
        }

        public async Task UpdateBusinessServiceAsync(int id, BusinessServiceDTO dto)
        {
            var businessservice = await _businessServiceRepository.GetByIdAsync(id);
            if (businessservice == null)
                throw new NotFoundException($"Business Service with ID {id} not found.");
            businessservice = BusinessServiceMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            await _businessServiceRepository.UpdateAsync(businessservice);
        }
    }
}
