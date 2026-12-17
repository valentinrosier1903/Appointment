import { Tabs } from 'expo-router/js-tabs';
import { CalendarDays, Scissors, Store, Users, Wallet, type LucideIcon } from 'lucide-react-native';

import { NavigationTabBar } from '@/components/navigation-tab-bar';

const ICONS: Record<string, LucideIcon> = { index: CalendarDays, services: Scissors, employees: Users, finance: Wallet, settings: Store };

export default function BusinessTabs() {
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <NavigationTabBar {...props} icons={ICONS} />}>
      <Tabs.Screen name="index" options={{ title: 'Randevular' }} />
      <Tabs.Screen name="services" options={{ title: 'Hizmetler' }} />
      <Tabs.Screen name="employees" options={{ title: 'Ekip' }} />
      <Tabs.Screen name="finance" options={{ title: 'Kasa' }} />
      <Tabs.Screen name="settings" options={{ title: 'İşletme' }} />
    </Tabs>
  );
}
