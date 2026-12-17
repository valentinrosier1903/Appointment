import { Tabs } from 'expo-router/js-tabs';
import { CalendarDays, Compass, Heart, Map, User, type LucideIcon } from 'lucide-react-native';

import { NavigationTabBar } from '@/components/navigation-tab-bar';

const ICONS: Record<string, LucideIcon> = { index: Compass, map: Map, favorites: Heart, appointments: CalendarDays, profile: User };

export default function CustomerTabs() {
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <NavigationTabBar {...props} icons={ICONS} />}>
      <Tabs.Screen name="index" options={{ title: 'Keşfet' }} />
      <Tabs.Screen name="map" options={{ title: 'Harita' }} />
      <Tabs.Screen name="favorites" options={{ title: 'Favoriler' }} />
      <Tabs.Screen name="appointments" options={{ title: 'Randevular' }} />
      <Tabs.Screen name="profile" options={{ title: 'Profil' }} />
    </Tabs>
  );
}
