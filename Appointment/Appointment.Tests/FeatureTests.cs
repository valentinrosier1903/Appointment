using System.Net;
using Appointment.Service.DTOs;
using Xunit;

namespace Appointment.Tests
{
    /// <summary>Favoriler, harita/mesafe araması, rol değiştirme ve sosyal giriş uçları.</summary>
    public class FeatureTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public FeatureTests(ApiFactory factory)
        {
            _factory = factory;
        }

        private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

        private async Task<(HttpClient Client, AuthResponse Auth, string Mail)> RegisterBusinessAsync(string name)
        {
            var client = _factory.CreateClient();
            var mail = Unique("biz");
            var res = await client.PostJson("/api/auth/register/business", new
            {
                name, businessSectorId = 1, mail, phoneCountryCode = "+90", phoneNumber = "5321112233",
                authorisedName = "Elif Kaya", password = "secret123"
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var auth = (await res.ReadEnvelope<AuthResponse>()).Data!;
            return (client.WithToken(auth.Token), auth, mail);
        }

        private async Task<HttpClient> RegisterCustomerAsync()
        {
            var client = _factory.CreateClient();
            var res = await client.PostJson("/api/auth/register/customer", new
            {
                name = "Mehmet Demir", email = Unique("cus"), phoneCountryCode = "+49", mobileNo = "15112345678", password = "secret123"
            });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            return client.WithToken((await res.ReadEnvelope<AuthResponse>()).Data!.Token);
        }

        [Fact]
        public async Task Phone_country_code_is_stored_and_phone_is_validated()
        {
            var customer = await RegisterCustomerAsync();
            var me = (await (await customer.GetAsync("/api/customers/me")).ReadEnvelope<CustomerDto>()).Data!;
            Assert.Equal("+49", me.PhoneCountryCode);
            Assert.Equal("15112345678", me.MobileNo);

            var invalid = await _factory.CreateClient().PostJson("/api/auth/register/customer", new
            {
                name = "X", email = Unique("bad"), phoneCountryCode = "+90", mobileNo = "532 abc", password = "secret123"
            });
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }

        [Fact]
        public async Task Favorites_can_be_added_listed_and_removed()
        {
            var (_, business, _) = await RegisterBusinessAsync("Favori Kuaför");
            var customer = await RegisterCustomerAsync();
            var id = business.User.Id;

            Assert.Empty((await (await customer.GetAsync("/api/favorites")).ReadEnvelope<List<BusinessSummaryDto>>()).Data!);

            Assert.Equal(HttpStatusCode.OK, (await customer.PutAsync($"/api/favorites/{id}", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await customer.PutAsync($"/api/favorites/{id}", null)).StatusCode); // tekrar eklemek hata değil

            var favorites = (await (await customer.GetAsync("/api/favorites")).ReadEnvelope<List<BusinessSummaryDto>>()).Data!;
            Assert.Single(favorites);
            Assert.True(favorites[0].IsFavorite);

            // Arama ve detayda da işaretli gelir; token'sız istekte gelmez
            var detail = (await (await customer.GetAsync($"/api/businesses/{id}")).ReadEnvelope<BusinessDetailDto>()).Data!;
            Assert.True(detail.IsFavorite);
            var search = (await (await customer.GetAsync("/api/businesses?search=Favori")).ReadEnvelope<List<BusinessSummaryDto>>()).Data!;
            Assert.True(search.Single(b => b.No == id).IsFavorite);
            var anonymous = (await (await _factory.CreateClient().GetAsync($"/api/businesses/{id}")).ReadEnvelope<BusinessDetailDto>()).Data!;
            Assert.False(anonymous.IsFavorite);

            Assert.Equal(HttpStatusCode.OK, (await customer.DeleteAsync($"/api/favorites/{id}")).StatusCode);
            Assert.Empty((await (await customer.GetAsync("/api/favorites")).ReadEnvelope<List<BusinessSummaryDto>>()).Data!);

            Assert.Equal(HttpStatusCode.NotFound, (await customer.PutAsync("/api/favorites/999999", null)).StatusCode);
        }

        [Fact]
        public async Task Nearby_search_filters_by_radius_and_sorts_by_distance()
        {
            // Kadıköy, Beşiktaş (~6 km), Ankara (~350 km) ve konumsuz bir işletme
            var (kadikoy, kadikoyAuth, _) = await RegisterBusinessAsync("Geo Kadıköy");
            var (besiktas, besiktasAuth, _) = await RegisterBusinessAsync("Geo Beşiktaş");
            var (ankara, ankaraAuth, _) = await RegisterBusinessAsync("Geo Ankara");
            var (_, noLocationAuth, _) = await RegisterBusinessAsync("Geo Konumsuz");
            await kadikoy.PutJson("/api/my-business/info", new { city = "İstanbul", latitude = 40.9909, longitude = 29.0303 });
            await besiktas.PutJson("/api/my-business/info", new { city = "İstanbul", latitude = 41.0422, longitude = 29.0083 });
            await ankara.PutJson("/api/my-business/info", new { city = "Ankara", latitude = 39.9208, longitude = 32.8541 });

            var client = _factory.CreateClient();
            // Kullanıcı Kadıköy'de, 10 km yarıçap
            var nearby = (await (await client.GetAsync("/api/businesses?search=Geo&latitude=40.99&longitude=29.03&radiusKm=10"))
                .ReadEnvelope<List<BusinessSummaryDto>>()).Data!;
            Assert.Equal(new[] { kadikoyAuth.User.Id, besiktasAuth.User.Id }, nearby.Select(b => b.No));
            Assert.True(nearby[0].DistanceKm < 1);
            Assert.InRange(nearby[1].DistanceKm!.Value, 5, 7);

            // Yarıçap yoksa hepsi gelir, mesafeye göre sıralı, konumsuz en sonda
            var all = (await (await client.GetAsync("/api/businesses?search=Geo&latitude=40.99&longitude=29.03"))
                .ReadEnvelope<List<BusinessSummaryDto>>()).Data!;
            Assert.Equal(new[] { kadikoyAuth.User.Id, besiktasAuth.User.Id, ankaraAuth.User.Id, noLocationAuth.User.Id }, all.Select(b => b.No));
            Assert.Null(all[3].DistanceKm);
            Assert.InRange(all[2].DistanceKm!.Value, 330, 370);

            var invalid = await kadikoy.PutJson("/api/my-business/info", new { latitude = 123.0, longitude = 29.0 });
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }

        [Fact]
        public async Task Business_can_switch_to_customer_mode_and_back()
        {
            var (business, auth, mail) = await RegisterBusinessAsync("Geçiş Kuaför");
            var (_, other, _) = await RegisterBusinessAsync("Diğer Kuaför");
            Assert.True(auth.User.CanSwitchRole);

            // İşletme → müşteri
            var toCustomer = await business.PostAsync("/api/auth/switch-role", null);
            Assert.Equal(HttpStatusCode.OK, toCustomer.StatusCode);
            var customerAuth = (await toCustomer.ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal("Customer", customerAuth.User.Role);
            Assert.Equal("Elif Kaya", customerAuth.User.Name);
            Assert.True(customerAuth.User.CanSwitchRole);

            // Müşteri modunda başka işletmeyi favoriye ekleyebilir; işletme paneline erişemez
            var asCustomer = _factory.CreateClient().WithToken(customerAuth.Token);
            Assert.Equal(HttpStatusCode.OK, (await asCustomer.PutAsync($"/api/favorites/{other.User.Id}", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await asCustomer.GetAsync("/api/my-business")).StatusCode);
            var me = (await (await asCustomer.GetAsync("/api/customers/me")).ReadEnvelope<CustomerDto>()).Data!;
            Assert.Equal(auth.User.Id, me.LinkedBusinessId);

            // İkinci geçiş aynı profili kullanır
            var again = (await (await business.PostAsync("/api/auth/switch-role", null)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(customerAuth.User.Id, again.User.Id);

            // Müşteri → işletme
            var back = (await (await asCustomer.PostAsync("/api/auth/switch-role", null)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal("Business", back.User.Role);
            Assert.Equal(auth.User.Id, back.User.Id);

            // Aynı e-posta ve şifreyle müşteri olarak da giriş yapılabilir
            var login = await _factory.CreateClient().PostJson("/api/auth/login", new { email = mail, password = "secret123", role = "Customer" });
            Assert.Equal(HttpStatusCode.OK, login.StatusCode);

            // Normal müşteri rol değiştiremez
            var plain = await RegisterCustomerAsync();
            Assert.Equal(HttpStatusCode.BadRequest, (await plain.PostAsync("/api/auth/switch-role", null)).StatusCode);
        }

        [Fact]
        public async Task Business_links_existing_customer_account_with_its_password()
        {
            var (business, auth, mail) = await RegisterBusinessAsync("Bağlantı Kuaför");
            var register = await _factory.CreateClient().PostJson("/api/auth/register/customer", new
            {
                name = "Elif K.", email = mail, phoneCountryCode = "+90", mobileNo = "5321112233", password = "musteri123"
            });
            var customerAuth = (await register.ReadEnvelope<AuthResponse>()).Data!;
            var customer = _factory.CreateClient().WithToken(customerAuth.Token);
            Assert.False(customerAuth.User.CanSwitchRole);

            // Ayrı hesap varken geçiş olmaz; müşteri hesabının şifresi olmadan bağlanamaz
            Assert.Equal(HttpStatusCode.Conflict, (await business.PostAsync("/api/auth/switch-role", null)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await business.PostJson("/api/auth/link-customer", new { password = "secret123" })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostAsync("/api/auth/switch-role", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostJson("/api/auth/link-customer", new { password = "musteri123" })).StatusCode);

            var linked = (await (await business.PostJson("/api/auth/link-customer", new { password = "musteri123" })).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(customerAuth.User.Id, linked.User.Id);
            Assert.True(linked.User.CanSwitchRole);

            // Artık iki yönde de şifresiz geçilir
            var toCustomer = (await (await business.PostAsync("/api/auth/switch-role", null)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(customerAuth.User.Id, toCustomer.User.Id);
            var back = (await (await customer.PostAsync("/api/auth/switch-role", null)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(auth.User.Id, back.User.Id);
            Assert.Equal(HttpStatusCode.Conflict, (await business.PostJson("/api/auth/link-customer", new { password = "musteri123" })).StatusCode);
        }

        private Task<HttpResponseMessage> External(string provider, string token, string role = "Customer") =>
            _factory.CreateClient().PostJson("/api/auth/external", new { provider, token, role });

        [Fact]
        public async Task External_providers_are_google_and_facebook()
        {
            var providers = (await (await _factory.CreateClient().GetAsync("/api/auth/external/providers")).ReadEnvelope<List<ExternalProviderDto>>()).Data!;
            Assert.Equal(new[] { "Google", "Facebook" }, providers.Select(p => p.Provider));
            Assert.All(providers, p => Assert.True(p.Enabled));

            Assert.Equal(HttpStatusCode.BadRequest, (await External("Apple", FakeExternalTokenValidator.Token("a1", "a@x.com"))).StatusCode);
        }

        [Fact]
        public async Task External_login_creates_customer_then_reuses_it()
        {
            var token = FakeExternalTokenValidator.Token("g-new", "Yeni.Sosyal@Example.com", name: "Yeni Kişi");
            var first = (await (await External("Google", token)).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal("Customer", first.User.Role);
            Assert.Equal("Yeni Kişi", first.User.Name);
            Assert.Equal("yeni.sosyal@example.com", first.User.Email);

            // Aynı Google hesabı ikinci kez: yeni hesap açılmaz. Sağlayıcıdaki e-posta değişse bile bağ kimlikle kurulur.
            var again = (await (await External("google", FakeExternalTokenValidator.Token("g-new", "baska@example.com"))).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(first.User.Id, again.User.Id);

            // Token çalışıyor ve profil telefonsuz oluşmuş
            var me = (await (await _factory.CreateClient().WithToken(first.Token).GetAsync("/api/customers/me")).ReadEnvelope<CustomerDto>()).Data!;
            Assert.Equal(string.Empty, me.MobileNo);
        }

        [Fact]
        public async Task External_login_rejects_invalid_token_and_missing_email()
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await External("Google", "sahte")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await External("Facebook", FakeExternalTokenValidator.Token("fb-nomail", null, verified: false))).StatusCode);
        }

        [Fact]
        public async Task External_login_links_existing_account_only_when_email_is_verified()
        {
            var client = _factory.CreateClient();
            var registered = (await (await client.PostJson("/api/auth/register/customer", new
            {
                name = "Mevcut Kişi", email = "mevcut@example.com", phoneCountryCode = "+90", mobileNo = "5320000000", password = "secret1"
            })).ReadEnvelope<AuthResponse>()).Data!;

            // Facebook e-postayı doğrulanmış saymaz: mevcut şifreli hesaba girilemez.
            Assert.Equal(HttpStatusCode.Conflict, (await External("Facebook", FakeExternalTokenValidator.Token("fb-1", "mevcut@example.com", verified: false))).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await External("Google", FakeExternalTokenValidator.Token("g-unverified", "mevcut@example.com", verified: false))).StatusCode);

            // Google doğrulanmış e-posta: aynı hesaba bağlanır.
            var linked = (await (await External("Google", FakeExternalTokenValidator.Token("g-1", "mevcut@example.com"))).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal(registered.User.Id, linked.User.Id);
        }

        [Fact]
        public async Task External_login_for_business_requires_registered_business()
        {
            var none = await External("Google", FakeExternalTokenValidator.Token("g-biz-none", "yok-isletme@example.com"), "Business");
            Assert.Equal(HttpStatusCode.BadRequest, none.StatusCode);

            var client = _factory.CreateClient();
            var business = (await (await client.PostJson("/api/auth/register/business", new
            {
                name = "Sosyal Salon", businessSectorId = 1, mail = "sosyal-salon@example.com", phoneCountryCode = "+90",
                phoneNumber = "2165550000", authorisedName = "Yetkili", password = "secret1"
            })).ReadEnvelope<AuthResponse>()).Data!;

            var linked = (await (await External("Google", FakeExternalTokenValidator.Token("g-biz", "sosyal-salon@example.com"), "Business")).ReadEnvelope<AuthResponse>()).Data!;
            Assert.Equal("Business", linked.User.Role);
            Assert.Equal(business.User.Id, linked.User.Id);
        }
    }
}
