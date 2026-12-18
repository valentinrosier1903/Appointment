import { DarkTheme, DefaultTheme, Stack, ThemeProvider as NavigationThemeProvider } from 'expo-router';
import * as SplashScreen from 'expo-splash-screen';
import { StatusBar } from 'expo-status-bar';
import { useEffect } from 'react';
import { SafeAreaProvider } from 'react-native-safe-area-context';

import { AuthProvider, useAuth } from '@/auth/auth-context';
import { NotificationsProvider } from '@/notifications';
import { ThemeProvider, useTheme } from '@/theme';
import { useAppFonts } from '@/theme/use-app-fonts';

SplashScreen.preventAutoHideAsync();

function RootNavigator() {
  const { isLoading } = useAuth();
  const { isReady: themeReady } = useTheme();
  const fontsReady = useAppFonts();
  const ready = !isLoading && themeReady && fontsReady;

  useEffect(() => {
    if (ready) SplashScreen.hideAsync();
  }, [ready]);

  if (!ready) return null;
  return <Stack screenOptions={{ headerShown: false }} />;
}

function ThemedApp() {
  const { user } = useAuth();
  return (
    <ThemeProvider mode={user && user.role !== 'Customer' ? 'business' : 'customer'}>
      <ThemedNavigation />
    </ThemeProvider>
  );
}

function ThemedNavigation() {
  const { scheme, colors } = useTheme();
  const dark = scheme === 'dark';
  const base = dark ? DarkTheme : DefaultTheme;
  const theme = {
    ...base,
    colors: { ...base.colors, primary: colors.accent, background: colors.bg, card: colors.surface, text: colors.text, border: colors.border },
  };

  return (
    <NavigationThemeProvider value={theme}>
      <StatusBar style={dark ? 'light' : 'dark'} />
      <NotificationsProvider>
        <RootNavigator />
      </NotificationsProvider>
    </NavigationThemeProvider>
  );
}

export default function RootLayout() {
  return (
    <SafeAreaProvider>
      <AuthProvider>
        <ThemedApp />
      </AuthProvider>
    </SafeAreaProvider>
  );
}
