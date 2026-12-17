import { Heart } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Avatar } from './Avatar';
import { Card } from './Card';
import { IconButton } from './IconButton';

export function BusinessCard({
  name,
  meta,
  highlight,
  imageUrl,
  isFavorite = false,
  selected,
  onPress,
  onToggleFavorite,
}: {
  name: string;
  /** "Kategori · Şehir · mesafe" */
  meta: string;
  /** Yeşil noktalı satır: "Bugün 15:30'da boş · 250 ₺'den" */
  highlight?: string;
  imageUrl?: string | null;
  isFavorite?: boolean;
  selected?: boolean;
  onPress: () => void;
  onToggleFavorite?: () => void;
}) {
  const { colors } = useTheme();
  return (
    <View>
      <Card onPress={onPress} accessibilityLabel={[name, meta, highlight].filter(Boolean).join(', ')} style={[styles.card, selected && { borderColor: colors.accent, boxShadow: `0 0 0 1px ${colors.accent}` }]}>
        <Avatar name={name} size={64} shape="square" imageUrl={imageUrl} />
        <View style={styles.body}>
          <AppText variant="button" numberOfLines={1} style={onToggleFavorite && styles.besideHeart}>
            {name}
          </AppText>
          <AppText variant="caption" color={colors.textMuted} numberOfLines={1} style={onToggleFavorite && styles.besideHeart}>
            {meta}
          </AppText>
          {highlight ? (
            <View style={styles.highlight}>
              <View style={[styles.dot, { backgroundColor: colors.accent }]} />
              <AppText variant="badge" color={colors.accent} numberOfLines={1} style={styles.shrink}>
                {highlight}
              </AppText>
            </View>
          ) : null}
        </View>
      </Card>
      {/* Kartın içinde değil üstünde: iç içe iki buton ekran okuyucuda ve web'de sorun çıkarır. */}
      {onToggleFavorite ? (
        <View style={styles.heart}>
          <IconButton
            plain
            icon={Heart}
            filled={isFavorite}
            color={isFavorite ? colors.favorite : colors.textMuted}
            label={isFavorite ? `${name}: favorilerden çıkar` : `${name}: favorilere ekle`}
            onPress={onToggleFavorite}
          />
        </View>
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flexDirection: 'row', alignItems: 'center', gap: 14, padding: 14 },
  body: { flex: 1, gap: 2 },
  besideHeart: { paddingRight: size.iconButton - spacing.sm },
  highlight: { flexDirection: 'row', alignItems: 'center', gap: 6, marginTop: spacing.xxs },
  dot: { width: 7, height: 7, borderRadius: radius.pill },
  shrink: { flexShrink: 1 },
  heart: { position: 'absolute', top: 4, right: 4 },
});
