import { ChevronRight } from 'lucide-react-native';
import { Children, Fragment, type ReactNode } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Card } from './Card';
import { Icon, type LucideIcon } from './Icon';

/** Satırları tek kartta toplar, aralarına çizgi koyar. */
export function ListGroup({ children }: { children: ReactNode }) {
  const { colors } = useTheme();
  return (
    <Card style={styles.group}>
      {Children.toArray(children).map((child, i) => (
        <Fragment key={i}>
          {i > 0 ? <View style={[styles.divider, { backgroundColor: colors.divider }]} /> : null}
          {child}
        </Fragment>
      ))}
    </Card>
  );
}

export function ListRow({
  icon,
  title,
  subtitle,
  right,
  onPress,
  danger,
  children,
}: {
  icon?: LucideIcon;
  title: string;
  subtitle?: string;
  /** Verilmezse dokunulabilir satırda ok gösterilir. */
  right?: ReactNode;
  onPress?: () => void;
  danger?: boolean;
  /** Alt açıklamanın altına eklenen içerik (ör. uyarı). */
  children?: ReactNode;
}) {
  const { colors } = useTheme();
  const fg = danger ? colors.dangerText : colors.text;
  const content = (
    <>
      {icon ? (
        <View style={[styles.icon, { backgroundColor: danger ? colors.dangerBg : colors.surfaceAlt }]}>
          <Icon icon={icon} color={fg} />
        </View>
      ) : null}
      <View style={styles.text}>
        <AppText variant="cardTitle" color={fg}>
          {title}
        </AppText>
        {subtitle ? (
          <AppText variant="caption" color={colors.textMuted}>
            {subtitle}
          </AppText>
        ) : null}
        {children}
      </View>
      {right ?? (onPress && !danger ? <Icon icon={ChevronRight} color={colors.textMuted} /> : null)}
    </>
  );
  if (!onPress) return <View style={styles.row}>{content}</View>;
  return (
    <Pressable onPress={onPress} accessibilityRole="button" style={({ pressed }) => [styles.row, pressed && { backgroundColor: colors.surfaceAlt }]}>
      {content}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  group: { padding: 0, overflow: 'hidden' },
  divider: { height: 1, marginHorizontal: spacing.md },
  row: { minHeight: size.input, flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: 10 },
  icon: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
  text: { flex: 1 },
});
