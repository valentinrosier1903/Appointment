import { ChevronLeft } from 'lucide-react-native';
import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';

import { spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { IconButton, type IconButtonProps } from './IconButton';

type Action = Pick<IconButtonProps, 'icon' | 'label' | 'onPress' | 'color' | 'filled' | 'dot'>;

export function ScreenHeader({
  title,
  subtitle,
  small,
  onBack,
  actions,
  right,
}: {
  title?: string;
  subtitle?: string;
  /** Detay ve form ekranlarındaki 20/800 başlık. */
  small?: boolean;
  onBack?: () => void;
  /** Sağda en fazla iki ikon butonu. */
  actions?: readonly [Action] | readonly [Action, Action];
  /** İkon yerine metinli buton gerektiğinde (ör. "+ Gider"). */
  right?: ReactNode;
}) {
  const { colors } = useTheme();
  const back = onBack ? <IconButton icon={ChevronLeft} label="Geri" onPress={onBack} /> : null;
  const trailing =
    actions || right ? (
      <View style={styles.row}>
        {actions?.map((a) => <IconButton key={a.label} {...a} />)}
        {right}
      </View>
    ) : null;
  const heading = (
    <View style={styles.heading}>
      {title ? (
        <AppText variant={small ? 'header' : 'title'} accessibilityRole="header">
          {title}
        </AppText>
      ) : null}
      {subtitle ? (
        <AppText variant="caption" color={colors.textMuted}>
          {subtitle}
        </AppText>
      ) : null}
    </View>
  );

  // Büyük başlık geri butonuyla aynı satıra sığmaz; altına iner.
  if (back && !small) {
    return (
      <View style={styles.container}>
        <View style={styles.bar}>
          {back}
          {trailing}
        </View>
        {title || subtitle ? <View style={styles.below}>{heading}</View> : null}
      </View>
    );
  }
  return (
    <View style={[styles.container, styles.line]}>
      {back}
      {heading}
      {trailing}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { marginBottom: spacing.lg },
  line: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  bar: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' },
  below: { flexDirection: 'row', marginTop: spacing.md },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  heading: { flex: 1, gap: 2 },
});
