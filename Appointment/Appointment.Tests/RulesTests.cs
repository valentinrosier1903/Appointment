using System.Net;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>
    /// Şifre sıfırlama, randevu tarih kuralları ve çalışan izin saatleri.
    /// Saat ileri alındığı için her test kendi API'sini (ve veritabanını) kullanır.
    /// Başlangıç: İstanbul saatiyle 7 Ocak 2030 Pazartesi 09:00.
    /// </summary>
    public class RulesTests
    {
        private const string Tuesday = "2030-01-08";

        private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

        private static async Task<(HttpClient Client, int Id, string Mail)> RegisterBusinessAsync(ApiFactory factory)
        {
            var client = factory.CreateClient();
            var mail = Unique("biz");
            var res = await client.PostJson("/api/auth/register/business", new
            {
                name = "Kural Kuaför", businessSectorId = 1, mail, phoneNumber = "5551112233", authorisedName = "Ayşe Yılmaz", password = "secret123"
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return (client.WithToken(auth.Token), auth.User.Id, mail);
        }

        private static async Task<(HttpClient Client, string Mail)> RegisterCustomerAsync(ApiFactory factory)
        {
            var client = factory.CreateClient();
            var mail = Unique("cus");
            var res = await client.PostJson("/api/auth/register/customer", new { name = "Mehmet Demir", email = mail, mobileNo = "5559998877", password = "secret123" });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (client.WithToken((await res.ReadEnvelope<AuthResponse>()).Data!.Token), mail);
        }

        private static async Task<int> CreateServiceAsync(HttpClient business, int duration = 30)
        {
            var res = await business.PostJson("/api/my-business/services", new { name = "Saç Kesimi", price = 350, duration });
            return (await res.ReadEnvelope<BusinessServiceDto>()).Data!.No;
        }

        private static async Task<int> CreateEmployeeAsync(HttpClient business, string firstName)
        {
            var res = await business.PostJson("/api/my-business/employees", new { firstName, serviceIds = Array.Empty<int>() });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<EmployeeDto>()).Data!.No;
        }

        private static async Task<List<TimeOnly>> SlotsAsync(HttpClient client, int businessId, int serviceId, string date, int? employeeId = null)
        {
            var res = await client.GetAsync($"/api/businesses/{businessId}/available-slots?serviceId={serviceId}&date={date}" + (employeeId.HasValue ? $"&employeeId={employeeId}" : ""));
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<List<AvailableSlotDto>>()).Data!.Select(s => s.StartHour).ToList();
        }

        private static async Task<string?> MessageOf(HttpResponseMessage res) => (await res.ReadEnvelope<object>()).Message;

        // ---------- Şifremi unuttum ----------

        [Fact]
        public async Task Forgot_password_sends_code_and_reset_logs_user_in()
        {
            using var factory = new ApiFactory();
            var (_, mail) = await RegisterCustomerAsync(factory);
            var client = factory.CreateClient();

            var forgot = await client.PostJson("/api/auth/forgot-password", new { email = mail.ToUpperInvariant(), role = "Customer" });
            Assert.Equal(HttpStatusCode.OK, forgot.StatusCode);
            var code = factory.Emails.LastCodeFor(mail);
            Assert.Equal(6, code.Length);

            var reset = await client.PostJson("/api/auth/reset-password", new { email = mail, role = "Customer", code, newPassword = "yeniSifre1" });
            Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
            var auth = (await reset.ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(HttpStatusCode.OK, (await factory.CreateClient().WithToken(auth.Token).GetAsync("/api/customers/me")).StatusCode);

            // Eski şifre artık geçersiz, yenisi geçerli; kod ikinci kez kullanılamaz
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostJson("/api/auth/login", new { email = mail, password = "secret123", role = "Customer" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/auth/login", new { email = mail, password = "yeniSifre1", role = "Customer" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostJson("/api/auth/reset-password", new { email = mail, role = "Customer", code, newPassword = "baskaSifre1" })).StatusCode);
        }

        [Fact]
        public async Task Forgot_password_does_not_reveal_unknown_accounts_and_throttles_resends()
        {
            using var factory = new ApiFactory();
            var (_, mail) = await RegisterCustomerAsync(factory);
            var client = factory.CreateClient();

            var unknown = await client.PostJson("/api/auth/forgot-password", new { email = "yok@test.com", role = "Customer" });
            var known = await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Customer" });
            Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
            Assert.Equal(await MessageOf(unknown), await MessageOf(known));
            Assert.Single(factory.Emails.Sent);

            // Aynı e-posta işletme rolünde kayıtlı değil: e-posta gitmez
            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Business" });
            // 60 saniye içinde tekrar istek yeni e-posta üretmez
            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Customer" });
            Assert.Single(factory.Emails.Sent);

            factory.Clock.Advance(TimeSpan.FromMinutes(2));
            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Customer" });
            Assert.Equal(2, factory.Emails.Sent.Count);
        }

        [Fact]
        public async Task Reset_code_expires_and_locks_after_too_many_wrong_attempts()
        {
            using var factory = new ApiFactory();
            var (_, mail) = await RegisterCustomerAsync(factory);
            var client = factory.CreateClient();
            Task<HttpResponseMessage> Reset(string code) =>
                client.PostJson("/api/auth/reset-password", new { email = mail, role = "Customer", code, newPassword = "yeniSifre1" });

            // Süresi dolan kod
            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Customer" });
            var expired = factory.Emails.LastCodeFor(mail);
            factory.Clock.Advance(TimeSpan.FromMinutes(16));
            Assert.Equal(HttpStatusCode.BadRequest, (await Reset(expired)).StatusCode);

            // 5 yanlış denemeden sonra doğru kod da kabul edilmez
            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Customer" });
            var code = factory.Emails.LastCodeFor(mail);
            Assert.NotEqual(expired, code);
            var wrong = code == "000000" ? "111111" : "000000";
            for (var i = 0; i < 5; i++)
                Assert.Equal(HttpStatusCode.BadRequest, (await Reset(wrong)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await Reset(code)).StatusCode);

            // Kısa şifre doğrulamadan geçmez
            var shortPassword = await client.PostJson("/api/auth/reset-password", new { email = mail, role = "Customer", code, newPassword = "123" });
            Assert.Equal(HttpStatusCode.BadRequest, shortPassword.StatusCode);
        }

        [Fact]
        public async Task Business_reset_also_updates_linked_customer_profile()
        {
            using var factory = new ApiFactory();
            var (business, _, mail) = await RegisterBusinessAsync(factory);
            Assert.Equal(HttpStatusCode.OK, (await business.PostAsync("/api/auth/switch-role", null)).StatusCode); // müşteri profili oluşur
            var client = factory.CreateClient();

            await client.PostJson("/api/auth/forgot-password", new { email = mail, role = "Business" });
            var reset = await client.PostJson("/api/auth/reset-password", new { email = mail, role = "Business", code = factory.Emails.LastCodeFor(mail), newPassword = "yeniSifre1" });
            Assert.Equal("Business", (await reset.ReadEnvelope<AuthResponse>()).Data!.User.Role);

            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/auth/login", new { email = mail, password = "yeniSifre1", role = "Business" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.PostJson("/api/auth/login", new { email = mail, password = "yeniSifre1", role = "Customer" })).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostJson("/api/auth/login", new { email = mail, password = "secret123", role = "Customer" })).StatusCode);
        }

        // ---------- Randevu tarih kuralları ----------

        [Fact]
        public async Task Booking_rejects_past_and_too_far_dates_with_clear_messages()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business);
            var (customer, _) = await RegisterCustomerAsync(factory);
            Task<HttpResponseMessage> Book(string date, string hour) =>
                customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = date, startHour = hour });

            var past = await Book("2030-01-04", "10:00");
            Assert.Equal(HttpStatusCode.BadRequest, past.StatusCode);
            Assert.Contains("Geçmiş", await MessageOf(past));

            // Bugün (Pazartesi 09:00) geçmiş saat
            var earlierToday = await Book("2030-01-07", "09:00");
            Assert.Equal(HttpStatusCode.BadRequest, earlierToday.StatusCode);

            // 90 gün sınırı: 7 Nisan 2030 son gün, 8 Nisan fazla
            var tooFar = await Book("2030-04-08", "10:00");
            Assert.Equal(HttpStatusCode.BadRequest, tooFar.StatusCode);
            Assert.Contains("90 gün", await MessageOf(tooFar));
            Assert.Empty(await SlotsAsync(customer, businessId, serviceId, "2030-04-08"));
            Assert.Empty(await SlotsAsync(customer, businessId, serviceId, "2035-01-01"));

            Assert.NotEmpty(await SlotsAsync(customer, businessId, serviceId, "2030-04-06")); // Cumartesi, sınırın içinde
            Assert.Equal(HttpStatusCode.OK, (await Book("2030-04-06", "10:00")).StatusCode);
        }

        [Fact]
        public async Task Hours_accept_short_format_and_bad_values_get_a_readable_error()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business);
            var (customer, _) = await RegisterCustomerAsync(factory);

            // "10:00" (saniyesiz) kabul edilir, yanıt "10:00:00" biçimindedir
            var ok = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "10:00" });
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
            Assert.Contains("\"startHour\":\"10:00:00\"", await ok.Content.ReadAsStringAsync());

            var bad = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "saat on" });
            Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
            var body = await bad.ReadEnvelope<object>();
            Assert.Equal("'startHour' alanının biçimi geçersiz.", body.Message);
            Assert.Equal(new[] { "startHour" }, body.Errors!.Keys);
        }

        [Fact]
        public async Task Appointment_cannot_be_completed_before_it_starts()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business);
            var (customer, _) = await RegisterCustomerAsync(factory);

            var create = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "10:00:00" });
            var id = (await create.ReadEnvelope<AppointmentDto>()).Data!.No;
            Assert.Equal(HttpStatusCode.OK, (await business.PostAsync($"/api/my-business/appointments/{id}/approve", null)).StatusCode);

            var early = await business.PostAsync($"/api/my-business/appointments/{id}/complete", null);
            Assert.Equal(HttpStatusCode.BadRequest, early.StatusCode);
            Assert.Contains("saati gelmeden", await MessageOf(early));

            // Salı 10:05
            factory.Clock.Advance(TimeSpan.FromHours(25) + TimeSpan.FromMinutes(5));
            var done = await business.PostAsync($"/api/my-business/appointments/{id}/complete", null);
            Assert.Equal(HttpStatusCode.OK, done.StatusCode);
            Assert.Equal("Completed", (await done.ReadEnvelope<AppointmentDto>()).Data!.Status.ToString());
        }

        // ---------- İptal bildirimi ----------

        [Fact]
        public async Task Customer_cancellation_notifies_the_business()
        {
            using var factory = new ApiFactory();
            var (business, businessId, mail) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business);
            var (customer, _) = await RegisterCustomerAsync(factory);
            async Task<int> Unread(HttpClient c) => (await (await c.GetAsync("/api/notifications/unread-count")).ReadEnvelope<int>()).Data;

            var create = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "10:00" });
            var id = (await create.ReadEnvelope<AppointmentDto>()).Data!.No;
            Assert.Equal(1, await Unread(business)); // yeni randevu talebi
            await business.PostAsync("/api/notifications/read-all", null);

            Assert.Equal(HttpStatusCode.OK, (await customer.PostAsync($"/api/appointments/{id}/cancel", null)).StatusCode);

            Assert.Equal(1, await Unread(business));
            Assert.Equal(0, await Unread(customer)); // bildirim yalnızca işletmeye gider
            var list = (await (await business.GetAsync("/api/notifications")).ReadEnvelope<List<NotificationDto>>()).Data!;
            var notification = list[0];
            Assert.Equal("Randevu iptal edildi", notification.Title);
            Assert.Contains("Mehmet Demir", notification.Body);
            Assert.Contains("8 Ocak Salı 10:00", notification.Body);
            Assert.Equal(id, notification.AppointmentId);
            Assert.False(notification.IsRead);

            // İşletmeye e-posta da gider
            Assert.Contains(factory.Emails.Sent, m => m.To == mail && m.Body.Contains("Mehmet Demir"));

            Assert.Equal(HttpStatusCode.OK, (await business.PostAsync("/api/notifications/read-all", null)).StatusCode);
            Assert.Equal(0, await Unread(business));

            // İşletmenin kendi iptali bildirim üretmez
            var second = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "11:00" });
            var secondId = (await second.ReadEnvelope<AppointmentDto>()).Data!.No;
            await business.PostAsync("/api/notifications/read-all", null);
            await business.PostAsync($"/api/my-business/appointments/{secondId}/cancel", null);
            Assert.Equal(0, await Unread(business));
            Assert.Equal(1, await Unread(customer));

            Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/notifications")).StatusCode);
        }

        // ---------- Gelir, gider, komisyon ----------

        [Fact]
        public async Task Finance_summary_totals_income_expenses_and_commission()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var (otherBusiness, _, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business); // 350 ₺
            var employee = await business.PostJson("/api/my-business/employees", new { firstName = "Ali", commissionRate = 40, serviceIds = Array.Empty<int>() });
            var ali = (await employee.ReadEnvelope<EmployeeDto>()).Data!;
            Assert.Equal(40, ali.CommissionRate);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/my-business/employees", new { firstName = "X", commissionRate = 140 })).StatusCode);
            var (customer, _) = await RegisterCustomerAsync(factory);

            async Task<int> Book(string hour)
            {
                var res = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = hour });
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
                return (await res.ReadEnvelope<AppointmentDto>()).Data!.No;
            }
            async Task<FinanceSummaryDto> Summary(string query = "") =>
                (await (await business.GetAsync("/api/my-business/finance/summary" + query)).ReadEnvelope<FinanceSummaryDto>()).Data!;

            var done = await Book("10:00");
            var doneLater = await Book("11:00");
            var waiting = await Book("16:00");
            var cancelled = await Book("17:00");
            await customer.PostAsync($"/api/appointments/{cancelled}/cancel", null);

            // Henüz hiçbiri tamamlanmadı: gelir yok, 3 randevu bekleniyor
            var before = await Summary();
            Assert.Equal(new DateOnly(2030, 1, 1), before.From);
            Assert.Equal(new DateOnly(2030, 1, 31), before.To);
            Assert.Equal(0, before.Income);
            Assert.Equal(1050, before.ExpectedIncome);
            Assert.Equal(3, before.ExpectedCount);

            // Salı 12:00: ilk ikisi tamamlanır. İkincisinden önce oran değişir; ilk randevunun komisyonu etkilenmez.
            factory.Clock.Advance(TimeSpan.FromHours(27));
            Assert.Equal(HttpStatusCode.OK, (await business.PostAsync($"/api/my-business/appointments/{done}/complete", null)).StatusCode);
            await business.PutJson($"/api/my-business/employees/{ali.No}", new { firstName = "Ali", commissionRate = 50, serviceIds = Array.Empty<int>() });
            Assert.Equal(HttpStatusCode.OK, (await business.PostAsync($"/api/my-business/appointments/{doneLater}/complete", null)).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await business.PostJson("/api/my-business/finance/expenses", new { date = Tuesday, amount = 100.5, category = "Malzeme", description = "Boya" })).StatusCode);
            var rent = await business.PostJson("/api/my-business/finance/expenses", new { date = "2030-01-02", amount = 60, category = "Kira" });
            var rentId = (await rent.ReadEnvelope<ExpenseDto>()).Data!.No;
            // Dönem dışı gider özete girmez
            await business.PostJson("/api/my-business/finance/expenses", new { date = "2030-02-01", amount = 999, category = "Kira" });

            var summary = await Summary();
            Assert.Equal(700, summary.Income);
            Assert.Equal(2, summary.CompletedCount);
            Assert.Equal(350, summary.ExpectedIncome);
            Assert.Equal(160.5m, summary.Expenses);
            Assert.Equal(315, summary.Commissions); // 350×%40 + 350×%50
            Assert.Equal(224.5m, summary.Net);      // 700 − 160,5 − 315
            var earning = Assert.Single(summary.Employees);
            Assert.Equal(ali.No, earning.EmployeeId);
            Assert.Equal(2, earning.CompletedCount);
            Assert.Equal(315, earning.Commission);

            // Tarih aralığı: yalnızca 2 Ocak
            var oneDay = await Summary("?from=2030-01-02&to=2030-01-02");
            Assert.Equal(0, oneDay.Income);
            Assert.Equal(60, oneDay.Expenses);
            Assert.Equal(-60, oneDay.Net);

            // Gider listesi, doğrulama ve silme
            var expenses = (await (await business.GetAsync("/api/my-business/finance/expenses")).ReadEnvelope<List<ExpenseDto>>()).Data!;
            Assert.Equal(new[] { "Malzeme", "Kira" }, expenses.Select(e => e.Category));
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/my-business/finance/expenses", new { date = Tuesday, amount = 0, category = "Kira" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/my-business/finance/expenses", new { date = Tuesday, amount = 10, category = "" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await otherBusiness.DeleteAsync($"/api/my-business/finance/expenses/{rentId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/finance/expenses/{rentId}")).StatusCode);
            Assert.Equal(100.5m, (await Summary()).Expenses);

            // Başka işletme bu verileri görmez; müşteri erişemez
            Assert.Equal(0, (await (await otherBusiness.GetAsync("/api/my-business/finance/summary")).ReadEnvelope<FinanceSummaryDto>()).Data!.Income);
            Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/my-business/finance/summary")).StatusCode);
            _ = waiting;
        }

        // ---------- Çalışan izin saatleri ----------

        [Fact]
        public async Task Time_off_blocks_only_that_employee_for_that_range()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business, duration: 30);
            var ali = await CreateEmployeeAsync(business, "Ali");
            var veli = await CreateEmployeeAsync(business, "Veli");
            var (customer, _) = await RegisterCustomerAsync(factory);

            var add = await business.PostJson($"/api/my-business/employees/{ali}/time-offs", new { date = Tuesday, startHour = "13:00", endHour = "15:00", note = "Banka" });
            Assert.Equal(HttpStatusCode.OK, add.StatusCode);
            var timeOff = (await add.ReadEnvelope<EmployeeTimeOffDto>()).Data!;
            Assert.Equal("Banka", timeOff.Note);

            // Ali 13:00–15:00 arası yok; 12:30 (13:00'te biter) ve 15:00 açık
            var aliSlots = await SlotsAsync(customer, businessId, serviceId, Tuesday, ali);
            Assert.Contains(new TimeOnly(12, 30), aliSlots);
            Assert.DoesNotContain(new TimeOnly(13, 0), aliSlots);
            Assert.DoesNotContain(new TimeOnly(14, 30), aliSlots);
            Assert.Contains(new TimeOnly(15, 0), aliSlots);
            // Başka gün etkilenmez
            Assert.Contains(new TimeOnly(13, 0), await SlotsAsync(customer, businessId, serviceId, "2030-01-09", ali));

            // Veli çalıştığı için "fark etmez" seçiminde saat açık kalır ve randevu Veli'ye atanır
            Assert.Contains(new TimeOnly(13, 0), await SlotsAsync(customer, businessId, serviceId, Tuesday));
            var body = new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = "13:00" };
            var first = (await (await customer.PostJson("/api/appointments", body)).ReadEnvelope<AppointmentDto>()).Data!;
            Assert.Equal(veli, first.EmployeeId);
            // İkinci randevu için kimse kalmadı
            Assert.Equal(HttpStatusCode.Conflict, (await customer.PostJson("/api/appointments", body)).StatusCode);
            // Ali özellikle istenirse de alınamaz
            var direct = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, employeeId = ali, appointmentDate = Tuesday, startHour = "14:00" });
            Assert.Equal(HttpStatusCode.Conflict, direct.StatusCode);

            // Listeleme ve silme: silinince saat yeniden açılır
            var list = (await (await business.GetAsync($"/api/my-business/employees/{ali}/time-offs")).ReadEnvelope<List<EmployeeTimeOffDto>>()).Data!;
            Assert.Equal(timeOff.No, list.Single().No);
            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/employees/{ali}/time-offs/{timeOff.No}")).StatusCode);
            Assert.Contains(new TimeOnly(14, 0), await SlotsAsync(customer, businessId, serviceId, Tuesday, ali));
        }

        [Fact]
        public async Task Time_off_is_validated()
        {
            using var factory = new ApiFactory();
            var (business, businessId, _) = await RegisterBusinessAsync(factory);
            var (otherBusiness, _, _) = await RegisterBusinessAsync(factory);
            var serviceId = await CreateServiceAsync(business, duration: 30);
            var ali = await CreateEmployeeAsync(business, "Ali");
            var (customer, _) = await RegisterCustomerAsync(factory);
            Task<HttpResponseMessage> Add(string date, string start, string end) =>
                business.PostJson($"/api/my-business/employees/{ali}/time-offs", new { date, startHour = start, endHour = end });

            Assert.Equal(HttpStatusCode.BadRequest, (await Add(Tuesday, "15:00", "13:00")).StatusCode);   // ters aralık
            Assert.Equal(HttpStatusCode.BadRequest, (await Add("2030-01-04", "13:00", "15:00")).StatusCode); // geçmiş
            Assert.Equal(HttpStatusCode.Forbidden, (await otherBusiness.PostJson($"/api/my-business/employees/{ali}/time-offs", new { date = Tuesday, startHour = "13:00", endHour = "15:00" })).StatusCode);

            // Mevcut randevuyla çakışan izin eklenemez
            var booked = await customer.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, employeeId = ali, appointmentDate = Tuesday, startHour = "11:00" });
            Assert.Equal(HttpStatusCode.OK, booked.StatusCode);
            var clash = await Add(Tuesday, "10:30", "11:30");
            Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);
            Assert.Contains("1 randevu", await MessageOf(clash));

            // Bitişik aralık çakışma sayılmaz; üst üste binen ikinci izin reddedilir
            Assert.Equal(HttpStatusCode.OK, (await Add(Tuesday, "11:30", "12:30")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await Add(Tuesday, "12:30", "13:00")).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await Add(Tuesday, "12:00", "14:00")).StatusCode);

            Assert.Equal(HttpStatusCode.NotFound, (await business.DeleteAsync($"/api/my-business/employees/{ali}/time-offs/999999")).StatusCode);
        }
    }
}
