using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/locations")]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locations;

        public LocationsController(ILocationService locations)
        {
            _locations = locations;
        }

        /// <summary>Türkiye'nin 81 ili ve ilçeleri (alfabetik).</summary>
        [HttpGet("cities")]
        [ResponseCache(Duration = 86400)]
        public ServiceResponse<IReadOnlyList<CityDto>> GetCities() =>
            ServiceResponse<IReadOnlyList<CityDto>>.Ok(_locations.GetCities());
    }
}
