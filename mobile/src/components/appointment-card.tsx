import { Ionicons } from '@expo/vector-icons';
import type { ReactNode } from 'react';
import { View } from 'react-native';

import type { Appointment } from '@/api';
import { Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import { formatDateLong, formatPrice, formatTime } from '@/utils/format';
import { AppText, Card, Row, StatusBadge } from './ui';

/** Hem müşteri hem işletme listelerinde kullanılan randevu kartı. */
export function AppointmentCard({
  appointment: a,
  perspective,
  actions,
  showDate = true,
}: {
  appointment: Appointment;
  perspective: 'customer' | 'business';
  actions?: ReactNode;
  showDate?: boolean;
}) {
  const c = useTheme();
  const title = perspective === 'customer' ? a.businessName : a.customerName;
  return (
    <Card style={{ marginBottom: Spacing.md }}>
      <Row style={{ alignItems: 'flex-start' }}>
        <View style={{ alignItems: 'center', minWidth: 58, paddingRight: Spacing.md, borderRightWidth: 1, borderRightColor: c.border }}>
          <AppText variant="heading" color={c.primary}>
            {formatTime(a.startHour)}
          </AppText>
          <AppText variant="caption">{formatTime(a.endHour)}</AppText>
        </View>
        <View style={{ flex: 1, gap: 2 }}>
          <Row style={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
            <AppText style={{ fontWeight: '700', flex: 1 }} numberOfLines={1}>
              {title}
            </AppText>
            <StatusBadge status={a.status} />
          </Row>
          <AppText variant="caption">
            {a.serviceName} · {formatPrice(a.price)}
          </AppText>
          {showDate ? (
            <Row gap={4}>
              <Ionicons name="calendar-outline" size={13} color={c.textSecondary} />
              <AppText variant="caption">{formatDateLong(a.appointmentDate)}</AppText>
            </Row>
          ) : null}
          {a.employeeName ? (
            <Row gap={4}>
              <Ionicons name="person-outline" size={13} color={c.textSecondary} />
              <AppText variant="caption">{a.employeeName}</AppText>
            </Row>
          ) : null}
          {perspective === 'business' && a.customerMobileNo ? (
            <Row gap={4}>
              <Ionicons name="call-outline" size={13} color={c.textSecondary} />
              <AppText variant="caption">{a.customerMobileNo}</AppText>
            </Row>
          ) : null}
          {a.notes ? (
            <AppText variant="caption" style={{ fontStyle: 'italic', marginTop: 2 }}>
              “{a.notes}”
            </AppText>
          ) : null}
        </View>
      </Row>
      {actions ? <Row style={{ marginTop: Spacing.md, justifyContent: 'flex-end' }}>{actions}</Row> : null}
    </Card>
  );
}
