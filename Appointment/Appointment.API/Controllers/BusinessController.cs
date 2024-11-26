using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessServices _businessService;
        private readonly IBusinessInfoService _businessInfoService;
        private readonly IBusinessSectorService _businessSectorService;
        private readonly IBusinessServicesService _businessServicesService;
        private readonly IBusinessWorkDateHourService _businessWorkDateHourService;

        public BusinessController(IBusinessServices businessService, IBusinessInfoService businessInfoService, IBusinessSectorService businessSectorService, IBusinessServicesService businessServicesService, IBusinessWorkDateHourService businessWorkDateHourService)
        {
            _businessService = businessService;
            _businessInfoService = businessInfoService;
            _businessSectorService = businessSectorService;
            _businessServicesService = businessServicesService;
            _businessWorkDateHourService = businessWorkDateHourService;
        }
        #region Business Controller

        [HttpGet("GetBusiness")]
        public async Task<IActionResult> GetBusiness(int id)
        {
            var business = await _businessService.GetBusinessByIdAsync(id);
            return Ok(business);
        }

        [HttpGet("GetBusinessAll")]
        public async Task<IActionResult> GetBusinessAll()
        {
            var business = await _businessService.GetAllBusinessesAsync();
            return Ok(business);
        }
        [HttpPost("CreateBusiness")]
        public async Task<IActionResult> CreateBusiness(BusinessDto dto)
        {
            await _businessService.CreateBusinessAsync(dto);
            return CreatedAtAction(nameof(GetBusiness), new { id = dto.Name }, null);
        }
        [HttpPut("UpdateBusiness")]
        public async Task<ServiceResponse<bool>> UpdateBusiness(int id,BusinessDto dto)
        {
                var servismodel=new ServiceResponse<bool>();
            try
            {
                await _businessService.UpdateBusinessAsync(id, dto);
                servismodel.Success = true;
                servismodel.Message = "Business updated successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Business updated error.";
                servismodel.Data = false;
            }
            return servismodel;
        }

        [HttpDelete("DeleteBusiness")]
        public async Task<ServiceResponse<bool>> DeleteBusiness(int id)
        {
            var servismodel = new ServiceResponse<bool>();
            try
            {
                await _businessService.DeleteBusinessAsync(id);
                servismodel.Success = true;
                servismodel.Message = "Business deleted successfully.";
                servismodel.Data = true;
                return servismodel;
            }
            catch (Exception ex)
            {
                servismodel.Success = false;
                servismodel.Message = "Business deleted error.";
                servismodel.Data = false;
            }
            return servismodel;
        }
        #endregion
        #region Business Controller

        [HttpGet("GetBusinessInfo")]
        public async Task<IActionResult> GetBusinessInfo(int id)
        {
            var business = await _businessInfoService.GetBusinessInfoByIdAsync(id);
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
                servismodel.Data=dtos;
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
               var dtos= await _businessInfoService.UpdateBusinessInfoAsync(id, dto);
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
