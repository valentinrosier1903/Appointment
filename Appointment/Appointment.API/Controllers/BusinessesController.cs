using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Herkese açık işletme bilgileri (müşteri uygulaması).</summary>
    [ApiController]
    [Route("api/businesses")]
    public class BusinessesController : ControllerBase
    {
        private readonly IBusinessServices _businessService;
        private readonly IBusinessServicesService _servicesService;
        private readonly IAvailabilityService _availabilityService;

        public BusinessesController(IBusinessServices businessService, IBusinessServicesService servicesService, IAvailabilityService availabilityService)
        {
            _businessService = businessService;
            _servicesService = servicesService;
            _availabilityService = availabilityService;
        }

        /// <summary>Token bir müşteriye aitse No'su; favori bilgisini doldurmak için.</summary>
        private int? CustomerId => User.IsInRole(UserRoles.Customer) ? User.GetUserId() : null;

        /// <summary>
        /// İşletme arama. search: işletme veya hizmet adı. latitude/longitude verilirse mesafeye göre sıralanır,
        /// radiusKm ile birlikte "yakınımdakiler" olarak çalışır (harita ekranı).
        /// </summary>
        [HttpGet]
        public async Task<ServiceResponse<List<BusinessSummaryDto>>> Search([FromQuery] BusinessSearchQuery query) =>
            ServiceResponse<List<BusinessSummaryDto>>.Ok(await _businessService.SearchAsync(query, CustomerId));

        /// <summary>İşletme detayı: bilgiler, hizmetler, çalışma saatleri ve çalışanlar.</summary>
        [HttpGet("{id:int}")]
        public async Task<ServiceResponse<BusinessDetailDto>> Get(int id) =>
            ServiceResponse<BusinessDetailDto>.Ok(await _businessService.GetBusinessByIdAsync(id, CustomerId));

        [HttpGet("{id:int}/services")]
        public async Task<ServiceResponse<List<BusinessServiceDto>>> GetServices(int id) =>
            ServiceResponse<List<BusinessServiceDto>>.Ok(await _servicesService.GetByBusinessAsync(id));

        /// <summary>Seçilen hizmet ve gün için müsait başlangıç saatleri.</summary>
        /// <param name="id">İşletme No</param>
        /// <param name="serviceId">Hizmet No</param>
        /// <param name="date">yyyy-MM-dd</param>
        /// <param name="employeeId">Opsiyonel çalışan No</param>
        [HttpGet("{id:int}/available-slots")]
        public async Task<ServiceResponse<List<AvailableSlotDto>>> GetAvailableSlots(int id, [FromQuery] int serviceId, [FromQuery] DateOnly date, [FromQuery] int? employeeId) =>
            ServiceResponse<List<AvailableSlotDto>>.Ok(await _availabilityService.GetAvailableSlotsAsync(id, serviceId, date, employeeId));
    }
}
