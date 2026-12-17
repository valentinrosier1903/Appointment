import { Redirect } from 'expo-router';

import { useAuth } from '@/auth/auth-context';
import { pendingBusiness } from '@/utils/pending-business';

/** Oturum durumuna göre doğru alana yönlendirir. */
export default function Index() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  // Paylaşılan bir işletme sayfasından girişe gelindiyse oraya dönülür.
  const shared = pendingBusiness.get();
  if (shared !== null) return <Redirect href={`/i/${shared}`} />;
  return <Redirect href={user.role === 'Business' ? '/(business)/(tabs)' : '/(customer)/(tabs)'} />;
}
