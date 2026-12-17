import { X } from 'lucide-react-native';
import { useEffect } from 'react';
import { Platform, Pressable, StyleSheet, View } from 'react-native';
import Animated, { FadeInUp } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { FullWindowOverlay } from 'react-native-screens';

import type { AppNotification } from '@/api';
import { AppText, IconButton } from '@/components/ui';
import { radius, size, spacing, useTheme } from '@/theme';
import { NotificationIcon } from './NotificationIcon';

const VISIBLE_MS = 7000;

/** Uygulama açıkken gelen bildirim: her ekranın üstünde birkaç saniye görünür, dokununca ilgili ekranı açar. */
export function NotificationBanner({ notification: n, onPress, onClose }: { notification: AppNotification; onPress: () => void; onClose: () => void }) {
  const { colors } = useTheme();
  const { top } = useSafeAreaInsets();

  useEffect(() => {
    const timer = setTimeout(onClose, VISIBLE_MS);
    return () => clearTimeout(timer);
  }, [onClose]);

  const content = (
    <View style={[styles.overlay, { top: top + spacing.xs }]} pointerEvents="box-none">
      <Animated.View entering={FadeInUp.duration(250)} style={[styles.card, { backgroundColor: colors.surface, borderColor: colors.border, shadowColor: colors.text }]}>
        <Pressable
          onPress={onPress}
          accessibilityRole="button"
          accessibilityLabel={`Yeni bildirim: ${n.title}. ${n.body}`}
          accessibilityLiveRegion="assertive"
          style={({ pressed }) => [styles.body, pressed && { opacity: 0.7 }]}>
          <NotificationIcon type={n.type} />
          <View style={styles.fill}>
            <AppText variant="cardTitle" numberOfLines={1}>
              {n.title}
            </AppText>
            <AppText variant="note" color={colors.textSecondary} numberOfLines={2}>
              {n.body}
            </AppText>
          </View>
        </Pressable>
        <IconButton plain icon={X} label="Bildirimi kapat" color={colors.textMuted} onPress={onClose} />
      </Animated.View>
    </View>
  );
  // iOS'ta alttan açılan formlar kök görünümün üstündedir; bildirim onların da üstünde durmalı.
  return Platform.OS === 'ios' ? <FullWindowOverlay>{content}</FullWindowOverlay> : content;
}

const styles = StyleSheet.create({
  overlay: { position: 'absolute', left: 0, right: 0, alignItems: 'center', paddingHorizontal: spacing.sm, zIndex: 1000 },
  card: {
    width: '100%',
    maxWidth: size.maxContent,
    flexDirection: 'row',
    alignItems: 'center',
    borderWidth: 1,
    borderRadius: radius.card,
    shadowOpacity: 0.18,
    shadowRadius: 16,
    shadowOffset: { width: 0, height: 6 },
    elevation: 10,
  },
  body: { flex: 1, flexDirection: 'row', alignItems: 'center', gap: spacing.sm, padding: 14, paddingRight: 0 },
  fill: { flex: 1 },
});
