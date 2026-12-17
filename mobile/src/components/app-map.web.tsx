import { MapPin } from 'lucide-react-native';
import { useState } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';
import type { AppMapProps } from './app-map.types';
import { AppText, Icon } from './ui';

export type { AppMapProps, MapPoint } from './app-map.types';

/**
 * Web önizlemesi: react-native-maps tarayıcıda çalışmadığı için noktaları
 * ölçekli, şematik bir zemine yerleştirir. Gerçek harita iOS/Android uygulamasında görünür.
 */
export function AppMap({ center, radiusKm = 5, points = [], selectedId, onSelect, userLocation, onPick, pin, bottomInset = 0, style }: AppMapProps) {
  const { colors } = useTheme();
  const [size, setSize] = useState({ width: 0, height: 0 });

  const latSpan = (radiusKm * 2.4) / 111;
  const lngSpan = (latSpan / Math.max(0.2, Math.cos((center.latitude * Math.PI) / 180))) * (size.height ? size.width / size.height : 1);
  const project = (p: { latitude: number; longitude: number }) => ({
    left: ((p.longitude - (center.longitude - lngSpan / 2)) / lngSpan) * size.width,
    top: ((center.latitude + latSpan / 2 - p.latitude) / latSpan) * size.height,
  });
  const inside = (pos: { left: number; top: number }) => pos.left >= 0 && pos.left <= size.width && pos.top >= 0 && pos.top <= size.height;

  const grid = 48;
  const lines = size.width ? { v: Math.ceil(size.width / grid), h: Math.ceil(size.height / grid) } : { v: 0, h: 0 };

  return (
    <Pressable
      style={[{ flex: 1, backgroundColor: colors.surfaceAlt, overflow: 'hidden', cursor: onPick ? 'pointer' : 'auto' }, style]}
      onLayout={(e) => setSize({ width: e.nativeEvent.layout.width, height: e.nativeEvent.layout.height })}
      onPress={
        onPick
          ? (e) => {
              const { locationX, locationY } = e.nativeEvent;
              onPick({
                latitude: center.latitude + latSpan / 2 - (locationY / size.height) * latSpan,
                longitude: center.longitude - lngSpan / 2 + (locationX / size.width) * lngSpan,
              });
            }
          : undefined
      }>
      {Array.from({ length: lines.v }, (_, i) => (
        <View key={`v${i}`} pointerEvents="none" style={{ position: 'absolute', top: 0, bottom: 0, left: i * grid, width: StyleSheet.hairlineWidth, backgroundColor: colors.border }} />
      ))}
      {Array.from({ length: lines.h }, (_, i) => (
        <View key={`h${i}`} pointerEvents="none" style={{ position: 'absolute', left: 0, right: 0, top: i * grid, height: StyleSheet.hairlineWidth, backgroundColor: colors.border }} />
      ))}

      {size.width > 0 && userLocation && inside(project(userLocation)) ? (
        <View pointerEvents="none" style={[styles.user, { ...project(userLocation), backgroundColor: colors.infoText, borderColor: colors.surface, boxShadow: `0 0 0 6px ${colors.infoBg}` }]} />
      ) : null}

      {size.width > 0
        ? points.map((p) => {
            const pos = project(p);
            if (!inside(pos)) return null;
            const selected = p.id === selectedId;
            return (
              <Pressable key={p.id} onPress={() => onSelect?.(p.id)} accessibilityLabel={p.title} style={[styles.marker, { left: pos.left, top: pos.top, zIndex: selected ? 2 : 1 }]}>
                <Icon icon={MapPin} size={selected ? 40 : 32} color={colors.surface} fill={selected ? colors.favorite : colors.accent} />
                {selected ? (
                  <View style={[styles.label, { backgroundColor: colors.surface, borderColor: colors.border }]}>
                    <AppText variant="badge" numberOfLines={1}>
                      {p.title}
                    </AppText>
                  </View>
                ) : null}
              </Pressable>
            );
          })
        : null}

      {size.width > 0 && pin ? (
        <View pointerEvents="none" style={[styles.marker, project(pin)]}>
          <Icon icon={MapPin} size={40} color={colors.surface} fill={colors.accent} />
        </View>
      ) : null}

      <View pointerEvents="none" style={[styles.note, { backgroundColor: colors.surface, borderColor: colors.border, bottom: 8 + bottomInset }]}>
        <AppText variant="tab" color={colors.textMuted}>
          Web önizlemesi · gerçek harita mobil uygulamada
        </AppText>
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  // İğnenin ucu koordinata gelsin diye sola/yukarı kaydırılır.
  marker: { position: 'absolute', alignItems: 'center', transform: [{ translateX: '-50%' }, { translateY: '-100%' }] },
  label: { position: 'absolute', top: -24, paddingHorizontal: 8, paddingVertical: 3, borderRadius: radius.sm, borderWidth: StyleSheet.hairlineWidth, maxWidth: 180 },
  user: { position: 'absolute', width: 18, height: 18, borderRadius: 9, marginLeft: -9, marginTop: -9, borderWidth: 3 },
  note: { position: 'absolute', left: 8, bottom: 8, flexDirection: 'row', alignItems: 'center', gap: 4, paddingHorizontal: spacing.xs, paddingVertical: spacing.xxs, borderRadius: radius.pill, borderWidth: StyleSheet.hairlineWidth },
});
