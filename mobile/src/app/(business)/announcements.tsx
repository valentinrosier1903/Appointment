import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Card, confirm, EmptyState, FormScreen, InfoNote, notify, Section, TextField } from '@/components/ui';
import { errorMessage, useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';

/** İşletmenin müşterilerine toplu duyuru göndermesi ve gönderdikleri. */
export default function AnnouncementsScreen() {
  const { colors } = useTheme();
  const { data, loading, error: loadError, reload } = useApi(() => api.myBusiness.announcements());
  const [title, setTitle] = useState('');
  const [body, setBody] = useState('');
  const [sending, setSending] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function send() {
    if (!data) return;
    if (!title.trim()) return setError('Başlık zorunludur.');
    if (!body.trim()) return setError('Mesaj zorunludur.');
    if (data.audienceCount === 0) return setError('Henüz duyuru gönderilebilecek müşteriniz yok.');
    if (data.remainingToday === 0) return setError('Son 24 saatteki duyuru hakkınız doldu.');
    if (!(await confirm('Duyuru gönder', `Bu duyuru ${data.audienceCount} müşterinize bildirim olarak gönderilecek ve geri alınamaz.`, 'Gönder'))) return;
    setSending(true);
    setError(null);
    try {
      const sent = await api.myBusiness.sendAnnouncement({ title: title.trim(), body: body.trim() });
      setTitle('');
      setBody('');
      notify('Duyuru gönderildi', `${sent.recipientCount} müşterinize bildirim iletildi.`);
      void reload();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSending(false);
    }
  }

  return (
    <FormScreen title="Duyurular" submitTitle="Duyuruyu gönder" onSubmit={() => void send()} saving={sending} loading={loading} ready={!!data} error={error ?? loadError}>
      <InfoNote>
        {`Sizden randevu almış ya da sizi favorilerine eklemiş ${data?.audienceCount ?? 0} müşteriye ulaşır. Kalan hakkınız: ${data?.remainingToday ?? 0} (24 saatte en fazla 3).`}
      </InfoNote>
      <TextField label="Başlık" value={title} onChangeText={setTitle} placeholder="Örn. Yılbaşı indirimi" maxLength={80} />
      <TextField label="Mesaj" value={body} onChangeText={setBody} placeholder="Müşterilerinize iletmek istediğiniz haber" multiline maxLength={500} />
      <Section title="Gönderdikleriniz">
        {data?.items.length ? (
          data.items.map((a) => (
            <Card key={a.no} style={styles.card}>
              <AppText variant="cardTitle">{a.title}</AppText>
              <AppText variant="note" color={colors.textSecondary}>
                {a.body}
              </AppText>
              <View style={styles.meta}>
                <AppText variant="small" color={colors.textMuted}>
                  {`${formatDateTime(a.createdAt)} · ${a.recipientCount} müşteri`}
                </AppText>
              </View>
            </Card>
          ))
        ) : (
          <EmptyState message="Henüz duyuru göndermediniz." />
        )}
      </Section>
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  card: { gap: spacing.xxs },
  meta: { marginTop: spacing.xxs },
});
