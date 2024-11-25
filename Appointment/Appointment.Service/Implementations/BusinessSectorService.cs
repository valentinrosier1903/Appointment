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
    public class BusinessSectorService: IBusinessSectorService
    {
        private readonly IBusinessRepository<BusinessSector> _businessSectorRepository;

        public BusinessSectorService(IBusinessRepository<BusinessSector> businessSectorRepository)
        {
            _businessSectorRepository = businessSectorRepository;
        }

        public async Task CreateBusinessSectorAsync(BusinessSectorDTO dto)
        {
            var business = BusinessSectorMapper.ToModel(dto);
            await _businessSectorRepository.AddAsync(business);
        }

        public async Task DeleteBusinessSectorsync(int id)
        {
            var businesssector = await _businessSectorRepository.GetByIdAsync(id);
            if (businesssector == null)
                throw new NotFoundException($"Business Sector with ID {id} not found.");

            await _businessSectorRepository.DeleteAsync(businesssector);
        }

        public async Task<List<BusinessSectorDTO>> GetAllBusinessSectorAsync()
        {
            var businesssector = await _businessSectorRepository.GetAllAsync();
            return BusinessSectorMapper.ToDtoList(businesssector);
        }

        public async Task<BusinessSectorDTO> GetBusinessSectorByIdAsync(int id)
        {
            var businesssector = await _businessSectorRepository.GetByIdAsync(id);
            if (businesssector == null)
                throw new NotFoundException($"Business Sector with ID {id} not found.");

            return BusinessSectorMapper.ToDto(businesssector);
        }

        public async Task UpdateBusinessSectorAsync(int id, BusinessSectorDTO dto)
        {
            var businesssector = await _businessSectorRepository.GetByIdAsync(id);
            if (businesssector == null)
                throw new NotFoundException($"Business Sector with ID {id} not found.");
            businesssector = BusinessSectorMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            await _businessSectorRepository.UpdateAsync(businesssector);
        }
    }
}
