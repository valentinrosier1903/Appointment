import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

/** 2 veya 3 seçenekli geçiş. */
export function Segmented<T extends string>({
  options,
  value,
  onChange,
}: {
  options: { value: T; label: string; icon?: LucideIcon }[];
  value: T;
  onChange: (v: T) => void;
}) {
  const { colors, scheme } = useTheme();
  return (
    <View style={[styles.track, { backgroundColor: colors.surfaceAlt }]} accessibilityRole="tablist">
      {options.map((o) => {
        const active = o.value === value;
        const fg = active ? colors.text : colors.textMuted;
        return (
          <Pressable
            key={o.value}
            onPress={() => onChange(o.value)}
            accessibilityRole="tab"
            accessibilityState={{ selected: active }}
            hitSlop={{ top: 4, bottom: 4 }}
            style={[styles.segment, active && { backgroundColor: scheme === 'dark' ? colors.border : colors.surface, boxShadow: `0 1px 3px ${colors.shadow}` }]}>
            {o.icon ? <Icon icon={o.icon} size={18} color={fg} /> : null}
            <AppText variant={active ? 'buttonSm' : 'segment'} color={fg} numberOfLines={1} style={styles.label}>
              {o.label}
            </AppText>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  track: { flexDirection: 'row', height: size.segment, padding: 4, borderRadius: radius.input },
  segment: { flex: 1, flexDirection: 'row', gap: 6, alignItems: 'center', justifyContent: 'center', paddingHorizontal: spacing.xxs, borderRadius: radius.sm },
  label: { flexShrink: 1 },
});
