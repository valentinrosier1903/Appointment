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
| Kimlik | `POST /api/auth/register/business`, `POST /api/auth/register/customer`, `POST /api/auth/login`, `POST /api/auth/change-password` |
| Herkese açık | `GET /api/sectors`, `GET /api/businesses?search=&sectorId=&city=`, `GET /api/businesses/{id}`, `GET /api/businesses/{id}/available-slots?serviceId=&date=&employeeId=` |
| Müşteri | `GET/PUT /api/customers/me`, `GET/POST /api/appointments`, `POST /api/appointments/{id}/cancel` |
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

**Müşteri:** Keşfet (arama + sektör filtresi), İşletme detayı, Randevu al (hizmet → çalışan → tarih → saat), Randevularım (yaklaşan/geçmiş, iptal, tekrar al), Profil.

**İşletme:** Randevular (günlük takvim, tahmini ciro, onay bekleyenler; onayla/reddet/tamamla), Hizmetler, Ekip (çalışanın verdiği hizmetler ve yetkileri), İşletme (bilgiler, çalışma saatleri, müşteriler).
