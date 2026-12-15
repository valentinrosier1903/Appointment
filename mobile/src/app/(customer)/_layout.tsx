import { Redirect, Stack } from 'expo-router';

import { useAuth } from '@/auth/auth-context';

export default function CustomerLayout() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  if (user.role !== 'Customer') return <Redirect href="/(business)/(tabs)" />;

  return (
    <Stack screenOptions={{ headerBackButtonDisplayMode: 'minimal' }}>
      <Stack.Screen name="(tabs)" options={{ headerShown: false }} />
      <Stack.Screen name="business/[id]" options={{ title: '' }} />
      <Stack.Screen name="book" options={{ title: 'Randevu al' }} />
    </Stack>
  );
}
