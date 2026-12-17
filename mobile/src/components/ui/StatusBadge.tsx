import { StyleSheet, View } from 'react-native';

import type { AppointmentStatus } from '@/api';
import { radius, useTheme, type Palette } from '@/theme';
import { STATUS_LABEL } from '@/utils/format';
import { AppText } from './AppText';

/** API bugün 'Rejected' ve 'NoShow' göndermiyor; tasarımda oldukları için rozet destekler. */
export type BadgeStatus = AppointmentStatus | 'Rejected' | 'NoShow';

const LABEL: Record<BadgeStatus, string> = { ...STATUS_LABEL, Rejected: 'Reddedildi', NoShow: 'Gelmedi' };

const TONE = {
  Pending: { bg: 'warningBg', fg: 'warningText' },
  Approved: { bg: 'accentSoft', fg: 'accentSoftText' },
  Completed: { bg: 'infoBg', fg: 'infoText' },
  Cancelled: { bg: 'dangerBg', fg: 'dangerText' },
  Rejected: { bg: 'dangerBg', fg: 'dangerText' },
  NoShow: { bg: 'neutralBg', fg: 'neutralText' },
} as const satisfies Record<BadgeStatus, { bg: keyof Palette; fg: keyof Palette }>;

export function StatusBadge({ status }: { status: BadgeStatus }) {
  const { colors } = useTheme();
  const tone = TONE[status];
  return (
    <View style={[styles.badge, { backgroundColor: colors[tone.bg] }]}>
      <AppText variant="badge" color={colors[tone.fg]} numberOfLines={1}>
        {LABEL[status]}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  badge: { paddingVertical: 4, paddingHorizontal: 10, borderRadius: radius.pill, alignSelf: 'flex-start' },
});
