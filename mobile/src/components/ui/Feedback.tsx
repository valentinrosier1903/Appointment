import { CircleAlert } from 'lucide-react-native';
import { ActivityIndicator, StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon } from './Icon';
import { TextLink } from './TextLink';

export function LoadingView() {
  const { colors } = useTheme();
  return (
    <View style={styles.loading} accessibilityLabel="Yükleniyor">
      <ActivityIndicator size="large" color={colors.accent} />
    </View>
  );
}

export function ErrorBanner({ message, onRetry }: { message: string; onRetry?: () => void }) {
  const { colors } = useTheme();
  return (
    <View accessibilityRole="alert" style={[styles.banner, { backgroundColor: colors.dangerBg, borderColor: colors.dangerBorder ?? colors.dangerBg }]}>
      <Icon icon={CircleAlert} color={colors.dangerText} />
      <AppText variant="note" color={colors.dangerText} style={styles.message}>
        {message}
      </AppText>
      {onRetry ? <TextLink title="Tekrar dene" color={colors.dangerText} onPress={onRetry} /> : null}
    </View>
  );
}

const styles = StyleSheet.create({
  loading: { flexGrow: 1, minHeight: 120, alignItems: 'center', justifyContent: 'center' },
  banner: { flexDirection: 'row', alignItems: 'center', gap: 10, borderRadius: radius.input, borderWidth: 1, paddingHorizontal: 14, paddingVertical: spacing.sm },
  message: { flex: 1 },
});
