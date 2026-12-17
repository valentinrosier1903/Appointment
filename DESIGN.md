# Randevu Uygulaması · Tasarım Rehberi (DESIGN.md)

> Bu dosya React Native mobil uygulamanın görsel tasarımı için **tek doğru kaynaktır**.
> Claude (VS Code) ekran yazarken ya da değiştirirken önce bu dosyayı okumalı ve buradaki
> token'ları, bileşenleri ve kuralları kullanmalıdır. Sabit renk, sabit font boyutu ya da
> ekrana özel stil yazılmaz. Her şey `src/theme` ve `src/components/ui` üzerinden gelir.

---

## 1. Tasarım ilkeleri

1. **Gradyan yok.** Eski tasarımdaki mor gradyan başlıklar ve butonlar tamamen kaldırılır.
2. **Tek vurgu rengi:** zümrüt yeşili (`accent`). Mor ve mavi kullanılmaz (sadece "Tamamlandı" rozetinde mavi tonu var).
3. **Başlık bandı yok.** Ekran başlığı renkli kutu yerine büyük, kalın yazıyla verilir (28–30 px, 800).
4. **Sakin zemin:** müşteri tarafı sıcak kâğıt tonu (`#F5F3EE`), kartlar beyaz ve ince çerçeveli. Gölge çok az kullanılır.
5. **İşletme paneli varsayılan olarak koyu tema.** Müşteri tarafı varsayılan olarak açık tema. İkisi de Profil'deki Sistem / Açık / Koyu seçimine uyar.
6. **Durum her zaman metin + renk.** Renk tek başına anlam taşımaz.
7. **Dokunma alanı en az 44×44 px.** Sadece ikon olan butonlarda `accessibilityLabel` zorunludur.
8. **Ana aksiyon ekranın altında sabit.** Detay ve randevu ekranlarında altta özet + buton barı vardır.
9. **Kontrast:** gövde metni en az 4.5:1. `textMuted` açık zeminde `#5B5F66`, koyu zeminde `#A9ADB4`.

---

## 2. Token'lar

`src/theme/tokens.ts` dosyasını aşağıdaki içerikle oluştur:

