using System.Net;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>Çalışan daveti, girişi, yetkileri ve bildirimleri.</summary>
    public class EmployeeAccessTests : IDisposable
    {
        private const string Tuesday = "2030-01-08";
        private readonly ApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        private static string Mail(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

        private async Task<(HttpClient Client, AuthResponse Auth)> RegisterAsync(string url, object body)
        {
            var res = await _factory.CreateClient().PostJson(url, body);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return (_factory.CreateClient().WithToken(auth.Token), auth);
        }

        private async Task<(HttpClient Client, int Id, int ServiceId)> BusinessAsync()
        {
            var (client, auth) = await RegisterAsync("/api/auth/register/business", new
            {
                name = "Ekip Kuaför", businessSectorId = 1, mail = Mail("biz"), phoneNumber = "5321112233", authorisedName = "Elif Kaya", password = "secret123"
            });
            var service = await client.PostJson("/api/my-business/services", new { name = "Saç Kesimi", duration = 30, price = 250m });
            return (client, auth.User.Id, (await service.ReadEnvelope<BusinessServiceDto>()).Data!.No);
        }

        private async Task<HttpClient> CustomerAsync() => (await RegisterAsync("/api/auth/register/customer", new
        {
            name = "Mehmet Demir", email = Mail("cus"), mobileNo = "5551112233", password = "secret123"
        })).Client;

        private static object Employee(string name, EmployeePermissionDto? permission = null) =>
            new { firstName = name, permission = permission ?? new EmployeePermissionDto() };

        private static async Task<int> AddEmployeeAsync(HttpClient business, string name, EmployeePermissionDto? permission = null) =>
            (await (await business.PostJson("/api/my-business/employees", Employee(name, permission))).ReadEnvelope<EmployeeDto>()).Data!.No;

        private static async Task<string> InviteAsync(HttpClient business, int employeeId)
        {
            var res = await business.PostAsync($"/api/my-business/employees/{employeeId}/invite", null);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<EmployeeInviteDto>()).Data!.Code;
        }

        private async Task<(HttpClient Client, string Email)> JoinAsync(HttpClient business, int employeeId)
        {
            var email = Mail("emp");
            var (client, _) = await RegisterAsync("/api/auth/employee/activate", new { code = await InviteAsync(business, employeeId), email, password = "calisan123" });
            return (client, email);
        }

        private Task<HttpResponseMessage> LoginAsync(string email, string password = "calisan123") =>
            _factory.CreateClient().PostJson("/api/auth/login", new { email, password, role = "Employee" });

        private static async Task<int> BookAsync(HttpClient customer, int businessId, int serviceId, int employeeId, string hour)
        {
            var res = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, employeeId, appointmentDate = Tuesday, startHour = hour });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<AppointmentDto>()).Data!.No;
        }

        private static async Task<List<T>> ListAsync<T>(HttpClient client, string url) => (await (await client.GetAsync(url)).ReadEnvelope<List<T>>()).Data!;

        private static async Task<EmployeeDto> GetAsync(HttpClient business, int id) =>
            (await (await business.GetAsync($"/api/my-business/employees/{id}")).ReadEnvelope<EmployeeDto>()).Data!;

        [Fact]
        public async Task Employee_joins_with_invite_code_and_logs_in()
        {
            var (business, businessId, _) = await BusinessAsync();
            var id = await AddEmployeeAsync(business, "Ali");
            Assert.Equal(EmployeeAccess.None, (await GetAsync(business, id)).Access);

            var old = await InviteAsync(business, id);
            var code = await InviteAsync(business, id);
            Assert.Equal(EmployeeAccess.Invited, (await GetAsync(business, id)).Access);

            var email = Mail("Ali");
            Task<HttpResponseMessage> Activate(string c, string mail) =>
                _factory.CreateClient().PostJson("/api/auth/employee/activate", new { code = c, email = mail, password = "calisan123" });

            // Yeni kod eskisini geçersiz kılar
            Assert.Equal(HttpStatusCode.BadRequest, (await Activate(old, email)).StatusCode);
            // Küçük harf ve tiresiz yazım kabul edilir
            var joined = (await (await Activate(code.ToLowerInvariant().Replace("-", " "), email)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(UserRoles.Employee, joined.User.Role);
            Assert.False(joined.User.CanSwitchRole);
            // Kod tek kullanımlık
            Assert.Equal(HttpStatusCode.BadRequest, (await Activate(code, Mail("x"))).StatusCode);

            var login = (await (await LoginAsync(email.ToUpperInvariant())).ReadEnvelope<AuthResponse>()).Data!;
            var client = _factory.CreateClient().WithToken(login.Token);
            var me = (await (await client.GetAsync("/api/employee")).ReadEnvelope<EmployeeProfileDto>()).Data!;
            Assert.Equal((id, businessId, "Ekip Kuaför"), (me.No, me.BusinessId, me.BusinessName));
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(email, "yanlis123")).StatusCode);

            var saved = await GetAsync(business, id);
            Assert.Equal((EmployeeAccess.Active, email.ToLowerInvariant()), (saved.Access, saved.LoginEmail));
            Assert.Equal(HttpStatusCode.Conflict, (await business.PostAsync($"/api/my-business/employees/{id}/invite", null)).StatusCode);

            // Aynı e-posta ikinci çalışanda kullanılamaz
            var second = await AddEmployeeAsync(business, "Veli");
            Assert.Equal(HttpStatusCode.Conflict, (await Activate(await InviteAsync(business, second), email)).StatusCode);
        }

        [Fact]
        public async Task Invite_expires_and_belongs_to_the_business()
        {
            var (business, _, _) = await BusinessAsync();
            var (other, _, _) = await BusinessAsync();
            var id = await AddEmployeeAsync(business, "Ali");
            Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"/api/my-business/employees/{id}/invite", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync($"/api/my-business/employees/{id}/access")).StatusCode);

            var code = await InviteAsync(business, id);
            _factory.Clock.Advance(TimeSpan.FromDays(7));
            var res = await _factory.CreateClient().PostJson("/api/auth/employee/activate", new { code, email = Mail("geç"), password = "calisan123" });
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        }

        [Fact]
        public async Task Permissions_limit_what_the_employee_sees_and_does()
        {
            var (business, businessId, serviceId) = await BusinessAsync();
            var ali = await AddEmployeeAsync(business, "Ali");
            var veli = await AddEmployeeAsync(business, "Veli");
            var (client, _) = await JoinAsync(business, ali);
            var customer = await CustomerAsync();
            var mine = await BookAsync(customer, businessId, serviceId, ali, "10:00");
            var others = await BookAsync(customer, businessId, serviceId, veli, "11:00");

            // Yetkisiz: yalnızca kendi randevusu; filtreyle başkasınınki istenemez
            Assert.Equal(mine, Assert.Single(await ListAsync<AppointmentDto>(client, "/api/employee/appointments")).No);
            Assert.Equal(mine, Assert.Single(await ListAsync<AppointmentDto>(client, $"/api/employee/appointments?employeeId={veli}")).No);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync($"/api/employee/appointments/{mine}/approve", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/employee/finance/summary")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/employee/finance/expenses")).StatusCode);
            var person = new { name = "Yeni Müşteri", mobileNo = "5559998877" };
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostJson("/api/employee/customers", person)).StatusCode);

            // İşletme ve müşteri uçları kapalı; No'su aynı olan müşteri ya da işletmeye geçemez
            foreach (var url in new[] { "/api/my-business", "/api/my-business/customers", "/api/customers/me", "/api/appointments", "/api/favorites" })
                Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/auth/switch-role", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await business.GetAsync("/api/employee")).StatusCode);

            // Yetkiler verilince yeniden giriş gerekmez
            var all = new EmployeePermissionDto { GainSee = true, AppointmentsSee = true, AddedCustomer = true, AppointmentsManage = true };
            Assert.Equal(HttpStatusCode.OK, (await business.PutJson($"/api/my-business/employees/{ali}", Employee("Ali", all))).StatusCode);
            Assert.Equal(2, (await ListAsync<AppointmentDto>(client, "/api/employee/appointments")).Count);
            Assert.Equal(HttpStatusCode.OK, (await client.PostAsync($"/api/employee/appointments/{mine}/approve", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync($"/api/employee/appointments/{others}/approve", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/employee/finance/summary")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/employee/customers", person)).StatusCode);
        }

        [Fact]
        public async Task Employee_is_notified_about_own_appointments_only()
        {
            var (business, businessId, serviceId) = await BusinessAsync();
            var ali = await AddEmployeeAsync(business, "Ali", new EmployeePermissionDto { AppointmentsManage = true });
            var veli = await AddEmployeeAsync(business, "Veli");
            var (client, _) = await JoinAsync(business, ali);
            const string phone = "ExponentPushToken[ali]";
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/notifications/devices", new { token = phone, platform = "ios" })).StatusCode);

            var customer = await CustomerAsync();
            await BookAsync(customer, businessId, serviceId, veli, "09:00");
            Assert.Empty(await ListAsync<NotificationDto>(client, "/api/notifications"));

            var first = await BookAsync(customer, businessId, serviceId, ali, "10:00");
            var requested = Assert.Single(await ListAsync<NotificationDto>(client, "/api/notifications"));
            Assert.Equal((NotificationType.AppointmentRequested, UserRoles.Employee), (requested.Type, requested.Role));
            Assert.Contains("Onayınızı bekliyor", requested.Body);
            for (var i = 0; i < 100 && !_factory.Push.Sent.Any(m => m.To == phone); i++) await Task.Delay(50);
            Assert.Single(_factory.Push.Sent, m => m.To == phone);

            await business.PostAsync($"/api/my-business/appointments/{first}/approve", null);
            await customer.PostAsync($"/api/appointments/{first}/cancel", null);
            Assert.Equal(new[] { NotificationType.AppointmentCancelled, NotificationType.AppointmentApproved, NotificationType.AppointmentRequested },
                (await ListAsync<NotificationDto>(client, "/api/notifications")).Select(n => n.Type));

            // Çalışan iptal ederse müşteri ve işletme haber alır; kendisine bildirim gitmez
            var second = await BookAsync(customer, businessId, serviceId, ali, "12:00");
            Assert.Equal(HttpStatusCode.OK, (await client.PostAsync($"/api/employee/appointments/{second}/cancel", null)).StatusCode);
            Assert.Equal(second, (await ListAsync<NotificationDto>(customer, "/api/notifications"))[0].AppointmentId);
            Assert.Equal("Çalışanınız talebi reddetti", (await ListAsync<NotificationDto>(business, "/api/notifications"))[0].Title);
            Assert.Equal(4, (await ListAsync<NotificationDto>(client, "/api/notifications")).Count);
        }

        [Fact]
        public async Task Removed_access_ends_the_session_at_once()
        {
            var (business, businessId, serviceId) = await BusinessAsync();
            var ali = await AddEmployeeAsync(business, "Ali");
            var (client, email) = await JoinAsync(business, ali);
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/notifications/devices", new { token = "ExponentPushToken[eski]", platform = "ios" })).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/employees/{ali}/access")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/employee")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/notifications")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(email)).StatusCode);

            // Yeniden davet edilebilir; çalışan silinince de giriş kapanır ve e-posta başka işletmede kullanılabilir
            var (again, email2) = await JoinAsync(business, ali);
            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/employees/{ali}")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await again.GetAsync("/api/employee")).StatusCode);
            var (other, _, _) = await BusinessAsync();
            var code = await InviteAsync(other, await AddEmployeeAsync(other, "Ali"));
            Assert.Equal(HttpStatusCode.OK, (await _factory.CreateClient().PostJson("/api/auth/employee/activate", new { code, email = email2, password = "calisan123" })).StatusCode);
        }

        [Fact]
        public async Task Employee_changes_and_resets_password()
        {
            var (business, _, _) = await BusinessAsync();
            var (client, email) = await JoinAsync(business, await AddEmployeeAsync(business, "Ali"));
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/auth/change-password", new { currentPassword = "calisan123", newPassword = "yeni1234" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(email, "yeni1234")).StatusCode);

            await _factory.CreateClient().PostJson("/api/auth/forgot-password", new { email, role = "Employee" });
            var reset = await _factory.CreateClient().PostJson("/api/auth/reset-password",
                new { email, role = "Employee", code = _factory.Emails.LastCodeFor(email), newPassword = "sifirla123" });
            Assert.Equal(UserRoles.Employee, (await reset.ReadEnvelope<AuthResponse>()).Data!.User.Role);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(email, "sifirla123")).StatusCode);
        }
    }
}
