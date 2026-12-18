using System.Net;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Common;
using Appointment.Data.Context;
using Appointment.Service.DTOs;
using Appointment.Service.Implementations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>Tek hesap: giriş, modlar, e-postayla ekip daveti, çalışan yetkileri ve bildirimleri.</summary>
    public class EmployeeAccessTests : IDisposable
    {
        private const string Tuesday = "2030-01-08";
        private const string Password = "calisan123";
        private readonly ApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        private static string Mail(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

        private sealed record Session(HttpClient Client, AuthResponse Auth, string Email)
        {
            public AuthUserDto User => Auth.User;
        }

        private async Task<Session> ToSession(HttpResponseMessage res, string email)
        {
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return new Session(_factory.CreateClient().WithToken(auth.Token), auth, email);
        }

        private async Task<(Session Owner, int Id, int ServiceId)> BusinessAsync(string name = "Ekip Kuaför")
        {
            var mail = Mail("biz");
            var owner = await ToSession(await _factory.CreateClient().PostJson("/api/auth/register/business", new
            {
                name, businessSectorId = 1, mail, phoneNumber = "5321112233", authorisedName = "Elif Kaya", password = "secret123"
            }), mail);
            var service = await owner.Client.PostJson("/api/my-business/services", new { name = "Saç Kesimi", duration = 30, price = 250m });
            return (owner, owner.User.Id, (await service.ReadEnvelope<BusinessServiceDto>()).Data!.No);
        }

        private async Task<Session> UserAsync(string? email = null, string name = "Mehmet Demir")
        {
            email ??= Mail("user");
            return await ToSession(await _factory.CreateClient().PostJson("/api/auth/register/customer",
                new { name, email, mobileNo = "5551112233", password = Password }), email);
        }

        private Task<HttpResponseMessage> LoginAsync(string email, string password = Password) =>
            _factory.CreateClient().PostJson("/api/auth/login", new { email, password });

        private async Task<AuthUserDto> LoginUserAsync(string email, string password = Password) =>
            (await (await LoginAsync(email, password)).ReadEnvelope<AuthResponse>()).Data!.User;

        private static object Employee(string name, string? email = null, EmployeePermissionDto? permission = null) =>
            new { firstName = name, email, permission = permission ?? new EmployeePermissionDto() };

        /// <summary>İşletme e-postayla davet eder; kayıt "davetli" açılır.</summary>
        private static async Task<EmployeeDto> InviteAsync(HttpClient business, string name, string email, EmployeePermissionDto? permission = null)
        {
            var res = await business.PostJson("/api/my-business/employees", Employee(name, email, permission));
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<EmployeeDto>()).Data!;
        }

        /// <summary>Kayıtlı bir kullanıcı davet edilir ve kabul eder; çalışan modundaki oturumu döner.</summary>
        private async Task<(Session Employee, int Id)> JoinAsync(HttpClient business, string name, EmployeePermissionDto? permission = null, Session? user = null)
        {
            user ??= await UserAsync();
            var id = (await InviteAsync(business, name, user.Email, permission)).No;
            return (await ToSession(await user.Client.PostAsync($"/api/account/invites/{id}/accept", null), user.Email), id);
        }

        private static async Task<int> BookAsync(HttpClient customer, int businessId, int serviceId, int employeeId, string hour)
        {
            var res = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, employeeId, appointmentDate = Tuesday, startHour = hour });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<AppointmentDto>()).Data!.No;
        }

        private static async Task<List<T>> ListAsync<T>(HttpClient client, string url) => (await (await client.GetAsync(url)).ReadEnvelope<List<T>>()).Data!;

        private static async Task<EmployeeDto> GetAsync(HttpClient business, int id) =>
            (await (await business.GetAsync($"/api/my-business/employees/{id}")).ReadEnvelope<EmployeeDto>()).Data!;

        private static Task<HttpResponseMessage> SwitchAsync(HttpClient client, string role, int? id = null) =>
            client.PostJson("/api/auth/switch-mode", new { role, id });

        private static string[] Modes(AuthUserDto user) => user.Modes.Select(m => $"{m.Role}:{m.Id}").ToArray();

        [Fact]
        public async Task Single_login_opens_business_then_employee_then_customer_mode()
        {
            var (owner, businessId, _) = await BusinessAsync();
            var plain = await UserAsync();
            var (employee, employeeId) = await JoinAsync(owner.Client, "Ali");

            // İşletmesi olan: işletme modu. Aynı hesap müşteri moduna da geçebilir.
            var asOwner = await LoginUserAsync(owner.Email.ToUpperInvariant(), "secret123");
            Assert.Equal((UserRoles.Business, businessId, "Ekip Kuaför"), (asOwner.Role, asOwner.Id, asOwner.Name));
            Assert.Equal(new[] { $"Business:{businessId}", $"Customer:{asOwner.AccountId}" }, Modes(asOwner));

            // Bir işletmenin çalışanı: çalışan modu.
            var asEmployee = await LoginUserAsync(employee.Email);
            Assert.Equal((UserRoles.Employee, employeeId), (asEmployee.Role, asEmployee.Id));
            Assert.Equal(new[] { $"Employee:{employeeId}", $"Customer:{asEmployee.AccountId}" }, Modes(asEmployee));
            Assert.Equal("Ekip Kuaför", asEmployee.Modes[0].Name);

            // Yalnızca müşteri: müşteri modu.
            var asCustomer = await LoginUserAsync(plain.Email);
            Assert.Equal((UserRoles.Customer, asCustomer.AccountId), (asCustomer.Role, asCustomer.Id));
            Assert.Single(asCustomer.Modes);

            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(plain.Email, "yanlis123")).StatusCode);
            // İşletme kaydı aynı e-postayla ikinci hesap açmaz
            var duplicate = await _factory.CreateClient().PostJson("/api/auth/register/business", new
            {
                name = "İkinci", businessSectorId = 1, mail = plain.Email, phoneNumber = "5321112233", authorisedName = "X", password = "secret123"
            });
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        }

        [Fact]
        public async Task Modes_are_switched_without_signing_in_again()
        {
            var (owner, businessId, _) = await BusinessAsync();
            var (other, otherId, otherService) = await BusinessAsync("Diğer Kuaför");
            var (employee, employeeId) = await JoinAsync(owner.Client, "Ali");

            // Çalışan müşteri moduna geçip başka işletmeden randevu alır
            Assert.Equal(HttpStatusCode.Forbidden, (await employee.Client.GetAsync("/api/appointments")).StatusCode);
            var asCustomer = await ToSession(await SwitchAsync(employee.Client, "Customer"), employee.Email);
            Assert.Equal(UserRoles.Customer, asCustomer.User.Role);
            var booked = await asCustomer.Client.PostJson("/api/appointments", new { businessId = otherId, businessServiceId = otherService, appointmentDate = Tuesday, startHour = "10:00" });
            Assert.Equal(HttpStatusCode.OK, booked.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await asCustomer.Client.GetAsync("/api/employee")).StatusCode);

            // Geri dönüş ve hesabında olmayan modlar
            var back = await ToSession(await SwitchAsync(asCustomer.Client, "Employee", employeeId), employee.Email);
            Assert.Equal((UserRoles.Employee, employeeId), (back.User.Role, back.User.Id));
            Assert.Equal(HttpStatusCode.BadRequest, (await SwitchAsync(back.Client, "Business")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await SwitchAsync(back.Client, "Employee", employeeId + 100)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await SwitchAsync(other.Client, "Business", businessId)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await SwitchAsync(other.Client, "Employee")).StatusCode);

            // İşletme sahibi müşteri modunda: işletme paneli kapalı, müşteri uçları açık
            var ownerAsCustomer = await ToSession(await SwitchAsync(owner.Client, "Customer"), owner.Email);
            Assert.Equal("Elif Kaya", ownerAsCustomer.User.Name);
            Assert.Equal(HttpStatusCode.Forbidden, (await ownerAsCustomer.Client.GetAsync("/api/my-business")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await ownerAsCustomer.Client.PutAsync($"/api/favorites/{otherId}", null)).StatusCode);
            var me = (await (await ownerAsCustomer.Client.GetAsync("/api/customers/me")).ReadEnvelope<CustomerDto>()).Data!;
            Assert.Equal(businessId, me.LinkedBusinessId);
        }

        [Fact]
        public async Task Customer_opens_a_business_on_the_same_account()
        {
            var user = await UserAsync();
            var body = new { name = "Yeni Salon", businessSectorId = 1, phoneNumber = "5321112233", city = "İstanbul" };
            var opened = await ToSession(await user.Client.PostJson("/api/auth/business", body), user.Email);
            Assert.Equal((UserRoles.Business, "Yeni Salon", user.User.AccountId), (opened.User.Role, opened.User.Name, opened.User.AccountId));
            Assert.Equal(HttpStatusCode.OK, (await opened.Client.GetAsync("/api/my-business")).StatusCode);

            // Bir hesabın tek işletmesi olur; sonraki girişte işletme modu açılır
            Assert.Equal(HttpStatusCode.Conflict, (await opened.Client.PostJson("/api/auth/business", body)).StatusCode);
            Assert.Equal(UserRoles.Business, (await LoginUserAsync(user.Email)).Role);
            // Eski (müşteri modundaki) token çalışmaya devam eder; GET me güncel modları verir
            var refreshed = (await (await user.Client.GetAsync("/api/auth/me")).ReadEnvelope<AuthResponse>()).Data!.User;
            Assert.Equal((UserRoles.Customer, 2), (refreshed.Role, refreshed.Modes.Count));
        }

        [Fact]
        public async Task Invited_person_joins_the_team_only_after_accepting()
        {
            var (owner, businessId, serviceId) = await BusinessAsync();
            var user = await UserAsync(name: "Ali Yılmaz");
            var customer = await UserAsync();

            // E-postasız çalışan eklenemez
            Assert.Equal(HttpStatusCode.BadRequest, (await owner.Client.PostJson("/api/my-business/employees", Employee("Ali"))).StatusCode);

            var invited = await InviteAsync(owner.Client, "Ali", user.Email.ToUpperInvariant());
            Assert.Equal((EmployeeAccess.Invited, false, user.Email), (invited.Access, invited.IsInTeam, invited.LoginEmail));
            Assert.Equal(HttpStatusCode.Conflict, (await owner.Client.PostJson("/api/my-business/employees", Employee("Ali 2", user.Email))).StatusCode);

            // Onaylanana kadar müşteriler göremez, randevu alamaz
            var detail = (await (await customer.Client.GetAsync($"/api/businesses/{businessId}")).ReadEnvelope<BusinessDetailDto>()).Data!;
            Assert.Empty(detail.Employees);
            var early = await customer.Client.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, employeeId = invited.No, appointmentDate = Tuesday, startHour = "10:00" });
            Assert.NotEqual(HttpStatusCode.OK, early.StatusCode);

            // Davet kişiye bildirim olarak gelir
            var notification = Assert.Single(await ListAsync<NotificationDto>(user.Client, "/api/notifications"));
            Assert.Equal((NotificationType.EmployeeInvite, businessId), (notification.Type, notification.BusinessId));
            var invite = Assert.Single(await ListAsync<EmployeeInvitationDto>(user.Client, "/api/account/invites"));
            Assert.Equal((invited.No, "Ekip Kuaför"), (invite.Id, invite.BusinessName));
            // Başkası kabul edemez
            Assert.Equal(HttpStatusCode.BadRequest, (await customer.Client.PostAsync($"/api/account/invites/{invited.No}/accept", null)).StatusCode);

            var joined = await ToSession(await user.Client.PostAsync($"/api/account/invites/{invited.No}/accept", null), user.Email);
            Assert.Equal((UserRoles.Employee, invited.No, "Ali Yılmaz"), (joined.User.Role, joined.User.Id, joined.User.Name));
            var me = (await (await joined.Client.GetAsync("/api/employee")).ReadEnvelope<EmployeeProfileDto>()).Data!;
            Assert.Equal((invited.No, businessId, "Ekip Kuaför", user.Email), (me.No, me.BusinessId, me.BusinessName, me.Email));

            var saved = await GetAsync(owner.Client, invited.No);
            Assert.Equal((EmployeeAccess.Active, true), (saved.Access, saved.IsInTeam));
            Assert.Equal("Davet kabul edildi", (await ListAsync<NotificationDto>(owner.Client, "/api/notifications"))[0].Title);
            Assert.Empty(await ListAsync<EmployeeInvitationDto>(user.Client, "/api/account/invites"));
            Assert.Equal(HttpStatusCode.BadRequest, (await user.Client.PostAsync($"/api/account/invites/{invited.No}/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await owner.Client.PostJson($"/api/my-business/employees/{invited.No}/invite", new { email = Mail("x") })).StatusCode);

            detail = (await (await customer.Client.GetAsync($"/api/businesses/{businessId}")).ReadEnvelope<BusinessDetailDto>()).Data!;
            Assert.Equal(invited.No, Assert.Single(detail.Employees).No);
            await BookAsync(customer.Client, businessId, serviceId, invited.No, "10:00");
        }

        [Fact]
        public async Task Invite_to_unregistered_email_waits_until_that_person_registers()
        {
            var (owner, _, _) = await BusinessAsync();
            var email = Mail("yeni");
            var invited = await InviteAsync(owner.Client, "Zeynep", email);
            Assert.Equal(EmployeeAccess.Invited, invited.Access);

            var user = await UserAsync(email);
            Assert.Equal(NotificationType.EmployeeInvite, Assert.Single(await ListAsync<NotificationDto>(user.Client, "/api/notifications")).Type);
            Assert.Equal(invited.No, Assert.Single(await ListAsync<EmployeeInvitationDto>(user.Client, "/api/account/invites")).Id);
            Assert.Equal(HttpStatusCode.OK, (await user.Client.PostAsync($"/api/account/invites/{invited.No}/accept", null)).StatusCode);
        }

        [Fact]
        public async Task Declined_or_expired_invite_does_not_add_to_the_team()
        {
            var (owner, _, _) = await BusinessAsync();
            var (other, _, _) = await BusinessAsync("Diğer Kuaför");
            var user = await UserAsync(name: "Ali Yılmaz");

            // Ret: kayıt kalkar, işletme haber alır
            var declined = await InviteAsync(owner.Client, "Ali", user.Email);
            Assert.Equal(HttpStatusCode.NotFound, (await other.Client.PostJson($"/api/my-business/employees/{declined.No}/invite", new { email = user.Email })).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await other.Client.DeleteAsync($"/api/my-business/employees/{declined.No}/access")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await user.Client.PostAsync($"/api/account/invites/{declined.No}/decline", null)).StatusCode);
            Assert.Empty(await ListAsync<EmployeeDto>(owner.Client, "/api/my-business/employees"));
            Assert.Equal("Davet reddedildi", (await ListAsync<NotificationDto>(owner.Client, "/api/notifications"))[0].Title);
            Assert.Equal(UserRoles.Customer, (await LoginUserAsync(user.Email)).Role);

            // Süre: 7 gün sonra kabul edilemez; işletme yeniden gönderebilir
            var expired = await InviteAsync(owner.Client, "Ali", user.Email);
            _factory.Clock.Advance(TimeSpan.FromDays(7));
            Assert.Empty(await ListAsync<EmployeeInvitationDto>(user.Client, "/api/account/invites"));
            Assert.Equal(HttpStatusCode.BadRequest, (await user.Client.PostAsync($"/api/account/invites/{expired.No}/accept", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await owner.Client.PostJson($"/api/my-business/employees/{expired.No}/invite", new { email = user.Email })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await user.Client.PostAsync($"/api/account/invites/{expired.No}/accept", null)).StatusCode);

            // İşletme daveti iptal ederse kayıt da kalkar
            var cancelled = await InviteAsync(owner.Client, "Veli", Mail("veli"));
            Assert.Equal(HttpStatusCode.OK, (await owner.Client.DeleteAsync($"/api/my-business/employees/{cancelled.No}/access")).StatusCode);
            Assert.Equal(expired.No, Assert.Single(await ListAsync<EmployeeDto>(owner.Client, "/api/my-business/employees")).No);
        }

        [Fact]
        public async Task One_person_works_at_two_businesses_and_owner_joins_own_team_directly()
        {
            var (first, _, _) = await BusinessAsync("Birinci");
            var (second, _, _) = await BusinessAsync("İkinci");
            var user = await UserAsync();
            var (_, firstId) = await JoinAsync(first.Client, "Ali", user: user);
            var (session, secondId) = await JoinAsync(second.Client, "Ali", user: user);

            Assert.Equal(new[] { $"Employee:{firstId}", $"Employee:{secondId}", $"Customer:{user.User.AccountId}" }, Modes(session.User));
            Assert.Equal(new[] { "Birinci", "İkinci" }, session.User.Modes.Take(2).Select(m => m.Name));
            Assert.Equal(secondId, session.User.Id);
            var toFirst = await ToSession(await SwitchAsync(session.Client, "Employee", firstId), user.Email);
            Assert.Equal("Birinci", (await (await toFirst.Client.GetAsync("/api/employee")).ReadEnvelope<EmployeeProfileDto>()).Data!.BusinessName);

            // Sahip kendi e-postasını yazarsa onay beklenmez; hesabında üç mod olur
            var self = await InviteAsync(first.Client, "Elif", first.Email);
            Assert.Equal((EmployeeAccess.Active, true), (self.Access, self.IsInTeam));
            var owner = await LoginUserAsync(first.Email, "secret123");
            Assert.Equal(new[] { UserRoles.Business, UserRoles.Employee, UserRoles.Customer }, owner.Modes.Select(m => m.Role));
            Assert.Equal(UserRoles.Business, owner.Role);
        }

        [Fact]
        public async Task Permissions_limit_what_the_employee_sees_and_does()
        {
            var (owner, businessId, serviceId) = await BusinessAsync();
            var business = owner.Client;
            var (employee, ali) = await JoinAsync(business, "Ali");
            var (_, veli) = await JoinAsync(business, "Veli");
            var client = employee.Client;
            var customer = (await UserAsync()).Client;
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

            // Çalışan modunda işletme ve müşteri uçları kapalı
            foreach (var url in new[] { "/api/my-business", "/api/my-business/customers", "/api/customers/me", "/api/appointments", "/api/favorites" })
                Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await business.GetAsync("/api/employee")).StatusCode);

            // Yetkiler verilince yeniden giriş gerekmez
            var all = new EmployeePermissionDto { GainSee = true, AppointmentsSee = true, AddedCustomer = true, AppointmentsManage = true };
            Assert.Equal(HttpStatusCode.OK, (await business.PutJson($"/api/my-business/employees/{ali}", Employee("Ali", permission: all))).StatusCode);
            Assert.Equal(EmployeeAccess.Active, (await GetAsync(business, ali)).Access);
            Assert.Equal(2, (await ListAsync<AppointmentDto>(client, "/api/employee/appointments")).Count);
            Assert.Equal(HttpStatusCode.OK, (await client.PostAsync($"/api/employee/appointments/{mine}/approve", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync($"/api/employee/appointments/{others}/approve", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/employee/finance/summary")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/employee/customers", person)).StatusCode);
        }

        [Fact]
        public async Task Employee_is_notified_about_own_appointments_in_any_mode()
        {
            var (owner, businessId, serviceId) = await BusinessAsync();
            var business = owner.Client;
            var (employee, ali) = await JoinAsync(business, "Ali", new EmployeePermissionDto { AppointmentsManage = true });
            var (_, veli) = await JoinAsync(business, "Veli");
            var client = employee.Client;
            // Telefon müşteri modundayken kaydedilse de çalışan bildirimlerini alır
            var asCustomer = await ToSession(await SwitchAsync(client, "Customer"), employee.Email);
            const string phone = "ExponentPushToken[ali]";
            Assert.Equal(HttpStatusCode.OK, (await asCustomer.Client.PostJson("/api/notifications/devices", new { token = phone, platform = "ios" })).StatusCode);

            var customer = (await UserAsync()).Client;
            await BookAsync(customer, businessId, serviceId, veli, "09:00");
            Assert.Empty(await ListAsync<NotificationDto>(client, "/api/notifications"));

            var first = await BookAsync(customer, businessId, serviceId, ali, "10:00");
            var requested = Assert.Single(await ListAsync<NotificationDto>(client, "/api/notifications"));
            Assert.Equal((NotificationType.AppointmentRequested, UserRoles.Employee, ali), (requested.Type, requested.Role, requested.UserId));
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
        public async Task Removal_ends_employee_mode_at_once_but_the_account_stays()
        {
            var (owner, _, _) = await BusinessAsync();
            var business = owner.Client;
            var user = await UserAsync();
            var (employee, ali) = await JoinAsync(business, "Ali", user: user);

            // Hesap bağı kaldırılır: çalışan modu kapanır, kayıt ekipte kalır ve yeniden davet edilebilir
            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/employees/{ali}/access")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await employee.Client.GetAsync("/api/employee")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await employee.Client.GetAsync("/api/notifications")).StatusCode);
            Assert.Equal(UserRoles.Customer, (await LoginUserAsync(user.Email)).Role);
            Assert.Equal(HttpStatusCode.OK, (await user.Client.GetAsync("/api/customers/me")).StatusCode);
            var unlinked = await GetAsync(business, ali);
            Assert.Equal((EmployeeAccess.None, true), (unlinked.Access, unlinked.IsInTeam));

            Assert.Equal(HttpStatusCode.OK, (await business.PostJson($"/api/my-business/employees/{ali}/invite", new { email = user.Email })).StatusCode);
            var again = await ToSession(await user.Client.PostAsync($"/api/account/invites/{ali}/accept", null), user.Email);

            // Çalışan silinince de kapanır; kişi başka işletmeye katılabilir
            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/employees/{ali}")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await again.Client.GetAsync("/api/employee")).StatusCode);
            var (other, _, _) = await BusinessAsync("Diğer Kuaför");
            var (rejoined, _) = await JoinAsync(other.Client, "Ali", user: user);

            // Çalışan kendisi ayrılır: ekipten çıkar, işletme haber alır, çalışan modu kapanır
            Assert.Equal(HttpStatusCode.OK, (await rejoined.Client.DeleteAsync("/api/employee")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await rejoined.Client.GetAsync("/api/employee")).StatusCode);
            Assert.Empty(await ListAsync<EmployeeDto>(other.Client, "/api/my-business/employees"));
            Assert.Equal("Çalışan ayrıldı", (await ListAsync<NotificationDto>(other.Client, "/api/notifications"))[0].Title);
        }

        [Fact]
        public async Task Password_belongs_to_the_account_in_every_mode()
        {
            var (owner, _, _) = await BusinessAsync();
            var (employee, _) = await JoinAsync(owner.Client, "Ali");
            Assert.Equal(HttpStatusCode.OK, (await employee.Client.PostJson("/api/auth/change-password", new { currentPassword = Password, newPassword = "yeni1234" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(employee.Email, "yeni1234")).StatusCode);

            await _factory.CreateClient().PostJson("/api/auth/forgot-password", new { email = employee.Email });
            var reset = await _factory.CreateClient().PostJson("/api/auth/reset-password",
                new { email = employee.Email, code = _factory.Emails.LastCodeFor(employee.Email), newPassword = "sifirla123" });
            Assert.Equal(UserRoles.Employee, (await reset.ReadEnvelope<AuthResponse>()).Data!.User.Role);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(employee.Email, "sifirla123")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(employee.Email)).StatusCode);
        }

        [Fact]
        public async Task Old_separate_logins_are_moved_to_user_accounts()
        {
            var (owner, businessId, _) = await BusinessAsync();
            var legacyMail = Mail("eski-isletme");
            var employeeMail = Mail("eski-calisan");
            int legacyBusiness, legacyEmployee, plainEmployee;

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                // Eski sürüm: işletmenin kendi şifresi var, kullanıcı hesabı yok.
                var business = new Business
                {
                    Name = "Eski Kuaför", BusinessSectorId = 1, Mail = legacyMail, PhoneNumber = "5320000000", AuthorisedName = "Eski Sahip",
                    PasswordHash = PasswordService.Hash("isletme123"), BusinessInfo = new BusinessInfo(), WorkHours = AuthService.DefaultWorkHours()
                };
                // Eski sürüm: çalışan davet koduyla kendi e-posta ve şifresini belirlemiş.
                var withLogin = new Employee { BusinessId = businessId, FirstName = "Kodlu", LoginEmail = employeeMail, PasswordHash = PasswordService.Hash("kodlu123") };
                var plain = new Employee { BusinessId = businessId, FirstName = "Onaysız", InviteCodeHash = "ABC", InviteExpiresAt = DateTime.UtcNow.AddDays(3) };
                db.AddRange(business, withLogin, plain);
                await db.SaveChangesAsync();
                (legacyBusiness, legacyEmployee, plainEmployee) = (business.No, withLogin.No, plain.No);

                Assert.Equal(3, await AccountUnifier.RunAsync(db));
                Assert.Equal(0, await AccountUnifier.RunAsync(db));
            }

            var asOwner = await LoginUserAsync(legacyMail, "isletme123");
            Assert.Equal((UserRoles.Business, legacyBusiness), (asOwner.Role, asOwner.Id));
            var asEmployee = await LoginUserAsync(employeeMail, "kodlu123");
            Assert.Equal((UserRoles.Employee, legacyEmployee, "Kodlu"), (asEmployee.Role, asEmployee.Id, asEmployee.Name));

            // Onaysız eski çalışan ekipte kalır; hesaba bağlı değildir ve e-postayla davet edilebilir
            var plainDto = await GetAsync(owner.Client, plainEmployee);
            Assert.Equal((EmployeeAccess.None, true, null), (plainDto.Access, plainDto.IsInTeam, plainDto.InviteExpiresAt));
            var user = await UserAsync();
            Assert.Equal(HttpStatusCode.OK, (await owner.Client.PostJson($"/api/my-business/employees/{plainEmployee}/invite", new { email = user.Email })).StatusCode);
            var invited = await GetAsync(owner.Client, plainEmployee);
            Assert.Equal((EmployeeAccess.Invited, true), (invited.Access, invited.IsInTeam));
            // Reddedilirse kayıt silinmez, yalnızca davet kalkar
            Assert.Equal(HttpStatusCode.OK, (await user.Client.PostAsync($"/api/account/invites/{plainEmployee}/decline", null)).StatusCode);
            Assert.Equal(EmployeeAccess.None, (await GetAsync(owner.Client, plainEmployee)).Access);
        }
    }
}
