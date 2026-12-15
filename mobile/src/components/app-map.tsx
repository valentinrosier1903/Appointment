import { useEffect, useRef } from 'react';
import MapView, { Marker, type Region } from 'react-native-maps';

import { useAppTheme } from '@/theme/theme-context';
import type { AppMapProps } from './app-map.types';

export type { AppMapProps, MapPoint } from './app-map.types';

function toRegion(center: { latitude: number; longitude: number }, radiusKm: number): Region {
  // 1 enlem derecesi ≈ 111 km; boylam enleme göre daralır.
  const latitudeDelta = (radiusKm * 2.4) / 111;
  const longitudeDelta = latitudeDelta / Math.max(0.2, Math.cos((center.latitude * Math.PI) / 180));
  return { ...center, latitudeDelta, longitudeDelta };
}

/** Native harita (iOS: Apple Haritalar, Android: Google Haritalar). Web sürümü: app-map.web.tsx */
export function AppMap({ center, radiusKm = 5, points = [], selectedId, onSelect, userLocation, onPick, pin, interactive = true, style }: AppMapProps) {
  const { colors: c, scheme } = useAppTheme();
  const ref = useRef<MapView>(null);
  const first = useRef(true);

  useEffect(() => {
    if (first.current) {
      first.current = false;
      return;
    }
    ref.current?.animateToRegion(toRegion({ latitude: center.latitude, longitude: center.longitude }, radiusKm), 350);
  }, [center.latitude, center.longitude, radiusKm]);

  return (
    <MapView
      ref={ref}
      style={[{ flex: 1 }, style]}
      initialRegion={toRegion(center, radiusKm)}
      userInterfaceStyle={scheme}
      showsUserLocation={!!userLocation}
      showsMyLocationButton={false}
      scrollEnabled={interactive}
      zoomEnabled={interactive}
      rotateEnabled={false}
      pitchEnabled={false}
      toolbarEnabled={false}
      onPress={onPick ? (e) => onPick(e.nativeEvent.coordinate) : undefined}>
      {points.map((p) => (
        <Marker
          key={`${p.id}-${p.id === selectedId ? 's' : 'n'}`}
          coordinate={{ latitude: p.latitude, longitude: p.longitude }}
          title={p.title}
          description={p.subtitle}
          pinColor={p.id === selectedId ? c.heart : c.primaryDark}
          onPress={() => onSelect?.(p.id)}
        />
      ))}
      {pin ? <Marker coordinate={pin} pinColor={c.primaryDark} /> : null}
    </MapView>
  );
}
