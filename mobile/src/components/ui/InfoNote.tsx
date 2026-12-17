import { Info } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { radius, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon } from './Icon';

export function InfoNote({ children }: { children: string }) {
  const { colors, scheme } = useTheme();
  return (
    <View style={[styles.box, { backgroundColor: scheme === 'dark' ? colors.surface : colors.surfaceAlt }]}>
      <Icon icon={Info} color={colors.textSecondary} />
      <AppText variant="note" color={colors.textSecondary} style={styles.text}>
        {children}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  box: { flexDirection: 'row', gap: 10, borderRadius: radius.input, padding: 14 },
  text: { flex: 1 },
});