```ts
export const palette = {
  light: {
    bg: '#F5F3EE',
    surface: '#FFFFFF',
    surfaceAlt: '#EAE6DD',     // segmented kontrol zemini, ikon kutuları
    border: '#E3DFD6',
    divider: '#EEEBE4',
    text: '#16181D',
    textSecondary: '#3A3D43',  // form etiketleri
    textMuted: '#5B5F66',
    placeholder: '#6B6F76',
    accent: '#1F6F5C',
    accentPressed: '#185A4A',
    accentSoft: '#E3EFE9',
    accentSoftText: '#134A3D',
    onAccent: '#FFFFFF',
    inverse: '#16181D',        // "Sıradaki randevun" kartı, seçili gün
    onInverse: '#FFFFFF',
    onInverseMuted: '#C9CBCF',
    warningBg: '#FBF0D9', warningText: '#7A4F00', warningBar: '#E0A526',
    dangerBg: '#F9E3E1',  dangerText: '#B3261E',
    infoBg: '#E8ECF8',    infoText: '#2B3E87',
    neutralBg: '#EEEBE4', neutralText: '#3A3D43',
    favorite: '#C2410C',
    disabledBg: '#E3DFD6', disabledText: '#5B5F66',
    tabBar: '#FFFFFF',
  },
  dark: {
    bg: '#111316',
    surface: '#1A1D21',
    surfaceAlt: '#23272C',
    border: '#2C3036',
    divider: '#2C3036',
    text: '#F2F1EC',
    textSecondary: '#D9D8D2',
    textMuted: '#A9ADB4',
    placeholder: '#8A8E96',
    accent: '#4CC29A',
    accentPressed: '#3FAE88',
    accentSoft: '#173A2F',
    accentSoftText: '#8FE0C2',
    onAccent: '#0B2A20',
    inverse: '#F2F1EC',
    onInverse: '#111316',
    onInverseMuted: '#3A3D43',
    warningBg: '#2A2310', warningText: '#F2C063', warningBar: '#F2C063', warningBorder: '#4A3B14',
    dangerBg: '#2A1A19',  dangerText: '#F08A82', dangerBorder: '#4A2422',
    infoBg: '#1C2340',    infoText: '#8EA7F5',
    neutralBg: '#23272C', neutralText: '#D9D8D2',
    favorite: '#F08A5D',
    disabledBg: '#23272C', disabledText: '#8A8E96',
    tabBar: '#16181B',
  },
} as const;

export const spacing = { xxs: 4, xs: 8, sm: 12, md: 16, lg: 20, xl: 24, xxl: 32 } as const;
// Ekran yatay kenar boşluğu: 20 (lg). Kart iç boşluğu: 14–16. Bölümler arası: 24.

export const radius = { sm: 10, md: 12, input: 14, card: 20, cardLg: 22, pill: 999 } as const;

export const font = {
  regular: 'PlusJakartaSans_400Regular',
  medium: 'PlusJakartaSans_500Medium',
  semibold: 'PlusJakartaSans_600SemiBold',
  bold: 'PlusJakartaSans_700Bold',
  extrabold: 'PlusJakartaSans_800ExtraBold',
} as const;

export const type = {
  display:  { fontFamily: font.extrabold, fontSize: 30, lineHeight: 36, letterSpacing: -0.75 },
  title:    { fontFamily: font.extrabold, fontSize: 28, lineHeight: 34, letterSpacing: -0.7 },
  titleSm:  { fontFamily: font.extrabold, fontSize: 24, lineHeight: 30, letterSpacing: -0.5 },
  section:  { fontFamily: font.extrabold, fontSize: 17, lineHeight: 22 },
  cardTitle:{ fontFamily: font.bold,      fontSize: 15, lineHeight: 22 },
  body:     { fontFamily: font.medium,    fontSize: 15, lineHeight: 22 },
  label:    { fontFamily: font.semibold,  fontSize: 13, lineHeight: 18 },
  caption:  { fontFamily: font.medium,    fontSize: 13, lineHeight: 18 },
  badge:    { fontFamily: font.bold,      fontSize: 12, lineHeight: 16 },
  tab:      { fontFamily: font.semibold,  fontSize: 11, lineHeight: 14 },
  price:    { fontFamily: font.extrabold, fontSize: 20, lineHeight: 26 },
  hero:     { fontFamily: font.extrabold, fontSize: 40, lineHeight: 48, letterSpacing: -1.2 },
} as const;

export const size = {
  input: 52, button: 54, buttonSm: 44, chip: 40, segment: 48, tabBar: 84, iconButton: 44, icon: 20,
} as const;
```

