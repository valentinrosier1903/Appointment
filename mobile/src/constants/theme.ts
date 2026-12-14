import { Platform } from 'react-native';

const brand = {
  primary: '#4F46E5',
  primaryDark: '#4338CA',
};

export const Colors = {
  light: {
    ...brand,
    text: '#0F172A',
    textSecondary: '#64748B',
    background: '#F8FAFC',
    card: '#FFFFFF',
    border: '#E2E8F0',
    primarySoft: '#EEF2FF',
    onPrimary: '#FFFFFF',
    success: '#15803D',
    successSoft: '#DCFCE7',
    warning: '#B45309',
    warningSoft: '#FEF3C7',
    danger: '#DC2626',
    dangerSoft: '#FEE2E2',
    muted: '#F1F5F9',
  },
  dark: {
    ...brand,
    primary: '#818CF8',
    text: '#F1F5F9',
    textSecondary: '#94A3B8',
    background: '#0B1120',
    card: '#151E32',
    border: '#253049',
    primarySoft: '#1E1B4B',
    onPrimary: '#0B1120',
    success: '#4ADE80',
    successSoft: '#14361F',
    warning: '#FBBF24',
    warningSoft: '#3B2A0B',
    danger: '#F87171',
    dangerSoft: '#3B1414',
    muted: '#1C2740',
  },
} as const;

export type ThemeColors = { [K in keyof typeof Colors.light]: string };

export const Spacing = {
  xs: 4,
  sm: 8,
  md: 12,
  lg: 16,
  xl: 24,
  xxl: 32,
} as const;

export const Radius = {
  sm: 8,
  md: 12,
  lg: 16,
  pill: 999,
} as const;

export const MaxContentWidth = 640;

export const Fonts = Platform.select({
  ios: { sans: 'system-ui', rounded: 'ui-rounded' },
  default: { sans: 'normal', rounded: 'normal' },
});
