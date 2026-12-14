using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/sectors")]
    public class SectorsController : ControllerBase
    {
        private readonly IBusinessSectorService _sectorService;

        public SectorsController(IBusinessSectorService sectorService)
        {
            _sectorService = sectorService;
        }

        [HttpGet]
        public async Task<ServiceResponse<List<BusinessSectorDto>>> GetAll() =>
            ServiceResponse<List<BusinessSectorDto>>.Ok(await _sectorService.GetAllBusinessSectorAsync());
    }
}
