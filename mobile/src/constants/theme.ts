import { Platform } from 'react-native';

/** Marka degradesi (indigo → mor). Açık ve koyu temada aynı kalır. */
export const BrandGradient = ['#4F46E5', '#7C3AED'] as const;

export const Colors = {
  light: {
    primary: '#4F46E5',
    primaryDark: '#4338CA',
    accent: '#7C3AED',
    text: '#0F172A',
    textSecondary: '#64748B',
    textMuted: '#94A3B8',
    background: '#F4F6FB',
    card: '#FFFFFF',
    elevated: '#FFFFFF',
    border: '#E4E8F1',
    primarySoft: '#EEF0FF',
    onPrimary: '#FFFFFF',
    success: '#15803D',
    successSoft: '#DCFCE7',
    warning: '#B45309',
    warningSoft: '#FEF3C7',
    danger: '#DC2626',
    dangerSoft: '#FEE2E2',
    heart: '#F43F5E',
    heartSoft: '#FFE4E9',
    muted: '#EEF1F7',
    input: '#F8FAFD',
    overlay: 'rgba(15, 23, 42, 0.45)',
    shadow: 'rgba(30, 41, 99, 0.10)',
    heroFrom: '#4F46E5',
    heroTo: '#7C3AED',
  },
  dark: {
    primary: '#8B93FF',
    primaryDark: '#6366F1',
    accent: '#A78BFA',
    text: '#F1F5F9',
    textSecondary: '#9AA7BD',
    textMuted: '#64748B',
    background: '#0A0F1E',
    card: '#131A2E',
    elevated: '#1A2340',
    border: '#232D49',
    primarySoft: '#1F2350',
    onPrimary: '#FFFFFF',
    success: '#4ADE80',
    successSoft: '#12301F',
    warning: '#FBBF24',
    warningSoft: '#3A2A0A',
    danger: '#F87171',
    dangerSoft: '#3A1517',
    heart: '#FB7185',
    heartSoft: '#3B1420',
    muted: '#1A2238',
    input: '#0F1629',
    overlay: 'rgba(0, 0, 0, 0.6)',
    shadow: 'rgba(0, 0, 0, 0.35)',
    heroFrom: '#312E81',
    heroTo: '#5B21B6',
  },
} as const;

export type ThemeColors = { [K in keyof typeof Colors.light]: string };
export type ColorSchemeName = 'light' | 'dark';

export const Spacing = {
  xs: 4,
  sm: 8,
  md: 12,
  lg: 16,
  xl: 24,
  xxl: 32,
} as const;

export const Radius = {
  sm: 10,
  md: 14,
  lg: 20,
  xl: 28,
  pill: 999,
} as const;

export const MaxContentWidth = 640;

export const Fonts = Platform.select({
  ios: { sans: 'system-ui', rounded: 'ui-rounded' },
  default: { sans: 'normal', rounded: 'normal' },
});
