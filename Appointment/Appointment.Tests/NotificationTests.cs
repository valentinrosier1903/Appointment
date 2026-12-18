using System.Net;
using System.Threading.Channels;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>Anlık bildirimler (SignalR ve push), cihaz kaydı ve toplu duyurular.</summary>
    public class NotificationTests : IDisposable
    {
        private const string Tuesday = "2030-01-08";
        private readonly ApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        private sealed record Account(HttpClient Client, int Id, string Token);

        private async Task<Account> ToAccount(HttpResponseMessage res)
        {
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return new(_factory.CreateClient().WithToken(auth.Token), auth.User.Id, auth.Token);
        }

        private async Task<(Account Business, int ServiceId)> BusinessAsync()
        {
            var business = await ToAccount(await _factory.CreateClient().PostJson("/api/auth/register/business", new
            {
                name = "Anlık Kuaför", businessSectorId = 1, mail = $"biz-{Guid.NewGuid():N}@test.com", phoneNumber = "5321112233",
                authorisedName = "Elif Kaya", password = "secret123"
            }));
            var hours = Enum.GetValues<DayOfWeek>().Select(d => new { dayOfWeek = d, startHour = "09:00", endHour = "18:00", isActive = true });
            Assert.Equal(HttpStatusCode.OK, (await business.Client.PutJson("/api/my-business/work-hours", hours)).StatusCode);
            var service = await business.Client.PostJson("/api/my-business/services", new { name = "Saç Kesimi", duration = 30, price = 250m });
            return (business, (await service.ReadEnvelope<BusinessServiceDto>()).Data!.No);
        }

        private async Task<Account> CustomerAsync(string name = "Mehmet Demir") =>
            await ToAccount(await _factory.CreateClient().PostJson("/api/auth/register/customer", new
            {
                name, email = $"cus-{Guid.NewGuid():N}@test.com", mobileNo = "5551112233", password = "secret123"
            }));

        private static async Task<int> BookAsync(Account customer, int businessId, int serviceId, string hour = "10:00")
        {
            var res = await customer.Client.PostJson("/api/appointments", new { businessId, businessServiceId = serviceId, appointmentDate = Tuesday, startHour = hour });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return (await res.ReadEnvelope<AppointmentDto>()).Data!.No;
        }

        /// <summary>Uygulamanın yaptığı gibi anlık kanala bağlanır.</summary>
        private async Task<ChannelReader<NotificationDto>> ListenAsync(string token)
        {
            var received = Channel.CreateUnbounded<NotificationDto>();
            var connection = new HubConnectionBuilder()
                .WithUrl("http://localhost/hubs/notifications", o =>
                {
                    o.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                    o.Transports = HttpTransportType.LongPolling;
                    o.AccessTokenProvider = () => Task.FromResult<string?>(token);
                })
                .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
                .Build();
            connection.On<NotificationDto>("notification", n => received.Writer.TryWrite(n));
            await connection.StartAsync();
            return received.Reader;
        }

        private static async Task<NotificationDto> NextAsync(ChannelReader<NotificationDto> reader)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            return await reader.ReadAsync(timeout.Token);
        }

        private async Task WaitAsync(Func<bool> condition)
        {
            for (var i = 0; i < 100 && !condition(); i++) await Task.Delay(50);
            Assert.True(condition());
        }

        [Fact]
        public async Task Every_appointment_step_reaches_the_other_side_instantly()
        {
            var (business, serviceId) = await BusinessAsync();
            var customer = await CustomerAsync();
            var atBusiness = await ListenAsync(business.Token);
            var atCustomer = await ListenAsync(customer.Token);

            var first = await BookAsync(customer, business.Id, serviceId);
            var requested = await NextAsync(atBusiness);
            Assert.Equal((NotificationType.AppointmentRequested, first, UserRoles.Business), (requested.Type, requested.AppointmentId, requested.Role));
            Assert.Contains("Mehmet Demir, 8 Ocak Salı 10:00 için Saç Kesimi", requested.Body);

            await business.Client.PostAsync($"/api/my-business/appointments/{first}/approve", null);
            var approved = await NextAsync(atCustomer);
            Assert.Equal((NotificationType.AppointmentApproved, "Randevunuz onaylandı", business.Id), (approved.Type, approved.Title, approved.BusinessId));
            Assert.Contains("Anlık Kuaför, 8 Ocak Salı 10:00", approved.Body);

            await business.Client.PostAsync($"/api/my-business/appointments/{first}/cancel", null);
            Assert.Equal("Randevunuz iptal edildi", (await NextAsync(atCustomer)).Title);

            var second = await BookAsync(customer, business.Id, serviceId, "11:00");
            Assert.Equal(second, (await NextAsync(atBusiness)).AppointmentId);
            await business.Client.PostAsync($"/api/my-business/appointments/{second}/cancel", null);
            Assert.Equal("Randevu talebiniz reddedildi", (await NextAsync(atCustomer)).Title);

            var third = await BookAsync(customer, business.Id, serviceId, "12:00");
            await NextAsync(atBusiness);
            await customer.Client.PostAsync($"/api/appointments/{third}/cancel", null);
            Assert.Equal(NotificationType.AppointmentCancelled, (await NextAsync(atBusiness)).Type);

            // Kimse kendi yaptığı işlemin bildirimini almaz.
            await Task.Delay(200);
            Assert.False(atBusiness.TryRead(out _));
            Assert.False(atCustomer.TryRead(out _));
        }

        [Fact]
        public async Task Realtime_channel_requires_login() =>
            await Assert.ThrowsAsync<HttpRequestException>(() => ListenAsync("gecersiz"));

        [Fact]
        public async Task Push_goes_to_the_phone_of_the_last_signed_in_account()
        {
            var (business, serviceId) = await BusinessAsync();
            var customer = await CustomerAsync();
            const string phone = "ExponentPushToken[isletme]";
            Assert.Equal(HttpStatusCode.BadRequest, (await business.Client.PostJson("/api/notifications/devices", new { token = "baska-bir-sey" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await business.Client.PostJson("/api/notifications/devices", new { token = phone, platform = "ios" })).StatusCode);
            await business.Client.PostJson("/api/notifications/devices", new { token = "ExponentPushToken[gone]" });

            await BookAsync(customer, business.Id, serviceId);
            await WaitAsync(() => _factory.Push.Sent.Count == 2);
            Assert.Contains(_factory.Push.Sent, m => m.To == phone && m.Title == "Yeni randevu talebi");

            // Uygulaması silinmiş telefona bir daha gönderilmez.
            await Task.Delay(200);
            _factory.Push.Sent.Clear();
            await BookAsync(customer, business.Id, serviceId, "11:00");
            await WaitAsync(() => !_factory.Push.Sent.IsEmpty);
            Assert.Equal(phone, Assert.Single(_factory.Push.Sent).To);

            // Başkası o telefonun kaydını silemez; aynı telefonda müşteri giriş yaparsa işletmeye gitmez.
            await customer.Client.DeleteAsync($"/api/notifications/devices?token={Uri.EscapeDataString(phone)}");
            using (var scope = _factory.Services.CreateScope())
                Assert.Single(await scope.ServiceProvider.GetRequiredService<Appointment.Service.Interfaces.IPushDeviceService>().GetForAsync(UserRoles.Business, new[] { business.Id }));
            await customer.Client.PostJson("/api/notifications/devices", new { token = phone });
            _factory.Push.Sent.Clear();
            var id = await BookAsync(customer, business.Id, serviceId, "12:00");
            await business.Client.PostAsync($"/api/my-business/appointments/{id}/approve", null);
            await WaitAsync(() => !_factory.Push.Sent.IsEmpty);
            Assert.Equal("Randevunuz onaylandı", Assert.Single(_factory.Push.Sent).Title);

            // Çıkıştan sonra gelmez.
            await customer.Client.DeleteAsync($"/api/notifications/devices?token={Uri.EscapeDataString(phone)}");
            _factory.Push.Sent.Clear();
            await business.Client.PostAsync($"/api/my-business/appointments/{id}/cancel", null);
            await Task.Delay(300);
            Assert.Empty(_factory.Push.Sent);
        }

        [Fact]
        public async Task Owner_in_customer_mode_still_gets_business_notifications()
        {
            var (business, serviceId) = await BusinessAsync();
            var asCustomer = await ToAccount(await business.Client.PostJson("/api/auth/switch-mode", new { role = "Customer" }));
            await asCustomer.Client.PostJson("/api/notifications/devices", new { token = "ExponentPushToken[sahip]" });
            var live = await ListenAsync(asCustomer.Token);

            await BookAsync(await CustomerAsync(), business.Id, serviceId);

            Assert.Equal(UserRoles.Business, (await NextAsync(live)).Role);
            await WaitAsync(() => _factory.Push.Sent.Count == 1);
        }

        [Fact]
        public async Task Announcement_reaches_only_own_customers_who_allow_it()
        {
            var (business, serviceId) = await BusinessAsync();
            var booked = await CustomerAsync("Randevulu");
            var favorite = await CustomerAsync("Favorileyen");
            var muted = await CustomerAsync("Kapatan");
            var stranger = await CustomerAsync("İlgisiz");

            var empty = await business.Client.PostJson("/api/my-business/announcements", new { title = "Deneme", body = "Deneme" });
            Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);

            await BookAsync(booked, business.Id, serviceId);
            await favorite.Client.PutJson($"/api/favorites/{business.Id}", new { });
            await booked.Client.PutJson($"/api/favorites/{business.Id}", new { }); // iki ilişki, tek bildirim
            await BookAsync(muted, business.Id, serviceId, "11:00");
            var preference = await muted.Client.PutJson("/api/customers/me/announcements", new { enabled = false });
            Assert.False((await preference.ReadEnvelope<CustomerDto>()).Data!.AnnouncementsEnabled);

            var live = await ListenAsync(favorite.Token);
            var sent = await business.Client.PostJson("/api/my-business/announcements", new { title = "Yılbaşı indirimi", body = "Bu hafta %20 indirim." });
            Assert.Equal(2, (await sent.ReadEnvelope<AnnouncementDto>()).Data!.RecipientCount);

            var received = await NextAsync(live);
            Assert.Equal((NotificationType.Announcement, "Anlık Kuaför: Yılbaşı indirimi", business.Id), (received.Type, received.Title, received.BusinessId));
            async Task<int> Count(Account a) =>
                (await (await a.Client.GetAsync("/api/notifications")).ReadEnvelope<List<NotificationDto>>()).Data!.Count;
            Assert.Equal((1, 1, 0, 0), (await Count(booked), await Count(favorite), await Count(muted), await Count(stranger)));

            // Günlük sınır: 3
            for (var i = 0; i < 2; i++)
                Assert.Equal(HttpStatusCode.OK, (await business.Client.PostJson("/api/my-business/announcements", new { title = "Tekrar", body = "Tekrar" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.Client.PostJson("/api/my-business/announcements", new { title = "Dördüncü", body = "x" })).StatusCode);
            var overview = (await (await business.Client.GetAsync("/api/my-business/announcements")).ReadEnvelope<AnnouncementOverviewDto>()).Data!;
            Assert.Equal((2, 0, 3), (overview.AudienceCount, overview.RemainingToday, overview.Items.Count));

            _factory.Clock.Advance(TimeSpan.FromHours(25));
            Assert.Equal(HttpStatusCode.OK, (await business.Client.PostJson("/api/my-business/announcements", new { title = "Ertesi gün", body = "x" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await booked.Client.GetAsync("/api/my-business/announcements")).StatusCode);
        }
    }
}
