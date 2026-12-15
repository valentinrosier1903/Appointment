import type { ThemeColors } from '@/constants/theme';
import { useAppTheme } from '@/theme/theme-context';

/** Geçerli temanın renkleri (Sistem / Açık / Koyu tercihine göre). */
export function useTheme(): ThemeColors {
  return useAppTheme().colors;
}
