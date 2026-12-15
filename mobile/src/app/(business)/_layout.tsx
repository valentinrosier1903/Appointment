import { Redirect, Stack } from 'expo-router';

import { useAuth } from '@/auth/auth-context';

export default function BusinessLayout() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  if (user.role !== 'Business') return <Redirect href="/(customer)/(tabs)" />;

  return (
    <Stack screenOptions={{ headerBackButtonDisplayMode: 'minimal' }}>
      <Stack.Screen name="(tabs)" options={{ headerShown: false }} />
      <Stack.Screen name="service-form" options={{ title: 'Hizmet', presentation: 'modal' }} />
      <Stack.Screen name="employee-form" options={{ title: 'Çalışan', presentation: 'modal' }} />
      <Stack.Screen name="work-hours" options={{ title: 'Çalışma saatleri' }} />
      <Stack.Screen name="business-edit" options={{ title: 'İşletme bilgileri' }} />
      <Stack.Screen name="customers" options={{ title: 'Müşteriler' }} />
    </Stack>
  );
}
