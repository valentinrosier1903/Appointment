using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessInfoController : ControllerBase
    {
        private readonly IBusinessServices _businessService;
        private readonly IBusinessInfoService _businessInfoService;
        private readonly IBusinessSectorService _businessSectorService;
        private readonly IBusinessServicesService _businessServicesService;
        private readonly IBusinessWorkDateHourService _businessWorkDateHourService;

        public BusinessInfoController(IBusinessServices businessService, IBusinessInfoService businessInfoService, IBusinessSectorService businessSectorService, IBusinessServicesService businessServicesService, IBusinessWorkDateHourService businessWorkDateHourService)
        {
            _businessService = businessService;
            _businessInfoService = businessInfoService;
            _businessSectorService = businessSectorService;
            _businessServicesService = businessServicesService;
            _businessWorkDateHourService = businessWorkDateHourService;
        }
        #region Business Controller

        [HttpGet("GetBusinessInfo")]
        public async Task<IActionResult> GetBusinessInfo(int BusinessId)
        {
            var business = await _businessInfoService.GetBusinessInfoByIdAsync(BusinessId);
            return Ok(business);
        }
        [HttpPost("CreateBusinessInfo")]
        public async Task<ServiceResponse<BusinessInfoDTO>> CreateBusinessInfo(BusinessInfoDTO dto)
        {
            var servismodel = new ServiceResponse<BusinessInfoDTO>();
            try
            {
                var dtos = await _businessInfoService.CreateBusinessInfoAsync(dto);
                servismodel.Success = true;
                servismodel.Data = dtos;
            }
            catch (Exception)
            {

                throw;
            }

            return servismodel;
        }
        [HttpPut("UpdateBusinessInfo")]
        public async Task<ServiceResponse<BusinessInfoDTO>> UpdateBusinessInfo(int id, BusinessInfoDTO dto)
        {
            var servismodel = new ServiceResponse<BusinessInfoDTO>();
            try
            {
                var dtos = await _businessInfoService.UpdateBusinessInfoAsync(id, dto);
                servismodel.Success = true;
                servismodel.Message = "Business Info updated successfully.";
                servismodel.Data = dtos;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Business Info updated error.";
                servismodel.Data = null;
            }
            return servismodel;
        }

        [HttpDelete("DeleteBusinessInfo")]
        public async Task<ServiceResponse<bool>> DeleteBusinessInfo(int id)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _businessInfoService.DeleteBusinessInfosync(id);
                servismodel.Success = true;
                servismodel.Message = "Business Info deleted successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Business Info deleted error.";
                servismodel.Data = false;
            }
            return servismodel;
        }
        #endregion
    }
}
