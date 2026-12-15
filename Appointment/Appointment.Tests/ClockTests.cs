using System.Net;
using System.Net.Http.Json;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>Saati ileri aldığı için kendi API örneğini kullanır.</summary>
    public class ClockTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public ClockTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Past_slots_are_hidden_for_today()
        {
            var client = _factory.CreateClient();
            var register = await client.PostJson("/api/auth/register/business", new
            {
                name = "Saat Testi", businessSectorId = 2, mail = $"clock-{Guid.NewGuid():N}@test.com",
                phoneNumber = "5320000000", authorisedName = "Y", password = "secret123"
            });
            var auth = (await register.ReadEnvelope<AuthResponse>()).Data!;
            client.WithToken(auth.Token);
            var service = (await (await client.PostJson("/api/my-business/services", new { name = "Tıraş", price = 200, duration = 60 }))
                .ReadEnvelope<BusinessServiceDto>()).Data!;

            _factory.Clock.SetUtcNow(new DateTimeOffset(2030, 1, 7, 12, 10, 0, TimeSpan.Zero)); // İstanbul 15:10

            async Task<List<AvailableSlotDto>> Slots(string date)
            {
                var res = await client.GetAsync($"/api/businesses/{auth.User.Id}/available-slots?serviceId={service.No}&date={date}");
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
                return (await res.ReadEnvelope<List<AvailableSlotDto>>()).Data!;
            }

            var today = await Slots("2030-01-07");
            Assert.Equal(new TimeOnly(15, 30), today.First().StartHour);
            Assert.Empty(await Slots("2030-01-06"));
        }
    }
}
