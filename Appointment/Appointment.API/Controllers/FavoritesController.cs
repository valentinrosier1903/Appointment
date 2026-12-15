using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Müşterinin favori işletmeleri.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Customer)]
    [Route("api/favorites")]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        /// <summary>Favori işletmeler. Konum verilirse mesafe de döner.</summary>
        [HttpGet]
        public async Task<ServiceResponse<List<BusinessSummaryDto>>> Get([FromQuery] double? latitude, [FromQuery] double? longitude) =>
            ServiceResponse<List<BusinessSummaryDto>>.Ok(await _favoriteService.GetFavoritesAsync(User.GetUserId(), latitude, longitude));

        [HttpPut("{businessId:int}")]
        public async Task<ServiceResponse<bool>> Add(int businessId)
        {
            await _favoriteService.AddAsync(User.GetUserId(), businessId);
            return ServiceResponse<bool>.Ok(true, "Favorilere eklendi.");
        }

        [HttpDelete("{businessId:int}")]
        public async Task<ServiceResponse<bool>> Remove(int businessId)
        {
            await _favoriteService.RemoveAsync(User.GetUserId(), businessId);
            return ServiceResponse<bool>.Ok(true, "Favorilerden çıkarıldı.");
        }
    }
}
