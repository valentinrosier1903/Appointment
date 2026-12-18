import { Redirect, Stack } from 'expo-router';

import { useAuth } from '@/auth/auth-context';
import { homeOf } from '@/utils/home';

export default function CustomerLayout() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  if (user.role !== 'Customer') return <Redirect href={homeOf(user.role)} />;

  // Başlıkları ekranlar ScreenHeader ile kendileri çizer.
  return (
    <Stack screenOptions={{ headerShown: false }}>
      <Stack.Screen name="(tabs)" />
      <Stack.Screen name="business/[id]" />
      <Stack.Screen name="book" />
    </Stack>
  );
}
