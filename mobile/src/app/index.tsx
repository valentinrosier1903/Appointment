import { Redirect } from 'expo-router';

import { useAuth } from '@/auth/auth-context';

/** Oturum durumuna göre doğru alana yönlendirir. */
export default function Index() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  return <Redirect href={user.role === 'Business' ? '/(business)/(tabs)' : '/(customer)/(tabs)'} />;
}
