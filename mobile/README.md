# Randevu – Mobil

Expo (SDK 58) + Expo Router + TypeScript. Kurulum ve çalıştırma için kök dizindeki `README.md`'ye bakın.

```
src/
  api/          API istemcisi, tipler (backend DTO'larıyla birebir)
  auth/         Oturum (SecureStore / web'de localStorage)
  app/
    (auth)/     Giriş, kayıt
    (customer)/ Müşteri sekmeleri, işletme detayı, randevu alma
    (business)/ İşletme sekmeleri ve yönetim formları
  components/   Ortak UI bileşenleri
  hooks/ utils/ constants/
```

Kontroller:

```bash
npx tsc --noEmit
```

```bash
npx expo lint
```
