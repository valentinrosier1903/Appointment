import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';

import { font, radius, size, spacing, type, useTheme } from '@/theme';
import { AppText } from './AppText';

/** TextField ve PhoneField'ın ortak etiketi, kutusu ve hata satırı. */
export function Field({
  label,
  error,
  focused,
  multiline,
  children,
}: {
  label?: string;
  error?: string;
  focused: boolean;
  multiline?: boolean;
  children: ReactNode;
}) {
  const { colors } = useTheme();
  return (
    <View>
      {label ? (
        <AppText variant="label" color={colors.textSecondary} style={styles.label}>
          {label}
        </AppText>
      ) : null}
      <View
        style={[
          styles.box,
          multiline && styles.multiline,
          { backgroundColor: colors.surface, borderColor: error ? colors.dangerText : focused ? colors.accent : colors.border },
          focused && { borderWidth: 1.5, boxShadow: `0 0 0 4px ${error ? colors.dangerBg : colors.accentSoft}` },
        ]}>
        {children}
      </View>
      {error ? (
        <AppText variant="caption" color={colors.dangerText} style={styles.error} accessibilityLiveRegion="polite">
          {error}
        </AppText>
      ) : null}
    </View>
  );
}

export const fieldStyles = StyleSheet.create({
  // lineHeight verilmez: iOS'ta tek satırlık TextInput metnini dikeyde kaydırır.
  input: {
    flex: 1,
    alignSelf: 'stretch',
    fontFamily: font.medium,
    fontSize: type.body.fontSize,
    paddingVertical: 0,
    paddingHorizontal: 0,
    // Chrome "auto" biçimli çerçevede genişliği yok sayar; bu yüzden biçim de verilir.
    outlineStyle: 'solid',
    outlineWidth: 0,
  },
});

const styles = StyleSheet.create({
  label: { marginBottom: spacing.xs },
  box: {
    minHeight: size.input,
    borderRadius: radius.input,
    borderWidth: 1,
    paddingHorizontal: spacing.md,
    flexDirection: 'row',
    alignItems: 'center',
    gap: spacing.sm,
  },
  multiline: { minHeight: size.input * 2, alignItems: 'flex-start', paddingVertical: spacing.sm },
  error: { marginTop: 6 },
});
