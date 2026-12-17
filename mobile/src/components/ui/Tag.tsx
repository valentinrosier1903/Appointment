import { StyleSheet, View } from 'react-native';

import { radius, useTheme } from '@/theme';
import { AppText } from './AppText';

/** Durum dışı küçük etiket (hizmet adı, komisyon oranı). */
export function Tag({ label, tone = 'accent' }: { label: string; tone?: 'accent' | 'neutral' }) {
  const { colors } = useTheme();
  const look = tone === 'accent' ? { bg: colors.accentSoft, fg: colors.accentSoftText } : { bg: colors.neutralBg, fg: colors.neutralText };
  return (
    <View style={[styles.tag, { backgroundColor: look.bg }]}>
      <AppText variant="badge" color={look.fg}>
        {label}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  tag: { paddingVertical: 4, paddingHorizontal: 10, borderRadius: radius.pill, alignSelf: 'flex-start' },
});
