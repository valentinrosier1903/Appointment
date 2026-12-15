# Randevu Sistemi

İşletmelerin (kuaför, berber, klinik…) hizmet, çalışan ve çalışma saatlerini yönettiği; müşterilerin müsait saatleri görüp randevu aldığı uygulama.

| Klasör | İçerik |
| --- | --- |
| `Appointment/` | .NET 8 Web API (Core / Data / Service / API katmanları + testler) |
| `mobile/` | Expo (React Native) mobil uygulama: iOS, Android ve web |

## 1. API'yi çalıştırma

### Seçenek A: SQL Server (varsayılan)

```bash
docker compose up -d
```

```bash
cd Appointment && dotnet run --project Appointment.API
```

Development ortamında migration'lar açılışta otomatik uygulanır. Swagger: http://localhost:5234/swagger

### Seçenek B: Kurulumsuz deneme (SQLite)

```bash
cd Appointment && dotnet run --project Appointment.API --launch-profile "Appointment.API (SQLite)"
```

### Testler

```bash
cd Appointment && dotnet test
```

### Yapılandırma

| Ayar | Açıklama |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Veritabanı bağlantısı |
| `Database:Provider` | `SqlServer` (varsayılan) veya `Sqlite` |
| `Database:MigrateOnStartup` | Açılışta migration uygula |
| `Jwt:Key` | **Production'da mutlaka** ortam değişkeniyle verin: `Jwt__Key` (en az 32 karakter) |
| `Appointment:SlotIntervalMinutes` | Müsait saat aralığı (varsayılan 30 dk) |
| `Appointment:TimeZoneId` | "Bugün/şu an" hesabı için saat dilimi (varsayılan `Europe/Istanbul`) |

Yeni migration eklemek için:

```bash
cd Appointment && dotnet tool restore && dotnet ef migrations add <Ad> --project Appointment.Data --startup-project Appointment.API --output-dir Migrations
```

### Endpoint özeti

Tüm yanıtlar `{ success, message, data, errors }` zarfındadır. Korumalı endpoint'ler `Authorization: Bearer <token>` ister.

| Alan | Endpoint'ler |
| --- | --- |
| Kimlik | `POST /api/auth/register/business`, `POST /api/auth/register/customer`, `POST /api/auth/login`, `POST /api/auth/change-password`, `POST /api/auth/switch-role`, `GET /api/auth/external/providers`, `POST /api/auth/external` |
| Herkese açık | `GET /api/sectors`, `GET /api/businesses?search=&sectorId=&city=&latitude=&longitude=&radiusKm=&onlyWithLocation=`, `GET /api/businesses/{id}`, `GET /api/businesses/{id}/available-slots?serviceId=&date=&employeeId=` |
| Müşteri | `GET/PUT /api/customers/me`, `GET /api/favorites`, `PUT/DELETE /api/favorites/{businessId}`, `GET/POST /api/appointments`, `POST /api/appointments/{id}/cancel` |
| İşletme | `GET/PUT/DELETE /api/my-business`, `PUT /api/my-business/info`, `…/services`, `…/employees`, `GET/PUT …/work-hours`, `GET …/customers`, `GET …/appointments`, `POST …/appointments/{id}/approve\|cancel\|complete` |

**Müsait saat kuralları:** İşletmenin o günkü çalışma saatleri içinde, hizmet süresi kadar boşluk aranır. Çalışanı olmayan işletme aynı anda tek randevu alır. Çalışan varsa hizmeti verebilen en az bir çalışanın boş olması gerekir. Çalışan seçilmezse boş olan biri otomatik atanır. Geçmiş saatler listelenmez.

## 2. Mobil uygulamayı çalıştırma

Gereksinim: **Node.js 22.13 veya üstü** (Expo SDK 58). Windows PowerShell 5'te `&&` çalışmaz; komutları ayrı satırlarda çalıştırın.

```bash
cd mobile && npm install
```

```bash
cd mobile && npx expo start
```

