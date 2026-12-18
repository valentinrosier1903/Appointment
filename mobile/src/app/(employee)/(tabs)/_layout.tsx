import { Tabs } from 'expo-router/js-tabs';
import { CalendarDays, UserRound, Wallet, type LucideIcon } from 'lucide-react-native';

import { useEmployeeProfile } from '@/auth/employee-profile';
import { NavigationTabBar } from '@/components/navigation-tab-bar';

const ICONS: Record<string, LucideIcon> = { index: CalendarDays, 'employee-finance': Wallet, 'employee-profile': UserRound };

export default function EmployeeTabs() {
  const { data } = useEmployeeProfile();
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <NavigationTabBar {...props} icons={ICONS} hidden={data?.permission.gainSee ? undefined : ['employee-finance']} />}>
      <Tabs.Screen name="index" options={{ title: 'Randevular' }} />
      <Tabs.Screen name="employee-finance" options={{ title: 'Kasa' }} />
      <Tabs.Screen name="employee-profile" options={{ title: 'Profil' }} />
    </Tabs>
  );
}
