import { Pressable, StyleSheet, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

export function TabBar({
  items,
  activeKey,
  onPress,
}: {
  items: { key: string; label: string; icon: LucideIcon }[];
  activeKey: string;
  onPress: (key: string) => void;
}) {
  const { colors } = useTheme();
  const insets = useSafeAreaInsets();
  return (
    <View
      accessibilityRole="tablist"
      style={[styles.bar, { backgroundColor: colors.tabBar, borderTopColor: colors.border, minHeight: Math.max(size.tabBar, 64 + insets.bottom), paddingBottom: insets.bottom }]}>
      {items.map((item) => {
        const active = item.key === activeKey;
        const fg = active ? colors.accent : colors.textMuted;
        return (
          <Pressable
            key={item.key}
            onPress={() => onPress(item.key)}
            accessibilityRole="tab"
            accessibilityLabel={item.label}
            accessibilityState={{ selected: active }}
            style={styles.item}>
            <View style={[styles.pill, active && { backgroundColor: colors.accentSoft }]}>
              <Icon icon={item.icon} color={fg} />
            </View>
            <AppText variant={active ? 'tabActive' : 'tab'} color={fg} numberOfLines={1}>
              {item.label}
            </AppText>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  bar: { flexDirection: 'row', borderTopWidth: 1, paddingTop: spacing.xs },
  item: { flex: 1, alignItems: 'center', gap: spacing.xxs, minHeight: size.iconButton },
  pill: { width: 52, height: 30, borderRadius: radius.pill, alignItems: 'center', justifyContent: 'center' },
});
