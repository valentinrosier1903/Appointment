using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class NotificationService : INotificationService
    {
        private const int ListLimit = 50;
        private readonly IRepository<UserNotification> _notifications;
        private readonly TimeProvider _timeProvider;

        public NotificationService(IRepository<UserNotification> notifications, TimeProvider timeProvider)
        {
            _notifications = notifications;
            _timeProvider = timeProvider;
        }

        public Task NotifyAsync(string role, int userId, string title, string body, int? appointmentId = null) =>
            _notifications.AddAsync(new UserNotification
            {
                Role = role,
                UserId = userId,
                Title = title,
                Body = body,
                AppointmentId = appointmentId,
                CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
            });

        public async Task<List<NotificationDto>> GetAsync(string role, int userId)
        {
            var list = await Mine(role, userId).AsNoTracking()
                .OrderByDescending(n => n.No)
                .Take(ListLimit)
                .ToListAsync();
            return list.Select(n => new NotificationDto
            {
                No = n.No,
                Title = n.Title,
                Body = n.Body,
                AppointmentId = n.AppointmentId,
                IsRead = n.IsRead,
                CreatedAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc)
            }).ToList();
        }

        public Task<int> GetUnreadCountAsync(string role, int userId) =>
            Mine(role, userId).CountAsync(n => !n.IsRead);

        public async Task MarkAllReadAsync(string role, int userId)
        {
            var unread = await Mine(role, userId).Where(n => !n.IsRead).ToListAsync();
            if (unread.Count == 0) return;
            foreach (var n in unread) n.IsRead = true;
            await _notifications.SaveChangesAsync();
        }

        private IQueryable<UserNotification> Mine(string role, int userId) =>
            _notifications.Query().Where(n => n.Role == role && n.UserId == userId);
    }

    /// <summary>
    /// Gelir: tamamlanan randevular. Gider: işletmenin elle girdiği kayıtlar.
    /// Komisyon: randevu tamamlanırken çalışanın o andaki oranıyla hesaplanıp randevuya yazılan tutar.
    /// </summary>
    public class FinanceService : IFinanceService
    {
        private readonly IRepository<BusinessAppointment> _appointments;
        private readonly IRepository<BusinessExpense> _expenses;
        private readonly IAppClock _clock;

        public FinanceService(IRepository<BusinessAppointment> appointments, IRepository<BusinessExpense> expenses, IAppClock clock)
        {
            _appointments = appointments;
            _expenses = expenses;
            _clock = clock;
        }

        public async Task<FinanceSummaryDto> GetSummaryAsync(int businessId, DateOnly? from, DateOnly? to)
        {
            var (start, end) = ResolveRange(from, to);

            // Tutarlar bellekte toplanır: SQLite decimal üzerinde SUM desteklemez.
            var appointments = await _appointments.Query().AsNoTracking()
                .IgnoreQueryFilters() // Silinmiş çalışanın geçmiş kazancı da görünsün.
                .Include(a => a.Employee)
                .Where(a => a.BusinessId == businessId && a.AppointmentDate >= start && a.AppointmentDate <= end
                            && a.Status != AppointmentStatus.Cancelled)
                .ToListAsync();
            var expenses = await _expenses.Query().AsNoTracking()
                .Where(e => e.BusinessId == businessId && e.Date >= start && e.Date <= end)
                .Select(e => e.Amount)
                .ToListAsync();

            var completed = appointments.Where(a => a.Status == AppointmentStatus.Completed).ToList();
            var expected = appointments.Where(a => a.IsActive).ToList();

            var summary = new FinanceSummaryDto
            {
                From = start,
                To = end,
                Income = completed.Sum(a => a.Price),
                CompletedCount = completed.Count,
                ExpectedIncome = expected.Sum(a => a.Price),
                ExpectedCount = expected.Count,
                Expenses = expenses.Sum(),
                Commissions = completed.Sum(a => a.CommissionAmount),
                Employees = completed
                    .GroupBy(a => a.EmployeeId)
                    .Select(g => new EmployeeEarningDto
                    {
                        EmployeeId = g.Key,
                        EmployeeName = g.Key == null ? "Çalışan atanmamış" : g.First().Employee?.FullName ?? "Silinmiş çalışan",
                        CompletedCount = g.Count(),
                        Revenue = g.Sum(a => a.Price),
                        Commission = g.Sum(a => a.CommissionAmount)
                    })
                    .OrderByDescending(e => e.Revenue)
                    .ToList()
            };
            summary.Net = summary.Income - summary.Expenses - summary.Commissions;
            return summary;
        }

        public async Task<List<ExpenseDto>> GetExpensesAsync(int businessId, DateOnly? from, DateOnly? to)
        {
            var (start, end) = ResolveRange(from, to);
            var list = await _expenses.Query().AsNoTracking()
                .Where(e => e.BusinessId == businessId && e.Date >= start && e.Date <= end)
                .OrderByDescending(e => e.Date).ThenByDescending(e => e.No)
                .ToListAsync();
            return list.Select(ToDto).ToList();
        }

        public async Task<ExpenseDto> AddExpenseAsync(int businessId, SaveExpenseRequest request)
        {
            if (request.Amount <= 0 || request.Amount > 100_000_000)
                throw new BusinessRuleException("Geçerli bir tutar giriniz.");
            if (request.Date == default)
                throw new BusinessRuleException("Tarih zorunludur.");
            if (request.Date > _clock.Today.AddYears(1))
                throw new BusinessRuleException("Gider tarihi en fazla bir yıl sonrası olabilir.");

            var expense = new BusinessExpense
            {
                BusinessId = businessId,
                Date = request.Date,
                Amount = Math.Round(request.Amount, 2),
                Category = request.Category.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
            };
            await _expenses.AddAsync(expense);
            return ToDto(expense);
        }

        public async Task DeleteExpenseAsync(int businessId, int expenseId)
        {
            var expense = await _expenses.GetByIdAsync(expenseId) ?? throw new NotFoundException("Gider kaydı bulunamadı.");
            if (expense.BusinessId != businessId)
                throw new ForbiddenException("Bu gider işletmenize ait değil.");
            await _expenses.DeleteAsync(expense);
        }

        /// <summary>Tarih verilmezse içinde bulunulan ay.</summary>
        private (DateOnly Start, DateOnly End) ResolveRange(DateOnly? from, DateOnly? to)
        {
            var today = _clock.Today;
            var start = from ?? new DateOnly(today.Year, today.Month, 1);
            var end = to ?? (from.HasValue ? today : start.AddMonths(1).AddDays(-1));
            if (end < start) throw new BusinessRuleException("Bitiş tarihi başlangıçtan önce olamaz.");
            return (start, end);
        }

        private static ExpenseDto ToDto(BusinessExpense e) => new()
        {
            No = e.No,
            Date = e.Date,
            Amount = e.Amount,
            Category = e.Category,
            Description = e.Description
        };
    }
}
