import { useState } from 'react';
import { StyleSheet, TextInput, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

/** Tek kullanımlık kod: kutular yalnızca gösterimdir, girişi üstteki görünmez alan alır (yapıştırma ve SMS/e-posta doldurma çalışır). */
export function CodeField({ label, value, onChange, length = 6, autoFocus }: { label: string; value: string; onChange: (digits: string) => void; length?: number; autoFocus?: boolean }) {
  const { colors, scheme } = useTheme();
  const [focused, setFocused] = useState(false);
  const active = Math.min(value.length, length - 1);
  return (
    <View style={styles.row}>
      {Array.from({ length }, (_, i) => {
        const on = focused && i === active;
        return (
          <View
            key={i}
            style={[
              styles.box,
              { backgroundColor: colors.surface, borderColor: on ? colors.accent : colors.border },
              on && { borderWidth: 1.5, boxShadow: `0 0 0 3px ${colors.accentSoft}` },
            ]}>
            <AppText variant="stat">{value[i] ?? ''}</AppText>
          </View>
        );
      })}
      <TextInput
        accessibilityLabel={label}
        value={value}
        onChangeText={(v) => onChange(v.replace(/\D/g, '').slice(0, length))}
        keyboardType="number-pad"
        keyboardAppearance={scheme}
        autoComplete="one-time-code"
        textContentType="oneTimeCode"
        autoFocus={autoFocus}
        caretHidden
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        style={styles.input}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', gap: spacing.xxs, justifyContent: 'space-between' },
  box: { flex: 1, maxWidth: size.input, height: size.input, borderRadius: radius.input, borderWidth: 1, alignItems: 'center', justifyContent: 'center' },
  // Tam saydam alan iOS'ta dokunma almaz; bu yüzden 0 değil.
  input: { ...StyleSheet.absoluteFill, opacity: 0.02, outlineStyle: 'solid', outlineWidth: 0 },
});
