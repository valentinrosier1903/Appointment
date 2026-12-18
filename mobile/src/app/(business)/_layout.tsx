import { Redirect, Stack } from 'expo-router';

import { useAuth } from '@/auth/auth-context';
import { homeOf } from '@/utils/home';

export default function BusinessLayout() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  if (user.role !== 'Business') return <Redirect href={homeOf(user.role)} />;

  // Başlıkları ekranlar ScreenHeader ile kendileri çizer.
  return (
    <Stack screenOptions={{ headerShown: false }}>
      <Stack.Screen name="(tabs)" />
      <Stack.Screen name="service-form" options={{ presentation: 'modal' }} />
      <Stack.Screen name="employee-form" options={{ presentation: 'modal' }} />
      <Stack.Screen name="work-hours" />
      <Stack.Screen name="business-edit" />
      <Stack.Screen name="customers" />
      <Stack.Screen name="customer-form" options={{ presentation: 'modal' }} />
      <Stack.Screen name="contacts-import" />
      <Stack.Screen name="announcements" />
      <Stack.Screen name="expense-form" options={{ presentation: 'modal' }} />
    </Stack>
  );
}
