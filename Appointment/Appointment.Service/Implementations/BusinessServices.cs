using Appointment.Core.Aggregates.Business;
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
    public class BusinessServices : IBusinessServices
    {
        private readonly IBusinessRepository<Business> _businessRepository;

        public BusinessServices(IBusinessRepository<Business> businessRepository)
        {
            _businessRepository = businessRepository;
        }

        public async Task<BusinessDto> GetBusinessByIdAsync(int id)
        {
            var business = await _businessRepository.GetByIdAsync(id);
            if (business == null)
                throw new NotFoundException($"Business with ID {id} not found.");

            return BusinessMapper.ToDto(business);
        }

        public async Task<List<BusinessDto>> GetAllBusinessesAsync()
        {
            var businesses = await _businessRepository.GetAllAsync();
            return BusinessMapper.ToDtoList(businesses);
        }

        public async Task CreateBusinessAsync(BusinessDto dto)
        {
            var business = BusinessMapper.ToModel(dto);
            await _businessRepository.AddAsync(business);
        }

        public async Task UpdateBusinessAsync(int id, BusinessDto dto)
        {
            var business = await _businessRepository.GetByIdAsync(id);
            if (business == null)
                throw new NotFoundException($"Business with ID {id} not found.");
            business = BusinessMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            await _businessRepository.UpdateAsync(business);
        }

        public async Task DeleteBusinessAsync(int id)
        {
            var business = await _businessRepository.GetByIdAsync(id);
            if (business == null)
                throw new NotFoundException($"Business with ID {id} not found.");

            await _businessRepository.DeleteAsync(business);
        }
    }

}
