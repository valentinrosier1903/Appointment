import { router } from 'expo-router';
import { Check, Search } from 'lucide-react-native';
import { useCallback, useEffect, useState } from 'react';
import { FlatList, Linking, Pressable, StyleSheet, View } from 'react-native';

import { api } from '@/api';
import {
  AppText,
  Avatar,
  BottomActionBar,
  Button,
  EmptyState,
  ErrorBanner,
  GroupedRow,
  Icon,
  InfoNote,
  LoadingView,
  notify,
  Screen,
  ScreenHeader,
  TextField,
  TextLink,
} from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { radius, size, spacing, useTheme } from '@/theme';
import { expandContactAccess, loadContacts, type ContactsResult, type PhoneContact } from '@/utils/contacts';
import { goBack } from '@/utils/links';
import { formatPhone } from '@/utils/phone';
import { searchPeople } from '@/utils/text';

/** API tek istekte en fazla 2000 kişi kabul eder. */
const BATCH = 1000;

const phoneKey = (c: { phoneCountryCode: string; mobileNo: string }) => `${c.phoneCountryCode}${c.mobileNo}`;

/** Telefon rehberinden seçilen kişileri müşteri olarak ekler. */
export default function ContactsImportScreen() {
  const { colors } = useTheme();
  const [result, setResult] = useState<ContactsResult | null>(null);
  const [registered, setRegistered] = useState<ReadonlySet<string>>(new Set());
  const [selected, setSelected] = useState<ReadonlySet<string>>(new Set());
  const [query, setQuery] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(
    () =>
      Promise.all([loadContacts(), api.myBusiness.customers()]).then(
        ([contacts, customers]) => {
          setRegistered(new Set(customers.map(phoneKey)));
          setResult(contacts);
          setError(null);
        },
        (e) => setError(errorMessage(e)),
      ),
    [],
  );

  useEffect(() => {
    void load();
  }, [load]);

  const contacts = result?.status === 'ok' ? result.contacts : [];
  const list = searchPeople(contacts, query);
  const selectable = list.filter((c) => !registered.has(phoneKey(c)));
  const allSelected = selectable.length > 0 && selectable.every((c) => selected.has(phoneKey(c)));

  function toggle(keys: string[], on: boolean) {
    setSelected((current) => {
      const next = new Set(current);
      for (const key of keys) {
        if (on) next.add(key);
        else next.delete(key);
      }
      return next;
    });
  }

  async function save() {
    const chosen = contacts.filter((c) => selected.has(phoneKey(c)));
    setSaving(true);
    setError(null);
    let added = 0;
    try {
      for (let i = 0; i < chosen.length; i += BATCH) added += (await api.myBusiness.importCustomers(chosen.slice(i, i + BATCH))).added;
      const skipped = chosen.length - added;
      notify(`${added} müşteri eklendi`, skipped > 0 ? `${skipped} kişi zaten kayıtlı olduğu ya da numarası geçersiz olduğu için atlandı.` : undefined);
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  async function expandAccess() {
    try {
      await expandContactAccess();
      await load();
    } catch {
      void Linking.openSettings();
    }
  }

  const header = <ScreenHeader small title="Rehberden ekle" subtitle={contacts.length ? `${contacts.length} kişi` : undefined} onBack={goBack} />;

  if (result?.status !== 'ok') {
    return (
      <Screen>
        {header}
        {error ? (
          <ErrorBanner message={error} onRetry={() => void load()} />
        ) : !result ? (
          <LoadingView />
        ) : result.status === 'denied' ? (
          <View style={styles.message}>
            <InfoNote>Rehberinizden müşteri ekleyebilmek için kişilere erişim izni gerekir. Yalnızca seçtiğiniz kişilerin adı ve telefonu kaydedilir.</InfoNote>
            <Button title="İzin ver" onPress={() => void load()} />
            <Button variant="secondary" title="Ayarları aç" onPress={() => void Linking.openSettings()} />
          </View>
        ) : (
          <View style={styles.message}>
            <InfoNote>Rehber yalnızca telefondaki uygulamadan okunabilir. Müşterilerinizi buradan tek tek ekleyebilirsiniz.</InfoNote>
            <Button title="Müşteri ekle" onPress={() => router.replace('/customer-form')} />
          </View>
        )}
      </Screen>
    );
  }

  return (
    <Screen
      scroll={false}
      contentStyle={styles.screen}
      footer={
        <BottomActionBar>
          <View style={styles.footer}>
            {error ? <ErrorBanner message={error} /> : null}
            <Button title={selected.size ? `${selected.size} kişiyi ekle` : 'Kişi seçin'} disabled={!selected.size} loading={saving} onPress={() => void save()} />
          </View>
        </BottomActionBar>
      }>
      <FlatList
        data={list}
        extraData={selected}
        keyExtractor={phoneKey}
        showsVerticalScrollIndicator={false}
        keyboardShouldPersistTaps="handled"
        contentContainerStyle={styles.list}
        ListHeaderComponent={
          <View style={styles.header}>
            <View style={styles.title}>{header}</View>
            {result.limited ? (
              <View style={styles.line}>
                <AppText variant="note" color={colors.textSecondary} style={styles.fill}>
                  Yalnızca izin verdiğiniz kişiler görünüyor.
                </AppText>
                <TextLink title="Kişi seç" onPress={() => void expandAccess()} />
              </View>
            ) : null}
            {contacts.length ? (
              <TextField icon={Search} value={query} onChangeText={setQuery} placeholder="Ad veya telefon ara" accessibilityLabel="Ad veya telefon ara" autoCorrect={false} />
            ) : null}
            {selectable.length ? (
              <View style={styles.line}>
                <AppText variant="caption" color={colors.textMuted} style={styles.fill}>
                  {selected.size ? `${selected.size} kişi seçildi` : 'Eklenecek kişileri seçin'}
                </AppText>
                <TextLink title={allSelected ? 'Seçimi kaldır' : 'Tümünü seç'} onPress={() => toggle(selectable.map(phoneKey), !allSelected)} />
              </View>
            ) : null}
          </View>
        }
        ListEmptyComponent={
          contacts.length ? (
            <EmptyState message="Aramanızla eşleşen kişi yok." actionLabel="Aramayı temizle" onAction={() => setQuery('')} />
          ) : (
            <EmptyState message="Rehberinizde geçerli telefon numarası olan kişi bulunamadı." />
          )
        }
        renderItem={({ item, index }) => {
          const key = phoneKey(item);
          return (
            <GroupedRow first={index === 0} last={index === list.length - 1}>
              <ContactRow contact={item} registered={registered.has(key)} selected={selected.has(key)} onToggle={(on) => toggle([key], on)} />
            </GroupedRow>
          );
        }}
      />
    </Screen>
  );
}

function ContactRow({
  contact,
  registered,
  selected,
  onToggle,
}: {
  contact: PhoneContact;
  registered: boolean;
  selected: boolean;
  onToggle: (on: boolean) => void;
}) {
  const { colors } = useTheme();
  return (
    <Pressable
      onPress={() => onToggle(!selected)}
      disabled={registered}
      accessibilityRole="checkbox"
      accessibilityLabel={`${contact.name}${registered ? ', zaten kayıtlı' : ''}`}
      accessibilityState={{ checked: selected, disabled: registered }}
      style={({ pressed }) => [styles.row, selected && { backgroundColor: colors.rowSelected }, pressed && { opacity: 0.7 }]}>
      <Avatar name={contact.name} size={40} tone={registered ? 'neutral' : 'soft'} />
      <View style={styles.fill}>
        <AppText variant="cardTitle" color={registered ? colors.textMuted : colors.text} numberOfLines={1}>
          {contact.name}
        </AppText>
        <AppText variant="caption" color={colors.textMuted}>
          {formatPhone(contact.phoneCountryCode, contact.mobileNo)}
        </AppText>
      </View>
      {registered ? (
        <AppText variant="badge" color={colors.textMuted}>
          Kayıtlı
        </AppText>
      ) : (
        <View style={[styles.check, { borderColor: selected ? colors.accent : colors.placeholder }, selected && { backgroundColor: colors.accent }]}>
          {selected ? <Icon icon={Check} size={16} color={colors.onAccent} /> : null}
        </View>
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  screen: { paddingBottom: 0 },
  list: { paddingBottom: spacing.xl },
  header: { gap: spacing.xs, marginBottom: spacing.xs },
  title: { marginBottom: -spacing.xs },
  message: { gap: spacing.sm },
  line: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, minHeight: size.iconButton },
  footer: { gap: spacing.sm },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: 10 },
  check: { width: 26, height: 26, borderRadius: radius.pill, borderWidth: 1.5, alignItems: 'center', justifyContent: 'center' },
});