`src/theme/ThemeProvider.tsx`: `useColorScheme()` + kullanıcı tercihi (`system | light | dark`,
AsyncStorage'da saklanır) ile `palette.light` veya `palette.dark` döndüren bir context ve
`useTheme()` hook'u yaz. İşletme modunda tercih "Sistem" ise varsayılan **koyu**, müşteri
modunda varsayılan **açık** olsun.

### Font ve ikon kurulumu

- Expo kullanılıyorsa: `npx expo install @expo-google-fonts/plus-jakarta-sans expo-font`
  ve `App.tsx` içinde `useFonts` ile 400/500/600/700/800 ağırlıklarını yükle.
  (Bare React Native ise .ttf dosyalarını `assets/fonts` altına ekleyip `react-native.config.js` ile bağla.)
- İkonlar: `lucide-react-native` (+ `react-native-svg`). Varsayılan `size={20}`, `strokeWidth={1.8}`.
  Emoji ikon olarak kullanılmaz.
- Google / Apple giriş butonlarında ilgili firmaların resmi logo kurallarına uy.
  iOS'ta Apple ile giriş butonu siyah zemin + beyaz yazı.

---

## 3. Bileşen kataloğu (`src/components/ui`)

Her bileşen yalnızca `useTheme()` token'larını kullanır.

| Bileşen | Özellikler |
|---|---|
| `Screen` | `SafeAreaView` + `bg` zemin, yatay padding 20, isteğe bağlı `scroll`, isteğe bağlı `footer` (alttaki sabit bar). |
| `ScreenHeader` | Sol: geri butonu (44×44, `surface` zemin, `border` çerçeve, radius 14). Ortada/solda başlık (`type.title` veya küçük versiyonda 20/800 + alt satır `caption`). Sağda en fazla 2 ikon butonu. **Renkli bant yok.** |
| `Button` | `variant`: `primary` (accent zemin, onAccent yazı), `secondary` (surface + border), `danger` (dangerBg + dangerText), `dark` (inverse zemin; Apple butonu), `ghost`. Yükseklik 54 (sm: 44), radius 14, yazı 16/700. `loading` ve `disabled` durumları. Basılıyken `accentPressed`. |
| `TextField` | Üstte `label` (13/600, textSecondary), 8 px boşluk, 52 px kutu, radius 14, 1 px border. Solda isteğe bağlı ikon (textMuted). **Odakta:** 1.5 px accent border + 4 px `accentSoft` dış halka. Hata: dangerText border + altta 13 px hata metni. Şifre alanında 44×44 göz butonu. |
| `PhoneField` | Solda "TR +90 ▾" ülke kodu butonu, dikey ayraç, sağda numara. Maske: `5XX XXX XX XX`. |
| `Segmented` | `surfaceAlt` zemin, 4 px iç boşluk, radius 14. Seçili segment `surface` (koyuda `border` rengi) + hafif gölge, 14/700. Pasif 14/600 textMuted. 2 veya 3 seçenek. |
| `Chip` | 40 px, radius pill. Seçili: accent zemin + beyaz yazı (+ isteğe bağlı ✓). Pasif: surface + border. Alternatif "soft seçili": accentSoft zemin + 1.5 px accent border (çalışan seçimi gibi). Yatay kaydırılan listelerde kullanılır. |
| `StatusBadge` | `status` prop'una göre (bkz. Bölüm 5). 12/700, padding 4×10, radius pill. |
| `Card` | surface zemin, 1 px border, radius 20, padding 14–16. Gölge yok. |
| `ListGroup` / `ListRow` | Tek kart içinde satırlar, aralarında `divider` çizgisi (kenarlardan 16 px içeride). Satır yüksekliği 52–68. |
| `Avatar` | Monogram (ilk harfler). Kare (işletme, radius 16–20) veya yuvarlak (kişi). Boyutlar 40/48/52/64/72. Fotoğraf varsa resim gösterilir. |
| `BusinessCard` | Avatar 64 (accentSoft), isim (16/700), "Kategori · Şehir · mesafe" (13 textMuted), altında yeşil nokta + "Bugün HH:MM'de boş · X ₺'den" (12/700 accent). Sağ üstte favori kalbi. Tüm kart dokunulabilir. |
| `NextAppointmentCard` | `inverse` zemin, radius 20. Solda tarih kutusu (gün numarası 20/800 + ay kısaltması). Ortada "Sıradaki randevun", işletme adı, "saat · hizmet · çalışan". Sağ üstte StatusBadge. |
| `AppointmentCard` (müşteri) | Tarih kutusu (inverse, 60×68), saat aralığı 17/800, işletme, "hizmet · çalışan · fiyat". Altında 3 adımlı ilerleme çubuğu (Gönderildi → İşletme onayı → Randevu). En altta 3 eşit aksiyon: Yol tarifi, Takvime, İptal et (dangerText). |
| `DayStrip` | 7 sütunlu grid, her gün 60–64 px yükseklik, radius 14. Seçili gün: `inverse` (müşteri) / `accent` (işletme). Kapalı gün: kesikli border + üstü çizili. |
| `TimeSlotGrid` | 4 sütunlu grid, 44 px, radius 12. Seçili: accent. Dolu: neutralBg + üstü çizili + disabled. Başlığın sağında yardım metni ("Bugün için kalan saatler"). |
| `ServiceRow` | İsim (15/700) + süre (13 muted), sağda fiyat (15/800) ve 26 px seçim dairesi. Seçili satır zemini `#F2F8F5` (koyuda accentSoft). |
| `BottomActionBar` | surface zemin, üstte 1 px border, padding 14/20/28. Solda özet (13 muted) + fiyat (`type.price`), sağda Button. |
| `StatTile` | İşletme özet kutusu: label 12/600 muted + değer 22/800. Uyarı versiyonu warningBg/warningText/warningBorder. |
| `TimelineItem` (işletme) | Solda 44 px saat sütunu (başlangıç 14/700, bitiş 12/500). Sağda kart: müşteri · hizmet, çalışan · fiyat, StatusBadge. Onay bekleyende altta: ara (44×44 ikon), Reddet (danger outline), Onayla (accent, daha geniş). İptal edilende yazı üstü çizili ve soluk. Boşluklar arasına kesikli "Boş · HH:MM – HH:MM" satırı. |
| `TabBar` | 84 px, tabBar zemini, üstte border. Aktif sekmede ikon 52×30 px'lik `accentSoft` hap içinde, etiket accent 11/700. Pasif: textMuted 11/600. |
| `EmptyState` | Kesikli border'lı kutu, açıklama metni + sağda accent link aksiyonu. |
| `InfoNote` | surfaceAlt (koyuda surface) zemin, radius 14, info ikonu + 13/19 metin. |

---

## 4. Ekranlar

Tasarım tuvalinde çizilen ekranlar 1–9'dur. Çizilmeyen ekranlar (Bölüm 4.10) aynı bileşenlerle kurulur.

### 4.1 Giriş (`LoginScreen`)
- Üstte logo: 40×40 accent kare (radius 12) içinde takvim+tik ikonu, yanında "Randevu" 18/800.
- Başlık "Tekrar hoş geldiniz" (`display`), altında "Randevularınızı yönetmek için giriş yapın."
- `Segmented`: Müşteri / İşletme (ikonlu).
- `TextField` E-posta, `TextField` Şifre (göz butonlu). Sağa yaslı "Şifremi unuttum" linki.
- `Button primary` "Giriş yap".
- "veya" ayracı, altında 2 sütun: Google (secondary), Apple (dark). Android'de Apple butonu gizlenebilir.
- En altta "Hesabınız yok mu? **Kayıt olun**".

### 4.2 Kayıt (`RegisterScreen`) — iki adımlı
- Üstte geri butonu + sağda "Adım 1 / 2", altında 2 parçalı ilerleme çubuğu (4 px).
- Başlık "İşletmenizi ekleyin" (müşteri için "Hesap oluşturun"), altında kısa açıklama.
- `Segmented`: Müşteriyim / İşletmeyim.
- **İşletme Adım 1:** İşletme adı, Sektör (sarmalanan `Chip` listesi: Kuaför, Berber, Güzellik merkezi, Tırnak, Spa ve masaj, Diğer), İşletme telefonu (`PhoneField`), Şehir (seçici).
- **İşletme Adım 2:** Yetkili adı soyadı, E-posta, Şifre, "Hesap oluştur".
- **Müşteri:** tek adım: Ad soyad, E-posta, Telefon, Şifre, Hesap oluştur, altta Google/Apple.
- Alt kısımda sabit "Devam et" + altında "Sonraki adım: …" açıklaması.

### 4.3 Keşfet (`DiscoverScreen`, müşteri ana sayfa)
- Üst satır: "Merhaba {ad}" (15/600 muted) + sağda bildirim ikon butonu.
- Başlık "Bugün ne yaptıralım?" (`title`).
- Arama kutusu (`TextField` görünümünde, placeholder "İşletme, hizmet veya semt ara").
- Yaklaşan randevu varsa `NextAppointmentCard` (dokununca Randevularım).
- Kategori `Chip` satırı (yatay scroll): Tümü (seçili), Kuaför, Berber, Güzellik merkezi…
- "Yakınındaki işletmeler" (`section`) + sağda "Tümü" linki, altında `BusinessCard` listesi.
- Listenin sonunda kesikli "Haritada keşfet" kartı → Harita sekmesi.
- **Favorilerim yatay listesi kaldırıldı;** favoriler kalp ikonuyla kartlarda ve Favoriler sekmesinde.

### 4.4 İşletme detayı (`BusinessDetailScreen`)
- Üst: geri butonu (sol) + favori butonu (sağ), ikisi de 44×44 kutu.
- Avatar 72 (accent zemin, beyaz monogram) + isim (`titleSm`) + "Kategori · Şehir" + açık/kapalı rozeti ("Şu an açık · 18:00'e kadar" accentSoft / "Kapalı · Yarın 09:00" neutral).
- 3 sütunlu aksiyon kartları: Ara, Yol tarifi, Paylaş (ikon accent, etiket 13/600). Konum yoksa Yol tarifi pasif.
- "Hizmetler": tek `ListGroup` içinde `ServiceRow`'lar. **Çoklu seçim yapılabilir.**
- "Ekip": yuvarlak avatar + isim listesi (yatay).
- Konum ve saatler tek kartta: adres satırı + "Pzt–Cmt 09:00–18:00 · Pazar kapalı" satırı (açılınca tüm günler).
- `BottomActionBar`: "{n} hizmet · {toplam dk}" + toplam fiyat, buton "Saat seç". Hizmet seçilmemişse buton pasif.

### 4.5 Randevu al (`BookingScreen`)
- Başlık "Randevu al" (20/800) + altında işletme adı.
- Seçilen hizmet özeti kartı + "Değiştir" linki.
- "Kiminle?": `Chip` (soft seçili) — "Fark etmez" + çalışanlar (küçük avatar ile).
- "Hangi gün?" + sağda ay adı; `DayStrip` (kapalı günler pasif).
- "Saat" + sağda yardım metni; `TimeSlotGrid`. Gün değişince seçili saat sıfırlanır.
- "Not (isteğe bağlı)" tek satırlık alan.
- Bilgi metni: "İşletme onayladığında bildirim alırsınız. Randevu saatine kadar iptal edebilirsiniz."
- `BottomActionBar`: "16 Ara Çarşamba · 15:30" (saat yoksa "saat seçin") + fiyat + "Onayla" (saat seçilene kadar disabled).

### 4.6 Randevularım (`MyAppointmentsScreen`)
- Başlık "Randevularım" + "{n} yaklaşan randevunuz var".
- `Segmented`: "Yaklaşan · n" / "Geçmiş".
- `AppointmentCard` listesi. İptal et → onay diyaloğu.
- "Tekrar randevu al" bölümü: son gidilen işletme + hizmet, sağda "Aynısı" (accentSoft) → Randevu al ekranını o hizmetle açar.
- Geçmiş sekmesinde kartlar sade: tarih, işletme, hizmet, StatusBadge (Tamamlandı / İptal edildi / Gelmedi) ve "Tekrar al".

### 4.7 İşletme · Randevular (`BusinessCalendarScreen`, koyu tema)
- Üst: işletme adı (14/600 muted) + "Bugün, 16 Aralık" (26/800). Sağda bildirim (okunmamış nokta = warningText) ve "Müşteri moduna geç" ikon butonu.
- 3 `StatTile`: Randevu sayısı, Bekleyen (uyarı versiyonu), Tahmini ciro (accent renkli değer).
- `DayStrip` (seçili gün accent zemin + onAccent yazı).
- `Segmented`: Takvim / "Onay bekleyen · n".
- `TimelineItem` listesi, aralarda boş zaman satırları.

### 4.8 İşletme · Kasa (`CashScreen`)
- Başlık "Kasa" + "Gelir, gider ve komisyonlar"; sağda accent "+ Gider" butonu.
- `Segmented` 3'lü: Bugün / Bu hafta / Bu ay.
- Büyük kart: "Net kazanç · tarih aralığı", değer `type.hero`, altında 3 satır (renkli nokta + etiket, sağda tutar): Gelir (accent), Gider (dangerText noktası), Çalışan komisyonu (infoText noktası).
- accentSoft bilgi kutusu: "Bekleyen {n} randevu tamamlanınca **+{tutar} ₺** gelir eklenecek."
- "Çalışan komisyonları": avatar + isim + "%{oran} komisyon · {n} tamamlanan" + tutar.
- "Giderler": liste ya da `EmptyState` ("Bu ay gider kaydı yok" + "Kira, malzeme ekle").

### 4.9 İşletme · Ekip (`TeamScreen`)
- Başlık "Ekip" + "{n} çalışan · {n} hizmet"; sağda accent "+ Çalışan".
- `InfoNote`: "Her çalışan aynı saatte ayrı randevu alabilir. Çalışanı olmayan işletme aynı anda tek randevu alır."
- Çalışan kartı: avatar 52, isim 17/800, telefon, sağda "%75" komisyon rozeti; hizmet rozetleri (accentSoft); "Yetkiler" listesi (✓ accent / ✕ muted); yaklaşan izin satırı (warning ikon kutusu + "18 Ara Cuma · 12:00–14:00" + "İzinli · Banka"); en altta "Düzenle ›".
- Liste sonunda kesikli "Yeni çalışan ekle" butonu.

### 4.10 Çizilmeyen ekranlar — aynı kurallarla
- **Şifremi unuttum:** ScreenHeader + açıklama + Segmented (Müşteri/İşletme) + E-posta + "Kod gönder". Sonra 6 haneli kod ekranı (6 ayrı 52 px kutu) ve yeni şifre ekranı.
- **Harita:** tam ekran harita; üstte yüzen `Card` içinde "Yakınımdaki işletmeler", mesafe `Chip`'leri (2/5/10/25/50 km) ve konum butonu. Altta yatay kaydırılan `BusinessCard`'lar. Sonuç yoksa `EmptyState`.
- **Favoriler:** başlık + `BusinessCard` listesi; boşsa EmptyState ("Beğendiğin işletmeleri kalple kaydet").
- **Profil:** başlık, kullanıcı kartı (avatar + ad + e-posta + telefon), "Görünüm" Segmented (Sistem/Açık/Koyu), bilgi formu, Kaydet. İşletme sahibiyse üstte "İşletme moduna geç" kartı.
- **Hizmet ekle/düzenle, Gider ekle, Çalışan formu, İşletme bilgileri, Çalışma saatleri, Haritadaki konum, Şifre değiştir:** ScreenHeader + TextField'lar + Chip seçimleri (süre: 15/30/45/60/90/120 dk; gider kategorisi: Kira/Malzeme/Fatura/Maaş/Vergi/Diğer) + `BottomActionBar` içinde kaydet butonu. Silme butonu en altta `danger` varyantında.
- **İşletme sekmesi (ayarlar):** `ListGroup` satırları (ikon kutusu + başlık + alt açıklama + chevron). "Çıkış yap" danger satır. Geliştirici bilgisi ("API: http://localhost…") sadece `__DEV__` modunda görünür.

---

## 5. Randevu durumları → rozet eşlemesi

API'deki durum alanını (enum adları projedekiyle eşleştir) şu şekilde göster:

| Durum | Etiket | Açık tema | Koyu tema |
|---|---|---|---|
| Pending | Onay bekliyor | warningBg / warningText | warningBg / warningText |
| Approved | Onaylandı | accentSoft / accentSoftText | accentSoft / accentSoftText |
| Completed | Tamamlandı | infoBg / infoText | infoBg / infoText |
| Cancelled / Rejected | İptal edildi / Reddedildi | dangerBg / dangerText | dangerBg / dangerText |
| NoShow | Gelmedi | neutralBg / neutralText | neutralBg / neutralText |

---

## 6. Uygulama sırası

Her aşamadan sonra uygulamayı çalıştır, TypeScript hatası kalmadığından emin ol ve kısa özet ver.

1. **Altyapı:** `src/theme/tokens.ts`, `ThemeProvider`, `useTheme`, font yükleme, `lucide-react-native` kurulumu.
2. **UI bileşenleri:** Bölüm 3'teki bileşenler. Mümkünse `src/screens/_Showcase.tsx` adında geliştirme ekranında hepsini göster.
3. **Müşteri akışı:** Giriş → Kayıt → Keşfet → İşletme detayı → Randevu al → Randevularım. Mevcut API çağrıları ve state yönetimi **korunur**, sadece görünüm değişir.
4. **İşletme akışı:** Randevular (takvim) → Kasa → Ekip → Hizmetler → İşletme ayarları.
5. **Kalan ekranlar:** Bölüm 4.10.
6. **Temizlik:** eski gradyan bileşenlerini, kullanılmayan stil dosyalarını ve sabit renk değerlerini kaldır. `grep` ile `#` ile başlayan renk değerlerini ara; `tokens.ts` dışında kalmamalı.

## 7. Kabul kriterleri

- `tokens.ts` dışında sabit hex renk yok; `fontSize` değerleri `type` üzerinden geliyor.
- Hiçbir ekranda `LinearGradient` yok.
- Tüm dokunulabilir öğeler en az 44×44, ikon butonlarında `accessibilityLabel` var.
- Açık ve koyu temada her ekran okunaklı; tema değiştirince anında güncelleniyor.
- iPhone SE (375×667) boyutunda içerik taşmıyor; uzun ekranlar `ScrollView` içinde, alt bar sabit.
- Türkçe karakterler (ç, ğ, ı, İ, ö, ş, ü) fontta doğru görünüyor.

## 8. Yapılmayacaklar

- Mor/mavi gradyan, gölgeli "glow" butonlar, renkli başlık bandı.
- Ekran içinde yeni renk uydurmak; gerekiyorsa önce `tokens.ts`'e eklenir.
- Durumu sadece renkle anlatmak.
- API sözleşmesini veya iş mantığını tasarım değişikliği için değiştirmek (gerekirse önce sor).