- Telefonda **Expo Go** ile QR kodu okutun. Uygulama, Expo'nun çalıştığı bilgisayarın IP'sindeki API'ye (`:5234`) otomatik bağlanır. Telefon ve bilgisayar aynı ağda olmalı; API `0.0.0.0` üzerinde dinler.
- Farklı bir API adresi için: `EXPO_PUBLIC_API_URL=https://api.ornek.com npx expo start`
- Web'de denemek için `w` tuşuna basın.

### Ekranlar

**Müşteri:** Keşfet (arama, sektör filtresi, favori şeridi, konuma göre sıralama), Harita (yakındaki işletmeler, yarıçap seçimi), Favoriler, İşletme detayı (ara, yol tarifi, favorile, harita önizlemesi), Randevu al (hizmet → çalışan → tarih → saat), Randevular (yaklaşan/geçmiş, iptal, tekrar al), Profil.

**İşletme:** Randevular (günlük takvim, tahmini ciro, onay bekleyenler; onayla/reddet/tamamla), Hizmetler, Ekip (çalışanın verdiği hizmetler ve yetkileri), İşletme (bilgiler, haritadaki konum, çalışma saatleri, müşteriler).

**Ortak:** Açık / Koyu / Sistem tema seçimi (Profil ve İşletme sekmesinde, cihazda saklanır), ülke kodlu ve şablonlu telefon alanı, işletme ↔ müşteri modu geçişi.

### İşletme ↔ müşteri modu

İşletme hesabı, İşletme sekmesindeki **Müşteri moduna geç** ile aynı e-posta/şifreye bağlı bir müşteri profiline geçer (`POST /api/auth/switch-role`; profil ilk geçişte oluşturulur). Müşteri modunda Profil sekmesinden **İşletme moduna geç** ile geri dönülür. Aynı e-postayla önceden ayrı bir müşteri hesabı açılmışsa geçiş 409 döner.

### Harita

- Harita `react-native-maps` ile çizilir: iOS'ta Apple Haritalar, Android'de Google Haritalar. Expo Go'da ek ayar gerekmez.
- **Android için mağaza/EAS derlemesinde** Google Maps API anahtarı gerekir: Google Cloud Console → *Maps SDK for Android* etkinleştir → API anahtarı oluştur → `mobile/app.json` içine `expo.android.config.googleMaps.apiKey` olarak ekle.
- Web'de gerçek harita yoktur; noktalar şematik bir önizlemede gösterilir.
- İşletme konumu: İşletme → Haritadaki konum (haritaya dokun, mevcut konum ya da adresten bul).

### Sosyal giriş (Google / Facebook / Apple)

Butonlar ekranda hazırdır ancak sağlayıcı anahtarları tanımlanana kadar **etkin değildir**: `GET /api/auth/external/providers` hepsini `enabled: false` döner, `POST /api/auth/external` 501 verir. Etkinleştirmek için gerekenler:

| Sağlayıcı | Nereden alınır | Gerekli değerler |
| --- | --- | --- |
| Google | [Google Cloud Console](https://console.cloud.google.com) → APIs & Services → Credentials → *OAuth client ID* | Web, iOS ve Android için birer **Client ID** (Android için paket adı `com.randevu.app` + imza SHA-1, iOS için bundle id) |
| Facebook | [Meta for Developers](https://developers.facebook.com) → Uygulama oluştur → *Facebook Login* | **App ID**, **App Secret**, **Client Token** |
| Apple | [Apple Developer](https://developer.apple.com/account) (ücretli üyelik) → Identifiers → App ID'de *Sign in with Apple* | **Bundle ID** (`com.randevu.app`), **Team ID**, **Key ID** ve `.p8` anahtar dosyası (web/Android için ayrıca **Services ID**) |

Değerler API'de `appsettings.json` → `ExternalAuth` bölümüne (gizli olanlar ortam değişkeni / user-secrets ile, ör. `ExternalAuth__Facebook__ClientSecret`) yazılır. Ardından API'de token doğrulaması (`AuthService.ExternalLoginAsync`) ve uygulamada sağlayıcı SDK bağlantısı (`mobile/src/components/social-buttons.tsx`) tamamlanmalıdır; sosyal giriş Expo Go'da değil, geliştirme derlemesinde (`npx expo run:android|ios` veya EAS) çalışır.
