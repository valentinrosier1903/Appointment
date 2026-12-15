import { Ionicons } from '@expo/vector-icons';
import { Tabs } from 'expo-router/js-tabs';
import { Platform } from 'react-native';

import type { IconName } from '@/components/ui';
import { useTheme } from '@/hooks/use-theme';

const icon = (name: IconName, focusedName: IconName) =>
  function TabIcon({ color, size, focused }: { color: unknown; size: number; focused: boolean }) {
    return <Ionicons name={focused ? focusedName : name} color={color as string} size={size} />;
  };

export default function CustomerTabs() {
  const c = useTheme();
  return (
    <Tabs
      screenOptions={{
        headerShown: false,
        tabBarActiveTintColor: c.primary,
        tabBarInactiveTintColor: c.textSecondary,
        // Web'de varsayılan yükseklik etiketleri kırpıyor; native'de güvenli alan otomatik hesaplanır.
        tabBarStyle: { backgroundColor: c.card, borderTopColor: c.border, ...(Platform.OS === 'web' ? { height: 70, paddingTop: 6, paddingBottom: 10 } : null) },
        tabBarLabelStyle: { fontWeight: '600', fontSize: 11, lineHeight: 14 },
      }}>
      <Tabs.Screen name="index" options={{ title: 'Keşfet', tabBarIcon: icon('compass-outline', 'compass') }} />
      <Tabs.Screen name="map" options={{ title: 'Harita', tabBarIcon: icon('map-outline', 'map') }} />
      <Tabs.Screen name="favorites" options={{ title: 'Favoriler', tabBarIcon: icon('heart-outline', 'heart') }} />
      <Tabs.Screen name="appointments" options={{ title: 'Randevular', tabBarIcon: icon('calendar-outline', 'calendar') }} />
      <Tabs.Screen name="profile" options={{ title: 'Profil', tabBarIcon: icon('person-circle-outline', 'person-circle') }} />
    </Tabs>
  );
}
