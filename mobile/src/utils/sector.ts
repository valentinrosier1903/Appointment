export function formatDistance(km?: number | null): string | null {
  if (km === undefined || km === null) return null;
  if (km < 1) return `${Math.max(50, Math.round((km * 1000) / 50) * 50)} m`;
  return `${km.toLocaleString('tr-TR', { maximumFractionDigits: km < 10 ? 1 : 0 })} km`;
}
