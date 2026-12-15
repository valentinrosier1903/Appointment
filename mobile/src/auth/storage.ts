import * as SecureStore from 'expo-secure-store';
import { Platform } from 'react-native';

/** Native'de şifreli SecureStore, web'de localStorage üzerinde basit anahtar-değer deposu. */
export function createStorage(key: string) {
  return {
    async get(): Promise<string | null> {
      if (Platform.OS === 'web') return globalThis.localStorage?.getItem(key) ?? null;
      return SecureStore.getItemAsync(key);
    },
    async set(value: string): Promise<void> {
      if (Platform.OS === 'web') {
        globalThis.localStorage?.setItem(key, value);
        return;
      }
      await SecureStore.setItemAsync(key, value);
    },
    async clear(): Promise<void> {
      if (Platform.OS === 'web') {
        globalThis.localStorage?.removeItem(key);
        return;
      }
      await SecureStore.deleteItemAsync(key);
    },
  };
}

export const sessionStorage = createStorage('randevu.session');
export const themeStorage = createStorage('randevu.theme');
