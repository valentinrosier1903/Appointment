import { Image } from 'expo-image';
import { StyleSheet, View } from 'react-native';

import { radius, useTheme, type TypeVariant } from '@/theme';
import { AppText } from './AppText';

export type AvatarSize = 24 | 40 | 48 | 52 | 64 | 72;

const TEXT: Record<AvatarSize, TypeVariant> = { 24: 'tabActive', 40: 'buttonSm', 48: 'button', 52: 'section', 64: 'stat', 72: 'titleSm' };

function initials(name: string, max: number) {
  const parts = name.split(' ').filter(Boolean).slice(0, max);
  return parts.map((p) => p[0].toLocaleUpperCase('tr-TR')).join('') || '?';
}

export function Avatar({
  name,
  size = 48,
  shape = 'circle',
  tone = 'soft',
  imageUrl,
}: {
  name: string;
  size?: AvatarSize;
  /** Kare: işletme, yuvarlak: kişi. */
  shape?: 'circle' | 'square';
  tone?: 'soft' | 'accent' | 'neutral';
  imageUrl?: string | null;
}) {
  const { colors } = useTheme();
  const look = {
    soft: { bg: colors.accentSoft, fg: colors.accentSoftText },
    accent: { bg: colors.accent, fg: colors.onAccent },
    neutral: { bg: colors.neutralBg, fg: colors.neutralText },
  }[tone];
  const borderRadius = shape === 'circle' ? radius.pill : size >= 64 ? radius.card : 16;
  return (
    <View style={[styles.box, { width: size, height: size, borderRadius, backgroundColor: look.bg }]}>
      {imageUrl ? (
        <Image source={imageUrl} style={StyleSheet.absoluteFill} contentFit="cover" />
      ) : (
        <AppText variant={TEXT[size]} color={look.fg} allowFontScaling={false}>
          {initials(name, size === 24 ? 1 : 2)}
        </AppText>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  box: { alignItems: 'center', justifyContent: 'center', overflow: 'hidden' },
});
