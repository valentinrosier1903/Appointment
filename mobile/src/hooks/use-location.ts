import * as Location from 'expo-location';
import { useSyncExternalStore } from 'react';

export interface Coords {
  latitude: number;
  longitude: number;
}

export type LocationStatus = 'idle' | 'loading' | 'granted' | 'denied' | 'error';

interface LocationState {
  coords: Coords | null;
  status: LocationStatus;
}

/** Konum bilinmiyorken haritanın açılacağı merkez (İstanbul). */
export const DEFAULT_CENTER: Coords = { latitude: 41.0082, longitude: 28.9784 };

// Konum tüm ekranlarda ortak: haritada izin verildiyse Keşfet ve Favoriler de mesafe gösterir.
let state: LocationState = { coords: null, status: 'idle' };
const listeners = new Set<() => void>();

function setState(next: LocationState) {
  state = next;
  listeners.forEach((l) => l());
}

function subscribe(listener: () => void) {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

/** İzin ister ve geçerli konumu alır. İzin reddedilirse status 'denied' olur. */
export async function requestLocation(): Promise<Coords | null> {
  if (state.status === 'loading') return state.coords;
  setState({ ...state, status: 'loading' });
  try {
    const permission = await Location.requestForegroundPermissionsAsync();
    if (!permission.granted) {
      setState({ coords: null, status: 'denied' });
      return null;
    }
    const last = await Location.getLastKnownPositionAsync().catch(() => null);
    if (last) setState({ coords: { latitude: last.coords.latitude, longitude: last.coords.longitude }, status: 'loading' });
    const position = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.Balanced });
    const coords = { latitude: position.coords.latitude, longitude: position.coords.longitude };
    setState({ coords, status: 'granted' });
    return coords;
  } catch {
    setState({ coords: state.coords, status: state.coords ? 'granted' : 'error' });
    return state.coords;
  }
}

export function useUserLocation() {
  const snapshot = useSyncExternalStore(subscribe, () => state, () => state);
  return { ...snapshot, request: requestLocation };
}
