import { Check } from 'lucide-react-native';
import { Pressable, StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';
import { formatDuration, formatPrice } from '@/utils/format';
import { AppText } from './AppText';
import { Icon } from './Icon';

/** ListGroup içinde kullanılan, çoklu seçilebilen hizmet satırı. */
export function ServiceRow({
  name,
  description,
  duration,
  price,
  selected,
  onPress,
}: {
  name: string;
  description?: string;
  /** Dakika */
  duration: number;
  price: number;
  selected: boolean;
  onPress: () => void;
}) {
  const { colors } = useTheme();
  return (
    <Pressable
      onPress={onPress}
      accessibilityRole="checkbox"
      accessibilityLabel={`${name}, ${formatDuration(duration)}, ${formatPrice(price)}`}
      accessibilityState={{ checked: selected }}
      style={({ pressed }) => [styles.row, selected && { backgroundColor: colors.rowSelected }, pressed && { opacity: 0.7 }]}>
      <View style={styles.text}>
        <AppText variant="cardTitle">{name}</AppText>
        {description ? (
          <AppText variant="caption" color={colors.textMuted}>
            {description}
          </AppText>
        ) : null}
        <AppText variant="caption" color={colors.textMuted}>
          {formatDuration(duration)}
        </AppText>
      </View>
      <AppText variant="rowPrice">{formatPrice(price)}</AppText>
      <View style={[styles.circle, selected ? { backgroundColor: colors.accent, borderColor: colors.accent } : { borderColor: colors.placeholder }]}>
        {selected ? <Icon icon={Check} size={16} strokeWidth={2.6} color={colors.onAccent} /> : null}
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  row: { minHeight: 68, flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: spacing.sm },
  text: { flex: 1 },
  circle: { width: 26, height: 26, borderRadius: radius.pill, borderWidth: 1.5, alignItems: 'center', justifyContent: 'center' },
});
