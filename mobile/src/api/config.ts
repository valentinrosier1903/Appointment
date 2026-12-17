import Constants from 'expo-constants';
import { Platform } from 'react-native';

const API_PORT = 5234;

/**
 * API adresi:
 * 1. EXPO_PUBLIC_API_URL tanımlıysa o kullanılır (örn. https://api.ornek.com).
 * 2. Geliştirmede Expo sunucusunun çalıştığı bilgisayarın IP'si kullanılır; böylece
 *    Expo Go ile telefondan açınca API'ye aynı ağ üzerinden ulaşılır.
 * 3. Geliştirmede tarayıcıda sayfanın açıldığı adres kullanılır; http://192.168.1.20:8081 ile
 *    telefonun tarayıcısından açınca da API'ye ulaşılır.
 * 4. Android emülatöründe 10.0.2.2, diğer durumlarda localhost.
 */
function resolveApiUrl(): string {
  const fromEnv = process.env.EXPO_PUBLIC_API_URL;
  if (fromEnv) return fromEnv.replace(/\/+$/, '');

  const hostUri = Constants.expoConfig?.hostUri; // "192.168.1.20:8081"
  const host = hostUri?.split(':')[0];
  if (host && host !== 'localhost' && host !== '127.0.0.1') return `http://${host}:${API_PORT}`;

  if (__DEV__ && Platform.OS === 'web' && globalThis.location?.hostname)
    return `http://${globalThis.location.hostname}:${API_PORT}`;

  if (Platform.OS === 'android') return `http://10.0.2.2:${API_PORT}`;
  return `http://localhost:${API_PORT}`;
}

export const API_URL = resolveApiUrl();
