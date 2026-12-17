using System.Net;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>İşletmenin müşteri defteri, il/ilçe listesi ve işletme sayfası paylaşımı.</summary>
    public class CustomerLocationShareTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public CustomerLocationShareTests(ApiFactory factory)
        {
            _factory = factory;
        }

        private async Task<(HttpClient Client, int Id)> RegisterBusinessAsync(string name = "Defter Kuaför", string? city = null)
        {
            var client = _factory.CreateClient();
            var res = await client.PostJson("/api/auth/register/business", new
            {
                name, businessSectorId = 1, mail = $"biz-{Guid.NewGuid():N}@test.com", phoneNumber = "5321112233",
                authorisedName = "Elif Kaya", password = "secret123", city
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return (client.WithToken(auth.Token), auth.User.Id);
        }

        private static async Task<List<BusinessCustomerDto>> ListAsync(HttpClient client) =>
            (await (await client.GetAsync("/api/my-business/customers")).ReadEnvelope<List<BusinessCustomerDto>>()).Data!;

        [Fact]
        public async Task Customer_can_be_added_updated_and_deleted_only_by_its_business()
        {
            var (business, _) = await RegisterBusinessAsync();
            var (other, _) = await RegisterBusinessAsync();

            var res = await business.PostJson("/api/my-business/customers", new { name = " Ayşe Yılmaz ", mobileNo = "05321234567", notes = "Boya alerjisi" });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var added = (await res.ReadEnvelope<BusinessCustomerDto>()).Data!;
            Assert.Equal(("Ayşe Yılmaz", "+90", "5321234567"), (added.Name, added.PhoneCountryCode, added.MobileNo));

            Assert.Equal(HttpStatusCode.Conflict, (await business.PostJson("/api/my-business/customers", new { name = "Aynı numara", mobileNo = "5321234567" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/my-business/customers", new { name = "Eksik", mobileNo = "12" })).StatusCode);

            // Başka işletme kaydı görmez, değiştiremez; aynı kişiyi kendi defterine ekleyebilir.
            Assert.Empty(await ListAsync(other));
            Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync($"/api/my-business/customers/{added.RecordNo}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await other.PostJson("/api/my-business/customers", new { name = "Ayşe", mobileNo = "5321234567" })).StatusCode);

            var update = await business.PutJson($"/api/my-business/customers/{added.RecordNo}", new { name = "Ayşe Demir", mobileNo = "5321234567" });
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.Equal("Ayşe Demir", Assert.Single(await ListAsync(business)).Name);

            Assert.Equal(HttpStatusCode.OK, (await business.DeleteAsync($"/api/my-business/customers/{added.RecordNo}")).StatusCode);
            Assert.Empty(await ListAsync(business));
        }

        [Fact]
        public async Task Contacts_import_skips_registered_and_invalid_numbers()
        {
            var (business, _) = await RegisterBusinessAsync();
            await business.PostJson("/api/my-business/customers", new { name = "Kayıtlı", mobileNo = "5320000001" });

            var res = await business.PostJson("/api/my-business/customers/import", new
            {
                customers = new object[]
                {
                    new { name = "Çiğdem", phoneCountryCode = "+90", mobileNo = "5320000002" },
                    new { name = "Hans", phoneCountryCode = "+49", mobileNo = "15112345678" },
                    new { name = "Kayıtlı", phoneCountryCode = "+90", mobileNo = "0532 000 00 01" },
                    new { name = "Çiğdem iş", phoneCountryCode = "+90", mobileNo = "5320000002" },
                    new { name = "Kısa", phoneCountryCode = "+90", mobileNo = "155" },
                    new { name = "", phoneCountryCode = "+90", mobileNo = "5320000003" }
                }
            });
            var result = (await res.ReadEnvelope<ImportCustomersResult>()).Data!;
            Assert.Equal((2, 2, 2), (result.Added, result.AlreadyRegistered, result.Invalid));
            Assert.Equal(new[] { "Çiğdem", "Hans", "Kayıtlı" }, (await ListAsync(business)).Select(c => c.Name));

            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/my-business/customers/import", new { customers = Array.Empty<object>() })).StatusCode);
        }

        [Fact]
        public async Task Added_customer_and_app_user_with_same_phone_are_one_row()
        {
            var (business, businessId) = await RegisterBusinessAsync();
            var service = (await (await business.PostJson("/api/my-business/services", new { name = "Kesim", price = 100, duration = 30 })).ReadEnvelope<BusinessServiceDto>()).Data!;
            await business.PostJson("/api/my-business/customers", new { name = "Mehmet Abi", mobileNo = "5449998877" });

            var customer = _factory.CreateClient();
            var register = await customer.PostJson("/api/auth/register/customer", new
            {
                name = "Mehmet Demir", email = $"c-{Guid.NewGuid():N}@test.com", mobileNo = "5449998877", password = "secret123"
            });
            customer.WithToken((await register.ReadEnvelope<AuthResponse>()).Data!.Token);
            var booking = await customer.PostJson("/api/appointments", new
            {
                businessId, businessServiceId = service.No, appointmentDate = "2030-01-08", startHour = "10:00:00"
            });
            Assert.Equal(HttpStatusCode.OK, booking.StatusCode);

            var row = Assert.Single(await ListAsync(business));
            Assert.Equal(("Mehmet Abi", 1), (row.Name, row.AppointmentCount));
            Assert.NotNull(row.RecordNo);
            Assert.NotNull(row.CustomerNo);
        }

        [Fact]
        public async Task Cities_and_districts_are_listed_and_validated()
        {
            var cities = (await (await _factory.CreateClient().GetAsync("/api/locations/cities")).ReadEnvelope<List<CityDto>>()).Data!;
            Assert.Equal(81, cities.Count);
            Assert.Equal(973, cities.Sum(c => c.Districts.Count));
            Assert.Contains("Kadıköy", cities.Single(c => c.Name == "İstanbul").Districts);

            var (business, _) = await RegisterBusinessAsync(city: "Hakkari");
            var saved = await business.PutJson("/api/my-business/info", new { city = "ISTANBUL", region = "kadıköy" });
            var info = (await saved.ReadEnvelope<BusinessInfoDto>()).Data!;
            Assert.Equal(("İstanbul", "Kadıköy"), (info.City, info.Region));

            Assert.Equal(HttpStatusCode.BadRequest, (await business.PutJson("/api/my-business/info", new { city = "İzmir", region = "Kadıköy" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PutJson("/api/my-business/info", new { city = "Atlantis" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PutJson("/api/my-business/info", new { region = "Kadıköy" })).StatusCode);
        }

        [Fact]
        public async Task Business_page_link_opens_a_safe_landing_page()
        {
            var (_, id) = await RegisterBusinessAsync("Makas <script>alert(1)</script>");
            var client = _factory.CreateClient();

            var share = (await (await client.GetAsync($"/api/businesses/{id}/share")).ReadEnvelope<BusinessShareDto>()).Data!;
            Assert.Equal($"http://localhost/i/{id}", share.Url);

            var page = await client.GetAsync(share.Url);
            var html = await page.Content.ReadAsStringAsync();
            Assert.Equal("text/html", page.Content.Headers.ContentType!.MediaType);
            Assert.Contains($"href=\"randevu://i/{id}\"", html);
            Assert.Contains("Makas &lt;script&gt;", html);
            Assert.DoesNotContain("<script>alert", html);

            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/i/999999")).StatusCode);
            // Mağaza kimlikleri girilmeden doğrulama dosyaları yayınlanmaz.
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/.well-known/assetlinks.json")).StatusCode);
        }
    }
}
