import { Redirect, Stack } from 'expo-router';

import { useAuth } from '@/auth/auth-context';
import { EmployeeProfileProvider } from '@/auth/employee-profile';
import { homeOf } from '@/utils/home';

export default function EmployeeLayout() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  if (user.role !== 'Employee') return <Redirect href={homeOf(user.role)} />;

  return (
    // Kişi iki işletmede çalışıyorsa mod değişince profil de yenilenir.
    <EmployeeProfileProvider key={user.id}>
      <Stack screenOptions={{ headerShown: false }}>
        <Stack.Screen name="(tabs)" />
        <Stack.Screen name="add-customer" options={{ presentation: 'modal' }} />
      </Stack>
    </EmployeeProfileProvider>
  );
}
