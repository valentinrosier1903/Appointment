import { Bell, CalendarCheck, CalendarClock, CalendarX, Megaphone, UserPlus } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import type { NotificationType } from '@/api';
import { Icon } from '@/components/ui';
import { radius, useTheme } from '@/theme';

export function NotificationIcon({ type }: { type: NotificationType }) {
  const { colors } = useTheme();
  const { icon, bg, fg } = {
    AppointmentRequested: { icon: CalendarClock, bg: colors.warningBg, fg: colors.warningText },
    AppointmentApproved: { icon: CalendarCheck, bg: colors.accentSoft, fg: colors.accentSoftText },
    AppointmentCancelled: { icon: CalendarX, bg: colors.dangerBg, fg: colors.dangerText },
    Announcement: { icon: Megaphone, bg: colors.infoBg, fg: colors.infoText },
    EmployeeInvite: { icon: UserPlus, bg: colors.accentSoft, fg: colors.accentSoftText },
    General: { icon: Bell, bg: colors.neutralBg, fg: colors.neutralText },
  }[type];
  return (
    <View style={[styles.box, { backgroundColor: bg }]}>
      <Icon icon={icon} color={fg} />
    </View>
  );
}

const styles = StyleSheet.create({
  box: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
});
