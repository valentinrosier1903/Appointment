import AsyncStorage from '@react-native-async-storage/async-storage';
import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

import { themeStorage } from '@/auth/storage';
import { useColorScheme } from '@/hooks/use-color-scheme';
import { palette, type ColorSchemeName, type Palette } from './tokens';

export type ThemePreference = 'system' | 'light' | 'dark';
export type ThemeMode = 'customer' | 'business';

const STORAGE_KEY = 'randevu.theme.preference';

/** Kullanıcı hiç seçim yapmadıysa kullanılan tema. */
const DEFAULT_SCHEME: Record<ThemeMode, ColorSchemeName> = { customer: 'light', business: 'dark' };

interface ThemeState {
  colors: Palette;
  /** Ekranda geçerli olan tema. */
  scheme: ColorSchemeName;
  mode: ThemeMode;
  /** Profildeki seçim; hiç seçim yapılmadıysa 'system'. */
  preference: ThemePreference;
  /** Kullanıcı henüz seçim yapmadı, modun varsayılan teması kullanılıyor. */
  isModeDefault: boolean;
  /** Kayıtlı tercih okundu (açılışta yanlış tema parlamasın diye beklenir). */
  isReady: boolean;
  setPreference: (p: ThemePreference) => void;
}

const ThemeContext = createContext<ThemeState | null>(null);

const isPreference = (v: string | null): v is ThemePreference => v === 'system' || v === 'light' || v === 'dark';

async function readPreference(): Promise<ThemePreference | null> {
  const saved = await AsyncStorage.getItem(STORAGE_KEY);
  if (isPreference(saved)) return saved;
  // Önceki sürüm tercihi SecureStore'da saklıyordu.
  const previous = await themeStorage.get();
  return isPreference(previous) ? previous : null;
}

export function ThemeProvider({ mode, children }: { mode: ThemeMode; children: ReactNode }) {
  const device = useColorScheme();
  const [chosen, setChosen] = useState<ThemePreference | null>(null);
  const [isReady, setIsReady] = useState(false);

  useEffect(() => {
    readPreference()
      .then((saved) => setChosen((current) => current ?? saved))
      .catch(() => undefined)
      .finally(() => setIsReady(true));
  }, []);

  const setPreference = useCallback((p: ThemePreference) => {
    setChosen(p);
    AsyncStorage.setItem(STORAGE_KEY, p).catch(() => undefined);
  }, []);

  const value = useMemo<ThemeState>(() => {
    let scheme: ColorSchemeName;
    if (chosen === 'light' || chosen === 'dark') scheme = chosen;
    else if (chosen === 'system' && (device === 'light' || device === 'dark')) scheme = device;
    else scheme = DEFAULT_SCHEME[mode];

    return {
      colors: palette[scheme],
      scheme,
      mode,
      preference: chosen ?? 'system',
      isModeDefault: chosen === null,
      isReady,
      setPreference,
    };
  }, [chosen, device, mode, isReady, setPreference]);

  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>;
}

export function useTheme(): ThemeState {
  const ctx = useContext(ThemeContext);
  if (!ctx) throw new Error('useTheme, ThemeProvider içinde kullanılmalı.');
  return ctx;
}
