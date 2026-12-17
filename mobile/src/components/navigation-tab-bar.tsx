import type { BottomTabBarProps } from 'expo-router/js-tabs';
import type { LucideIcon } from 'lucide-react-native';

import { TabBar } from './ui';

/** expo-router sekmelerini tasarımdaki TabBar'a bağlar. `icons` anahtarları dosya adlarıdır. */
export function NavigationTabBar({ state, descriptors, emitter, navigateToTab, icons }: BottomTabBarProps & { icons: Record<string, LucideIcon> }) {
  const activeKey = state.routes[state.index].key;
  return (
    <TabBar
      activeKey={activeKey}
      items={state.routes.map((r) => ({ key: r.key, label: descriptors[r.key].options.title ?? r.name, icon: icons[r.name] }))}
      onPress={(key) => {
        const event = emitter.emit({ type: 'tabPress', target: key, canPreventDefault: true });
        if (key !== activeKey && !event.defaultPrevented) navigateToTab(key);
      }}
    />
  );
}
