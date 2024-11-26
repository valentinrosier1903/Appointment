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
    public class BusinessInfoService : IBusinessInfoService
    {
        private readonly IBusinessRepository<BusinessInfo> _businessInfoRepository;

        public BusinessInfoService(IBusinessRepository<BusinessInfo> businessInfoRepository)
        {
            _businessInfoRepository = businessInfoRepository;
        }

        public async Task<BusinessInfoDTO> CreateBusinessInfoAsync(BusinessInfoDTO dto)
        {
            var business = BusinessInfoMapper.ToModel(dto);
            business = await _businessInfoRepository.AddAsync(business);
            return BusinessInfoMapper.ToDto(business);
        }

        public async Task DeleteBusinessInfosync(int id)
        {
            var businessinfo = await _businessInfoRepository.GetByIdAsync(id);
            if (businessinfo == null)
                throw new NotFoundException($"Business Info with ID {id} not found.");

            await _businessInfoRepository.DeleteAsync(businessinfo);
        }

        public async Task<List<BusinessInfoDTO>> GetAllBusinessInfoAsync()
        {
            var businessinfos = await _businessInfoRepository.GetAllAsync();
            return BusinessInfoMapper.ToDtoList(businessinfos);
        }

        public async Task<BusinessInfoDTO> GetBusinessInfoByIdAsync(int id)
        {
            var businessinfo = await _businessInfoRepository.GetByFilterAsync(s=>s.BusinessId==id);
            if (businessinfo == null)
                throw new NotFoundException($"Business info with ID {id} not found.");

            return BusinessInfoMapper.ToDto(businessinfo.FirstOrDefault());
        }

        public async Task<BusinessInfoDTO> UpdateBusinessInfoAsync(int id, BusinessInfoDTO dto)
        {
            var businessinfo = await _businessInfoRepository.GetByIdAsync(id);
            if (businessinfo == null)
                throw new NotFoundException($"Business with ID {id} not found.");
            businessinfo = BusinessInfoMapper.ToModel(dto);

            //business.UpdateInfo(dto.Name, dto.Sector);
            var dtos = await _businessInfoRepository.UpdateAsync(businessinfo);
            return BusinessInfoMapper.ToDto(dtos);
        }

    }
}
