import { useFocusEffect } from 'expo-router';
import { useCallback, useEffect, useRef } from 'react';

import { api } from '@/api';
import { useEmployeeProfile } from '@/auth/employee-profile';
import { NotificationBell } from '@/components/notification-bell';
import { RoleSwitchButton } from '@/components/preferences';
import { AppointmentsBoard } from '@/screens/AppointmentsBoard';

export default function EmployeeAppointmentsScreen() {
  const { data: me, reload } = useEmployeeProfile();
  // İşletme yetkileri değiştirmiş olabilir; sekmeye her dönüşte tazelenir.
  const latest = useRef(reload);
  useEffect(() => {
    latest.current = reload;
  });
  useFocusEffect(useCallback(() => void latest.current(), []));
  return (
    <AppointmentsBoard
      source={api.employee}
      title={me?.businessName}
      headerRight={
        <>
          <RoleSwitchButton />
          <NotificationBell />
        </>
      }
      canManage={(a) => !!me?.permission.appointmentsManage && a.employeeId === me.no}
      showRevenue={!!me?.permission.gainSee}
      onReload={reload}
      emptyDay="Bu gün için randevunuz yok."
      emptyPending="Onay bekleyen randevu yok."
    />
  );
}
