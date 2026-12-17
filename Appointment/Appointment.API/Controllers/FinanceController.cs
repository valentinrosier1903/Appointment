using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>İşletmenin gelir, gider ve çalışan komisyonu özeti.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Business)]
    [Route("api/my-business/finance")]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        private int BusinessId => User.GetUserId();

        /// <summary>Dönem özeti. from/to: yyyy-MM-dd; verilmezse içinde bulunulan ay.</summary>
        [HttpGet("summary")]
        public async Task<ServiceResponse<FinanceSummaryDto>> Summary([FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null) =>
            ServiceResponse<FinanceSummaryDto>.Ok(await _financeService.GetSummaryAsync(BusinessId, from, to));

        [HttpGet("expenses")]
        public async Task<ServiceResponse<List<ExpenseDto>>> Expenses([FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null) =>
            ServiceResponse<List<ExpenseDto>>.Ok(await _financeService.GetExpensesAsync(BusinessId, from, to));

        [HttpPost("expenses")]
        public async Task<ServiceResponse<ExpenseDto>> AddExpense(SaveExpenseRequest request) =>
            ServiceResponse<ExpenseDto>.Ok(await _financeService.AddExpenseAsync(BusinessId, request), "Gider eklendi.");

        [HttpDelete("expenses/{expenseId:int}")]
        public async Task<ServiceResponse<bool>> DeleteExpense(int expenseId)
        {
            await _financeService.DeleteExpenseAsync(BusinessId, expenseId);
            return ServiceResponse<bool>.Ok(true, "Gider silindi.");
        }
    }

    /// <summary>Giriş yapmış kullanıcının (işletme ya da müşteri) uygulama içi bildirimleri.</summary>
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>Son 50 bildirim, yeniden eskiye.</summary>
        [HttpGet]
        public async Task<ServiceResponse<List<NotificationDto>>> Get() =>
            ServiceResponse<List<NotificationDto>>.Ok(await _notificationService.GetAsync(User.GetRole(), User.GetUserId()));

        [HttpGet("unread-count")]
        public async Task<ServiceResponse<int>> UnreadCount() =>
            ServiceResponse<int>.Ok(await _notificationService.GetUnreadCountAsync(User.GetRole(), User.GetUserId()));

        [HttpPost("read-all")]
        public async Task<ServiceResponse<bool>> ReadAll()
        {
            await _notificationService.MarkAllReadAsync(User.GetRole(), User.GetUserId());
            return ServiceResponse<bool>.Ok(true);
        }
    }
}
