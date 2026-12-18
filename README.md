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

Veriler `appointment.db` dosyasında durur. Dosya eski bir sürümdense API açılışta eksik tablo, sütun ve dizinleri ekler;
önce aynı klasöre `appointment.yedek-<tarih>.db` adıyla yedek alır. Türü değişen sütunlar dönüştürülmez, günlükte uyarı olarak görünür.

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
| `Share:*` | İşletme sayfası paylaşımı, mağaza ve web adresleri (aşağıda "İşletme sayfası paylaşımı") |
| `Jwt:Key` | **Production'da mutlaka** ortam değişkeniyle verin: `Jwt__Key` (en az 32 karakter) |
| `Appointment:SlotIntervalMinutes` | Müsait saat aralığı (varsayılan 30 dk) |
| `Appointment:TimeZoneId` | "Bugün/şu an" hesabı için saat dilimi (varsayılan `Europe/Istanbul`) |
| `Appointment:MaxAdvanceDays` | Bugünden en fazla kaç gün sonrasına randevu alınabilir (varsayılan 90) |
| `Email:Host`, `Email:Port`, `Email:UserName`, `Email:Password`, `Email:FromAddress` | Şifre sıfırlama kodunu gönderen SMTP ayarları. `Email:Host` boşsa e-posta gönderilmez, kod API log'una yazılır (geliştirme). Şifreyi ortam değişkeniyle verin: `Email__Password` |

Yeni migration eklemek için:

```bash
cd Appointment && dotnet tool restore && dotnet ef migrations add <Ad> --project Appointment.Data --startup-project Appointment.API --output-dir Migrations
```

### Endpoint özeti

Tüm yanıtlar `{ success, message, data, errors }` zarfındadır. Korumalı endpoint'ler `Authorization: Bearer <token>` ister.

| Alan | Endpoint'ler |
| --- | --- |
| Kimlik | `POST /api/auth/register/customer`, `POST /api/auth/register/business`, `POST /api/auth/login`, `GET /api/auth/me`, `POST /api/auth/switch-mode`, `POST /api/auth/business`, `POST /api/auth/change-password`, `POST /api/auth/forgot-password`, `POST /api/auth/reset-password`, `GET /api/auth/external/providers`, `POST /api/auth/external` |
| Hesap (her modda) | `GET /api/account/invites`, `POST /api/account/invites/{id}/accept\|decline` |
| Herkese açık | `GET /api/sectors`, `GET /api/locations/cities`, `GET /api/businesses/{id}/share`, `GET /api/businesses?search=&sectorId=&city=&latitude=&longitude=&radiusKm=&onlyWithLocation=`, `GET /api/businesses/{id}`, `GET /api/businesses/{id}/available-slots?serviceId=&date=&employeeId=` |
| Müşteri | `GET/PUT /api/customers/me`, `GET /api/favorites`, `PUT/DELETE /api/favorites/{businessId}`, `GET/POST /api/appointments`, `POST /api/appointments/{id}/cancel` |
| İşletme | `GET/PUT/DELETE /api/my-business`, `PUT /api/my-business/info`, `…/services`, `…/employees`, `GET/POST …/employees/{id}/time-offs`, `DELETE …/employees/{id}/time-offs/{timeOffId}`, `POST …/employees/{id}/invite`, `DELETE …/employees/{id}/access`, `GET/PUT …/work-hours`, `GET/POST …/customers`, `PUT/DELETE …/customers/{recordNo}`, `POST …/customers/import`, `GET …/appointments`, `POST …/appointments/{id}/approve\|cancel\|complete` |
| Çalışan | `GET /api/employee`, `DELETE /api/employee` (işletmeden ayrıl), `GET …/appointments`, `POST …/appointments/{id}/approve\|cancel\|complete`, `GET …/finance/summary`, `GET …/finance/expenses`, `POST …/customers` |
| Kasa | `GET /api/my-business/finance/summary?from=&to=`, `GET/POST /api/my-business/finance/expenses`, `DELETE /api/my-business/finance/expenses/{id}` |
| Bildirim | `GET /api/notifications`, `GET /api/notifications/unread-count`, `POST /api/notifications/read-all`, `POST/DELETE /api/notifications/devices`, anlık kanal: `/hubs/notifications` (SignalR) |
| Duyuru | `GET/POST /api/my-business/announcements`, `PUT /api/customers/me/announcements` (müşterinin tercihi) |

