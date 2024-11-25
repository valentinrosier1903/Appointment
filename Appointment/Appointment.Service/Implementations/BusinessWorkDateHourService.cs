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
    public class BusinessWorkDateHourService: IBusinessWorkDateHourService
    {
        private readonly IBusinessRepository<BusinessWorkDateHour> _businessWorkDateHourRepository;

        public BusinessWorkDateHourService(IBusinessRepository<BusinessWorkDateHour> businessWorkDateHourRepository)
        {
            _businessWorkDateHourRepository = businessWorkDateHourRepository;
        }

        public async Task CreateBusinessWorkDateAsync(BusinessWorkDateHourDTO dto)
        {
            var business = BusinessWorkDateHourMapper.ToModel(dto);
            await _businessWorkDateHourRepository.AddAsync(business);
        }

        public async Task DeleteBusinessWorkDateAsync(int id)
        {
            var businessWork = await _businessWorkDateHourRepository.GetByIdAsync(id);
            if (businessWork == null)
                throw new NotFoundException($"Business Work with ID {id} not found.");

            await _businessWorkDateHourRepository.DeleteAsync(businessWork);
        }

        public async Task<List<BusinessWorkDateHourDTO>> GetAllBusinessWorkDateAsync()
        {
            var businessWork = await _businessWorkDateHourRepository.GetAllAsync();
            return BusinessWorkDateHourMapper.ToDtoList(businessWork);
        }

        public async Task<BusinessWorkDateHourDTO> GetBusinessWorkDateByIdAsync(int id)
        {
            var businesswork = await _businessWorkDateHourRepository.GetByIdAsync(id);
            if (businesswork == null)
                throw new NotFoundException($"Business Work Hours with ID {id} not found.");

            return BusinessWorkDateHourMapper.ToDto(businesswork);
        }

        public async Task UpdateBusinessWorkDateAsync(int id, BusinessWorkDateHourDTO dto)
        {
            var businesswork = await _businessWorkDateHourRepository.GetByIdAsync(id);
            if (businesswork == null)
                throw new NotFoundException($"Business Work Hours with ID {id} not found.");
            businesswork = BusinessWorkDateHourMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            await _businessWorkDateHourRepository.UpdateAsync(businesswork);
        }
    }
}
