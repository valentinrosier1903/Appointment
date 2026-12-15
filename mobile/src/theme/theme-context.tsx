import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

import { themeStorage } from '@/auth/storage';
import { Colors, type ColorSchemeName, type ThemeColors } from '@/constants/theme';
import { useColorScheme as useSystemColorScheme } from '@/hooks/use-color-scheme';

export type ThemePreference = 'system' | 'light' | 'dark';

interface ThemeState {
  /** Kullanıcının seçimi. */
  preference: ThemePreference;
  /** Seçim + cihaz ayarından çıkan geçerli tema. */
  scheme: ColorSchemeName;
  colors: ThemeColors;
  setPreference: (p: ThemePreference) => void;
}

const ThemeContext = createContext<ThemeState | null>(null);

export function AppThemeProvider({ children }: { children: ReactNode }) {
  const system = useSystemColorScheme();
  const [preference, setPreferenceState] = useState<ThemePreference>('system');

  useEffect(() => {
    themeStorage
      .get()
      .then((saved) => {
        if (saved === 'light' || saved === 'dark' || saved === 'system') setPreferenceState(saved);
      })
      .catch(() => undefined);
  }, []);

  const value = useMemo<ThemeState>(() => {
    const scheme: ColorSchemeName = preference === 'system' ? (system === 'dark' ? 'dark' : 'light') : preference;
    return {
      preference,
      scheme,
      colors: Colors[scheme],
      setPreference: (p) => {
        setPreferenceState(p);
        void themeStorage.set(p);
      },
    };
  }, [preference, system]);

  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>;
}

export function useAppTheme(): ThemeState {
  const ctx = useContext(ThemeContext);
  if (!ctx) throw new Error('useAppTheme, AppThemeProvider içinde kullanılmalı.');
  return ctx;
}