**Müsait saat kuralları:** İşletmenin o günkü çalışma saatleri içinde, hizmet süresi kadar boşluk aranır. Çalışanı olmayan işletme aynı anda tek randevu alır. Çalışan varsa hizmeti verebilen en az bir çalışanın boş olması gerekir. Çalışan seçilmezse boş olan biri otomatik atanır. Çalışanın izin (off) saat aralığıyla çakışan saatlerde o çalışan müsait sayılmaz. Geçmiş saatler ve `MaxAdvanceDays`'ten ilerideki günler listelenmez. Randevu, saati gelmeden "tamamlandı" yapılamaz.

**Şifremi unuttum:** `forgot-password { email }` hesabın e-postasına 15 dakika geçerli 6 haneli kod gönderir (hesap yoksa da aynı yanıt döner; 60 saniyede bir kod). `reset-password { email, code, newPassword }` şifreyi değiştirir ve oturum token'ı döner; 5 hatalı denemede kod geçersiz olur.

**Bildirimler:** Yeni talep ve müşteri iptali işletmeye, onay/ret/iptal müşteriye anında gider (ayrıntı: [Bildirimler](#bildirimler)). Müşteri iptalinde işletme e-postasına da bilgi gönderilir (`Email:Host` boşsa yalnızca log'a yazılır).

**Müşteri defteri:** İşletme müşterilerini elle ya da telefon rehberinden ekler (`BusinessCustomers` tablosu). Bu kayıtlar uygulama hesabı değildir; yalnızca ekleyen işletme görür. Liste, uygulamadan randevu alan müşterileri de içerir ve aynı telefon tek satırda birleşir. Toplu eklemede kayıtlı ve geçersiz numaralar atlanır.

**İl / ilçe:** 81 il ve 973 ilçe `Appointment.Service/Data/cities.json` dosyasından gelir. İşletme bilgileri kaydedilirken ilçenin ile bağlı olduğu denetlenir.

**Kasa (gelir / gider / komisyon):** Gelir, seçilen tarih aralığındaki *tamamlanan* randevuların ücret toplamıdır. Giderler işletmenin elle girdiği kayıtlardır. Komisyon, çalışanın `commissionRate` (%) oranıyla hesaplanır ve randevu tamamlandığı anda randevuya yazılır; oran sonradan değişse de eski randevular etkilenmez. Net = gelir − gider − komisyon. Tarih verilmezse içinde bulunulan ay kullanılır.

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
- Rehberden müşteri ekleme Expo Go'da çalışır, web'de çalışmaz. Kendi derlemenizi kullanıyorsanız `expo-contacts` için yeniden derleyin.

### Ekranlar

**Müşteri:** Keşfet (arama, sektör filtresi, favori şeridi, konuma göre sıralama), Harita (yakındaki işletmeler, yarıçap seçimi), Favoriler, İşletme detayı (ara, yol tarifi, favorile, harita önizlemesi), Randevu al (hizmet → çalışan → tarih → saat), Randevular (yaklaşan/geçmiş, iptal, tekrar al), Profil.

**İşletme:** Randevular (günlük takvim, tahmini ciro, onay bekleyenler; onayla/reddet/tamamla; bildirimler için zil), Hizmetler, Ekip (çalışanın verdiği hizmetler, yetkileri, izin saatleri ve komisyon oranı), Kasa (gelir, gider, komisyon, net kazanç; gider ekleme), İşletme (bilgiler, haritadaki konum, çalışma saatleri, müşteriler, duyurular).

**Çalışan:** Randevular (kendi randevuları; yetkisi varsa tümü ve onay/iptal/tamamlama), Kasa (yetkisi varsa), Profil (müşteri ekleme, mod geçişi, işletmeden ayrılma).

**Ortak:** Açık / Koyu / Sistem tema seçimi (Profil ve İşletme sekmesinde, cihazda saklanır), ülke kodlu ve şablonlu telefon alanı, tek hesapla mod geçişi, ekip davetleri.

### Tek hesap, tek giriş

Herkes önce kullanıcıdır (müşteri). İşletme sahipliği ve çalışanlık aynı hesabın **modlarıdır**; ayrı işletme ya da çalışan hesabı ve şifresi yoktur. Giriş ekranında yalnızca e-posta ve şifre sorulur (`POST /api/auth/login`). Girişten sonra açılan mod:

1. Hesabın işletmesi varsa **işletme modu**,
2. yoksa bir işletmenin çalışanıysa **çalışan modu**,
3. yoksa **müşteri modu**.

Yanıttaki `user.modes` hesabın tüm modlarını listeler; `POST /api/auth/switch-mode { role, id }` yeniden giriş istemeden diğerine geçirir (uygulamada başlıktaki ⇄ ikonu ve Profil / İşletme sekmesindeki **Modlarım**). İşletme sahibi ya da çalışan, müşteri moduna geçip başka işletmelerden randevu alır. Kişi hangi modda olursa olsun hesabının tüm modlarına gelen bildirimleri alır; başka moda gelen bildirime dokununca uygulama o moda geçer.

İşletme iki yoldan açılır: kayıtta **İşletmeyim** (hesap ve işletme birlikte oluşur) ya da girişten sonra Profil → **İşletme hesabı aç** (`POST /api/auth/business`). Kayıtlı bir e-postayla yeniden işletme kaydı yapılamaz (409); kullanıcı giriş yapıp profilinden açar. Bir hesabın en fazla bir işletmesi olur.

Token modu (`role`, kimlik) ve hesabı (`acc`) taşır. Her istekte modun hesaba hâlâ ait olduğuna bakılır: ekipten çıkarılan çalışanın ya da silinen işletmenin oturumu, token'ın süresi dolmadan kapanır.

### Ekibe çalışan ekleme (davet ve onay)

Ekibe onaysız kimse eklenmez.

1. İşletme, Ekip sekmesinde **çalışanın e-postasını** yazıp davet gönderir (`POST /api/my-business/employees`). Kayıt "davetli" açılır: müşterilere görünmez, randevu alamaz.
2. O e-postayla hesabı olan kişiye **Ekip daveti** bildirimi gider. Hesabı yoksa davet 7 gün bekler ve kişi o e-postayla kayıt olduğunda görünür. İşletme, e-postanın kayıtlı olup olmadığını yanıttan anlayamaz.
3. Kişi uygulamada **Ekip davetleri** ekranından kabul eder (`POST /api/account/invites/{id}/accept`) ve çalışan moduna geçer; reddederse kayıt silinir. İki durumda da işletmeye bildirim gider.

Bir kişi birden fazla işletmede çalışabilir; her biri ayrı bir moddur. İşletme sahibi kendi e-postasını yazarsa onay beklenmeden ekibe eklenir. İşletme daveti yeniden gönderebilir (`POST …/employees/{id}/invite`), iptal edebilir ya da çalışanın hesap bağını kaldırabilir (`DELETE …/employees/{id}/access`); çalışan da Profil → **İşletmeden ayrıl** ile çıkabilir (`DELETE /api/employee`).

Çalışan kendi randevularını görür. Diğerleri işletmenin verdiği yetkilere bağlıdır: tüm randevuları görme, kendi randevularını onaylama/iptal/tamamlama, kasayı görme, müşteri ekleme. Yetki değişikliği yeniden giriş gerektirmez.

E-posta adresleri doğrulanmaz: bir e-postaya giden daveti, o e-postayla ilk kayıt olan kişi görür. İşletme kabul edeni adıyla ve e-postasıyla görür, gerekirse ekipten çıkarır.

**Eski sürümden geçiş:** API açılışta bir kez eski kayıtları taşır (`AccountUnifier`): hesabı olmayan işletmeye aynı e-posta ve şifreyle hesap açılır; davet koduyla kendi girişini açmış çalışan o e-posta ve şifreyle bir hesaba bağlanır; onaysız eklenmiş eski çalışanlar ekipte kalır, "Hesaba bağlı değil" görünür ve e-postayla davet edilebilir. Eski oturumlar geçersizdir; herkes bir kez yeniden giriş yapar.

### İşletme sayfası paylaşımı

İşletme sekmesindeki **Sayfamı paylaş** `<PublicBaseUrl>/i/<işletme No>` bağlantısını paylaşır. Bağlantıya dokunulduğunda:

1. Uygulama yüklüyse işletmenin sayfası uygulamada açılır.
2. Yüklü değilse telefona göre App Store ya da Google Play açılır.
3. Bilgisayarda işletmenin tanıtım sayfası ve "Web'de devam et" butonu görünür.

Geliştirmede ayar gerekmez: bağlantı yerel ağdaki API'yi gösterir, "Uygulamada aç" Expo Go'yu açar. Yayına çıkarken API'de `appsettings.json` → `Share`:

| Ayar | Değer |
| --- | --- |
| `PublicBaseUrl` | API'nin herkese açık **https** adresi |
| `AppStoreUrl`, `GooglePlayUrl` | Uygulamanın mağaza sayfaları (boşsa mağazaya yönlendirilmez) |
| `WebAppUrl` | Uygulamanın web sürümü (isteğe bağlı) |
| `AppleTeamId`, `AndroidCertFingerprints` | Bağlantının tarayıcıya uğramadan uygulamada açılması için |

Son satırın çalışması için uygulama da `SHARE_HOST=<PublicBaseUrl alan adı>` ortam değişkeniyle derlenmelidir (`mobile/app.config.js`).

### Bildirimler

| Olay | Alıcı |
| --- | --- |
| Müşteri randevu aldı, randevusunu iptal etti | İşletme |
| İşletme onayladı, reddetti, iptal etti | Müşteri |
| Çalışana randevu alındı, randevusu onaylandı ya da iptal edildi | Çalışan (uygulamaya girişi varsa) |
| Çalışan randevuyu reddetti veya iptal etti | Müşteri ve işletme |
| İşletme duyuru gönderdi | Randevu almış ya da favorilerine eklemiş, duyuruları kapatmamış müşteriler (24 saatte en fazla 3 duyuru) |

Her bildirim iki yoldan iletilir:

1. **Uygulama açıkken:** SignalR bağlantısıyla anında; ekranın üstünde görünür, açık olan randevu listesi kendiliğinden yenilenir. Ek kurulum gerekmez.
2. **Uygulama kapalıyken:** Expo Push Service ile telefon bildirimi. Başlık ve metin (müşteri/işletme adı, randevu saati) Expo ve Apple/Google üzerinden geçer. Kurulumu:
   - EAS projesi hazır: `@goceni/appointment-mobile`, kimliği `app.json` → `expo.extra.eas.projectId` alanında. Başka bir Expo hesabı kullanacaksanız `npx eas-cli@latest init` ile yenisini oluşturun.
   - **iPhone:** Expo Go ile denenebilir. Kendi uygulamanız için ücretli Apple Developer hesabı ve EAS derlemesi gerekir.
   - **Android:** Expo Go'da push yoktur; derleme gerekir. Firebase'den `google-services.json` dosyasını `mobile/` içine koyun ve FCM V1 anahtarını `npx eas-cli@latest credentials` ile Expo'ya yükleyin.

API'de `Push:Enabled=false` yalnızca 2. yolu kapatır. API birden fazla sunucuda çalıştırılacaksa SignalR için ortak bir ara katman (ör. Redis backplane) eklenmelidir.

### Harita

- Harita `react-native-maps` ile çizilir: iOS'ta Apple Haritalar, Android'de Google Haritalar. Expo Go'da ek ayar gerekmez.
- **Android için mağaza/EAS derlemesinde** Google Maps API anahtarı gerekir: Google Cloud Console → *Maps SDK for Android* etkinleştir → API anahtarı oluştur → `mobile/app.json` içine `expo.android.config.googleMaps.apiKey` olarak ekle.
- Web'de gerçek harita yoktur; noktalar şematik bir önizlemede gösterilir.
- İşletme konumu: İşletme → Haritadaki konum (haritaya dokun, mevcut konum ya da adresten bul).

### Sosyal giriş (Google / Facebook)

Akış: uygulama sağlayıcıdan token alır (Google: `id_token`, Facebook: `access_token`) → `POST /api/auth/external { provider, token }` → API token'ı doğrular ve kendi oturum token'ını döner.

- **Yapılandırma:** API'de `Appointment.API/appsettings.json` → `ExternalAuth` (dosyada her alanın açıklaması var), uygulamada `mobile/src/constants/social.ts` ve `mobile/app.json` (Google `iosUrlScheme`, `fb<AppId>` şeması). Kimliği boş bırakılan sağlayıcı kapalı olur.
- **Hesap eşleme:** İlk girişte kullanıcı hesabı otomatik açılır (telefon profilden eklenir). Aynı e-postayla şifreli hesap varsa yalnızca Google'ın *doğrulanmış* e-postasıyla o hesaba bağlanır; Facebook'ta 409 döner ve şifreyle giriş istenir. İşletmesi olan hesap sosyal girişte de işletme modunda açılır.
- **Expo Go'da çalışmaz.** Geliştirme derlemesi gerekir: `npx expo run:android` (Android Studio kurulu olmalı) ya da `npx eas-cli build --profile development`.
- **Google (Android):** Google Cloud'daki Android client'ın paket adı `com.randevu.app` ve SHA-1'i, derlemeyi imzalayan anahtarla aynı olmalı; aksi hâlde `DEVELOPER_ERROR` alınır.
- **Facebook:** Meta panelinde *Facebook Login → Settings* altında Android (paket adı + key hash) ve iOS (bundle ID) platformları ekli olmalı. Uygulama "Development" modundayken yalnızca rol verilmiş hesaplar giriş yapabilir.
- API'nin `accounts.google.com`, `www.googleapis.com` ve `graph.facebook.com` adreslerine çıkabilmesi gerekir.
