import { Redirect, useLocalSearchParams } from 'expo-router';

import { useAuth } from '@/auth/auth-context';
import { BusinessDetail } from '@/screens/BusinessDetail';

/**
 * Paylaşılan işletme bağlantısı: https://<alan adı>/i/<No> ve randevu://i/<No>.
 * Giriş yapılmamışsa da sayfa görünür; müşteri doğrudan randevu alabileceği ekrana geçer.
 */
export default function SharedBusinessScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const { user } = useAuth();
  if (!/^\d+$/.test(id)) return <Redirect href="/" />;
  if (user?.role === 'Customer') return <Redirect href={`/business/${id}`} />;
  return <BusinessDetail businessId={Number(id)} />;
}
