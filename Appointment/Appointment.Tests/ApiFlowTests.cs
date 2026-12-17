using System.Net;
using System.Text.Json;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    public class ApiFlowTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        // 8 Ocak 2030 Salı, 13 Ocak 2030 Pazar
        private const string Tuesday = "2030-01-08";
        private const string Sunday = "2030-01-13";

        public ApiFlowTests(ApiFactory factory)
        {
            _factory = factory;
        }

        private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

        private async Task<(HttpClient Client, int Id)> RegisterBusinessAsync()
        {
            var client = _factory.CreateClient();
            var res = await client.PostJson("/api/auth/register/business", new
            {
                name = "Test Kuaför",
                businessSectorId = 1,
                mail = Unique("biz"),
                phoneNumber = "5551112233",
                authorisedName = "Ayşe Yılmaz",
                password = "secret123",
                city = "İstanbul"
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.ReadEnvelope<AuthResponse>();
            return (client.WithToken(body.Data!.Token), body.Data.User.Id);
        }

        private async Task<HttpClient> RegisterCustomerAsync()
        {
            var client = _factory.CreateClient();
            var res = await client.PostJson("/api/auth/register/customer", new
            {
                name = "Mehmet Demir",
                email = Unique("cus"),
                mobileNo = "5559998877",
                password = "secret123"
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.ReadEnvelope<AuthResponse>();
            return client.WithToken(body.Data!.Token);
        }

        private static async Task<int> CreateServiceAsync(HttpClient business, int duration = 60)
        {
            var res = await business.PostJson("/api/my-business/services", new { name = "Saç Kesimi", price = 350, duration });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<BusinessServiceDto>()).Data!.No;
        }

        private static async Task<List<AvailableSlotDto>> GetSlotsAsync(HttpClient client, int businessId, int serviceId, string date)
        {
            var res = await client.GetAsync($"/api/businesses/{businessId}/available-slots?serviceId={serviceId}&date={date}");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<List<AvailableSlotDto>>()).Data!;
        }

        [Fact]
        public async Task Sectors_are_seeded()
        {
            var res = await _factory.CreateClient().GetAsync("/api/sectors");
            var body = await res.ReadEnvelope<List<BusinessSectorDto>>();
            Assert.True(body.Success);
            Assert.Contains(body.Data!, s => s.Name == "Berber");
        }

        [Fact]
        public async Task Login_works_and_rejects_wrong_password_and_duplicate_email()
        {
            var client = _factory.CreateClient();
            var mail = Unique("login");
            var register = new { name = "X", businessSectorId = 2, mail, phoneNumber = "5320000000", authorisedName = "Y", password = "secret123" };
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/auth/register/business", register)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await client.PostJson("/api/auth/register/business", register)).StatusCode);

            var ok = await client.PostJson("/api/auth/login", new { email = mail.ToUpperInvariant(), password = "secret123", role = "Business" });
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
            Assert.False(string.IsNullOrEmpty((await ok.ReadEnvelope<AuthResponse>()).Data!.Token));

            var bad = await client.PostJson("/api/auth/login", new { email = mail, password = "wrong!!", role = "Business" });
            Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
            Assert.False((await bad.ReadEnvelope<object>()).Success);
        }

        [Fact]
        public async Task Validation_errors_use_envelope()
        {
            var res = await _factory.CreateClient().PostJson("/api/auth/register/customer", new { name = "", email = "not-an-email", mobileNo = "", password = "1" });
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            var body = await res.ReadEnvelope<object>();
            Assert.False(body.Success);
            Assert.NotNull(body.Errors);
            Assert.Contains("email", body.Errors!.Keys);
        }

        [Fact]
        public async Task Authorization_is_enforced()
        {
            var anonymous = await _factory.CreateClient().GetAsync("/api/my-business");
            Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

            var customer = await RegisterCustomerAsync();
            Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/my-business")).StatusCode);

            var (business1, _) = await RegisterBusinessAsync();
            var (business2, _) = await RegisterBusinessAsync();
            var serviceId = await CreateServiceAsync(business1);
            var res = await business2.PutJson($"/api/my-business/services/{serviceId}", new { name = "Hack", price = 1, duration = 10 });
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        }

        [Fact]
        public async Task Full_booking_flow_without_employees()
        {
            var (business, businessId) = await RegisterBusinessAsync();
            var serviceId = await CreateServiceAsync(business, duration: 60);
            var customer = await RegisterCustomerAsync();

            // Salı 09:00–18:00, 30 dk aralık, 60 dk hizmet => 09:00 ... 17:00 = 17 saat
            var slots = await GetSlotsAsync(customer, businessId, serviceId, Tuesday);
            Assert.Equal(17, slots.Count);
            Assert.Equal(new TimeOnly(9, 0), slots[0].StartHour);
            Assert.Equal(new TimeOnly(17, 0), slots[^1].StartHour);

            // Pazar kapalı
            Assert.Empty(await GetSlotsAsync(customer, businessId, serviceId, Sunday));

            var create = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "10:00:00", notes = "Kısa kesim" });
            Assert.Equal(HttpStatusCode.OK, create.StatusCode);
            var appointment = (await create.ReadEnvelope<AppointmentDto>()).Data!;
            Assert.Equal("Pending", appointment.Status.ToString());
            Assert.Equal(new TimeOnly(11, 0), appointment.EndHour);
            Assert.Equal(350, appointment.Price);
            Assert.Equal("Saç Kesimi", appointment.ServiceName);

            // 09:30, 10:00, 10:30 artık dolu
            slots = await GetSlotsAsync(customer, businessId, serviceId, Tuesday);
            Assert.Equal(14, slots.Count);
            Assert.DoesNotContain(slots, s => s.StartHour == new TimeOnly(10, 30));

            var conflict = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "10:30:00" });
            Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

            // İşletme randevuyu görür ve onaylar
            var list = await business.GetAsync($"/api/my-business/appointments?from={Tuesday}&to={Tuesday}");
            var appointments = (await list.ReadEnvelope<List<AppointmentDto>>()).Data!;
            Assert.Single(appointments);
            Assert.Equal("Mehmet Demir", appointments[0].CustomerName);

            var approve = await business.PostAsync($"/api/my-business/appointments/{appointment.No}/approve", null);
            Assert.Equal("Approved", (await approve.ReadEnvelope<AppointmentDto>()).Data!.Status.ToString());

            // İşletmenin müşteri listesi
            var customers = (await (await business.GetAsync("/api/my-business/customers")).ReadEnvelope<List<BusinessCustomerDto>>()).Data!;
            Assert.Equal(1, Assert.Single(customers).AppointmentCount);

            // Müşteri iptal eder, saat yeniden açılır
            var cancel = await customer.PostAsync($"/api/appointments/{appointment.No}/cancel", null);
            Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
            Assert.Equal(17, (await GetSlotsAsync(customer, businessId, serviceId, Tuesday)).Count);

            var mine = (await (await customer.GetAsync("/api/appointments")).ReadEnvelope<List<AppointmentDto>>()).Data!;
            Assert.Equal("Cancelled", mine.Single().Status.ToString());

            // İptal edilmiş randevu tekrar onaylanamaz
            var reApprove = await business.PostAsync($"/api/my-business/appointments/{appointment.No}/approve", null);
            Assert.Equal(HttpStatusCode.BadRequest, reApprove.StatusCode);
        }

        [Fact]
        public async Task Employees_increase_capacity_and_are_auto_assigned()
        {
            var (business, businessId) = await RegisterBusinessAsync();
            var serviceId = await CreateServiceAsync(business, duration: 30);
            var otherServiceId = await CreateServiceAsync(business, duration: 30);

            Assert.Equal(HttpStatusCode.OK, (await business.PostJson("/api/my-business/employees", new { firstName = "Ali", lastName = "Kaya", serviceIds = new[] { serviceId } })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await business.PostJson("/api/my-business/employees", new { firstName = "Veli", lastName = "Can", serviceIds = Array.Empty<int>() })).StatusCode);
            // Yalnızca diğer hizmeti veren çalışan bu hizmet için sayılmamalı
            Assert.Equal(HttpStatusCode.OK, (await business.PostJson("/api/my-business/employees", new { firstName = "Zeynep", serviceIds = new[] { otherServiceId } })).StatusCode);

            var customer = await RegisterCustomerAsync();
            var body = new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "14:00:00" };

            var first = (await (await customer.PostJson("/api/appointments", body)).ReadEnvelope<AppointmentDto>()).Data!;
            var second = (await (await customer.PostJson("/api/appointments", body)).ReadEnvelope<AppointmentDto>()).Data!;
            Assert.NotNull(first.EmployeeId);
            Assert.NotNull(second.EmployeeId);
            Assert.NotEqual(first.EmployeeId, second.EmployeeId);

            var third = await customer.PostJson("/api/appointments", body);
            Assert.Equal(HttpStatusCode.Conflict, third.StatusCode);

            var slots = await GetSlotsAsync(customer, businessId, serviceId, Tuesday);
            Assert.DoesNotContain(slots, s => s.StartHour == new TimeOnly(14, 0));
        }

        [Fact]
        public async Task Work_hours_can_be_updated()
        {
            var (business, businessId) = await RegisterBusinessAsync();
            var serviceId = await CreateServiceAsync(business, duration: 60);
            var res = await business.PutJson("/api/my-business/work-hours", new[]
            {
                new { dayOfWeek = "Sunday", startHour = "10:00:00", endHour = "12:00:00", isActive = true }
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var hours = (await res.ReadEnvelope<List<WorkHourDto>>()).Data!;
            Assert.Equal(7, hours.Count);
            Assert.Equal(DayOfWeek.Monday, hours[0].DayOfWeek);

            var slots = await GetSlotsAsync(_factory.CreateClient(), businessId, serviceId, Sunday);
            Assert.Equal(new[] { new TimeOnly(10, 0), new TimeOnly(10, 30), new TimeOnly(11, 0) }, slots.Select(s => s.StartHour));

            var invalid = await business.PutJson("/api/my-business/work-hours", new[]
            {
                new { dayOfWeek = "Monday", startHour = "18:00:00", endHour = "09:00:00", isActive = true }
            });
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }

        [Fact]
        public async Task Public_business_search_and_detail()
        {
            var (business, businessId) = await RegisterBusinessAsync();
            await CreateServiceAsync(business);
            await business.PutJson("/api/my-business/info", new { address = "Bağdat Cad. 1", city = "İstanbul" });

            var client = _factory.CreateClient();
            var search = (await (await client.GetAsync("/api/businesses?search=Saç")).ReadEnvelope<List<BusinessSummaryDto>>()).Data!;
            Assert.Contains(search, b => b.No == businessId && b.MinPrice == 350);

            var detail = (await (await client.GetAsync($"/api/businesses/{businessId}")).ReadEnvelope<BusinessDetailDto>()).Data!;
            Assert.Equal("Kuaför", detail.SectorName);
            Assert.Equal("Bağdat Cad. 1", detail.Info.Address);
            Assert.Single(detail.Services);
            Assert.Equal(7, detail.WorkHours.Count);

            var missing = await client.GetAsync("/api/businesses/999999");
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }
    }
}
