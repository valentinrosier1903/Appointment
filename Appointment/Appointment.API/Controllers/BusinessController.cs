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

        public BusinessController(IBusinessServices businessService)
        {
            _businessService = businessService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBusiness(int id)
        {
            var business = await _businessService.GetBusinessByIdAsync(id);
            return Ok(business);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBusiness([FromBody] CreateBusinessDto dto)
        {
            await _businessService.CreateBusinessAsync(dto);
            return CreatedAtAction(nameof(GetBusiness), new { id = dto.Name }, null);
        }
    }

}
