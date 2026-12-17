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
    rowSelected: '#F2F8F5',    // seçili hizmet satırı
    overlay: 'rgba(22, 24, 29, 0.45)',
    shadow: 'rgba(22, 24, 29, 0.08)',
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
    rowSelected: '#173A2F',
    overlay: 'rgba(0, 0, 0, 0.6)',
    shadow: 'rgba(0, 0, 0, 0.3)',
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
  // Bileşen kataloğunda (Bölüm 3) geçen ek boyutlar
  dateTitle:    { fontFamily: font.extrabold, fontSize: 26, lineHeight: 32, letterSpacing: -0.6 },
  header:       { fontFamily: font.extrabold, fontSize: 20, lineHeight: 26, letterSpacing: -0.4 },
  stat:         { fontFamily: font.extrabold, fontSize: 22, lineHeight: 28, letterSpacing: -0.4 },
  button:       { fontFamily: font.bold,      fontSize: 16, lineHeight: 22 },
  buttonSm:     { fontFamily: font.bold,      fontSize: 14, lineHeight: 20 },
  segment:      { fontFamily: font.semibold,  fontSize: 14, lineHeight: 20 },
  rowPrice:     { fontFamily: font.extrabold, fontSize: 15, lineHeight: 22 },
  noteStrong:   { fontFamily: font.bold,      fontSize: 13, lineHeight: 19 },
  note:         { fontFamily: font.medium,    fontSize: 13, lineHeight: 19 },
  small:        { fontFamily: font.medium,    fontSize: 12, lineHeight: 16 },
  smallStrong:  { fontFamily: font.semibold,  fontSize: 12, lineHeight: 16 },
  tabActive:    { fontFamily: font.bold,      fontSize: 11, lineHeight: 14 },
} as const;

export const size = {
  input: 52, button: 54, buttonSm: 44, chip: 40, segment: 48, tabBar: 84, iconButton: 44, icon: 20,
  maxContent: 640,           // web ve tablette içerik genişliği
} as const;

/** Üçüncü taraf logolarının resmi renkleri; arayüz rengi olarak kullanılmaz. */
export const brand = {
  googleBlue: '#4285F4', googleGreen: '#34A853', googleYellow: '#FBBC05', googleRed: '#EA4335',
  facebook: '#1877F2',
} as const;

export type ColorSchemeName = keyof typeof palette;

/** Her iki temada da bulunan renkler + yalnızca koyu temada tanımlı kenarlıklar. */
export type Palette = { readonly [K in keyof typeof palette.light]: string } & {
  readonly warningBorder?: string;
  readonly dangerBorder?: string;
};

export type TypeVariant = keyof typeof type;
