import type { ReactNode } from 'react';
import { KeyboardAvoidingView, Platform, StyleSheet, View } from 'react-native';

import { spacing, useTheme } from '@/theme';
import { goBack } from '@/utils/links';
import { BottomActionBar } from './BottomActionBar';
import { Button } from './Button';
import { ErrorBanner, LoadingView } from './Feedback';
import { Screen } from './Screen';
import { ScreenHeader } from './ScreenHeader';

/** Form ekranlarının iskeleti: geri butonlu başlık, alanlar ve altta sabit kaydet butonu. */
export function FormScreen({
  title,
  subtitle,
  submitTitle,
  onSubmit,
  saving,
  loading,
  error,
  ready = true,
  onBack = goBack,
  children,
}: {
  title: string;
  subtitle?: string;
  submitTitle: string;
  onSubmit: () => void;
  saving?: boolean;
  loading?: boolean;
  /** Kaydet butonunun üstünde durur; uzun formda da görünür kalır. */
  error?: string | null;
  /** false: içerik yüklenemedi, yalnızca hata gösterilir. */
  ready?: boolean;
  onBack?: () => void;
  children: ReactNode;
}) {
  const { colors } = useTheme();
  const open = ready && !loading;
  return (
    <KeyboardAvoidingView style={[styles.fill, { backgroundColor: colors.bg }]} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen
        footer={
          open ? (
            <BottomActionBar>
              <View style={styles.footer}>
                {error ? <ErrorBanner message={error} /> : null}
                <Button title={submitTitle} onPress={onSubmit} loading={saving} />
              </View>
            </BottomActionBar>
          ) : undefined
        }>
        <ScreenHeader small title={title} subtitle={subtitle} onBack={onBack} />
        {loading ? <LoadingView /> : open ? <View style={styles.content}>{children}</View> : error ? <ErrorBanner message={error} /> : null}
      </Screen>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  footer: { gap: spacing.sm },
  content: { gap: spacing.md },
});
