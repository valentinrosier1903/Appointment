import type { StyleProp, ViewStyle } from 'react-native';

import type { Coords } from '@/hooks/use-location';

export interface MapPoint extends Coords {
  id: number;
  title: string;
  subtitle?: string;
}

export interface AppMapProps {
  /** Haritanın ortalanacağı nokta. Değiştiğinde harita oraya kayar. */
  center: Coords;
  /** Görünen alanın yaklaşık yarıçapı (km). */
  radiusKm?: number;
  points?: MapPoint[];
  selectedId?: number | null;
  onSelect?: (id: number) => void;
  /** Kullanıcının konumu (mavi nokta). */
  userLocation?: Coords | null;
  /** Verilirse haritaya dokunmak bu noktayı seçer (işletme konumu belirleme). */
  onPick?: (coords: Coords) => void;
  /** Seçilmiş / gösterilecek tek nokta (iğne). */
  pin?: Coords | null;
  /** false ise harita kaydırılamaz (önizleme). */
  interactive?: boolean;
  /** Haritanın altını kaplayan içerik varsa (ör. kart şeridi) bilgi notunu bu kadar yukarı taşır. */
  bottomInset?: number;
  style?: StyleProp<ViewStyle>;
}
