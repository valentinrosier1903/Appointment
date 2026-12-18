import { api } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { NotificationBell } from '@/components/notification-bell';
import { RoleSwitchButton } from '@/components/preferences';
import { AppointmentsBoard } from '@/screens/AppointmentsBoard';

export default function BusinessAppointmentsScreen() {
  const { user } = useAuth();
  return (
    <AppointmentsBoard
      source={api.myBusiness}
      title={user?.name}
      headerRight={
        <>
          <NotificationBell />
          <RoleSwitchButton />
        </>
      }
      showRevenue
      emptyDay="Bu gün için randevu yok. Müşterileriniz randevu aldıkça burada görünecek."
      emptyPending="Onay bekleyen randevu yok. Tüm talepler yanıtlandı."
    />
  );
}
