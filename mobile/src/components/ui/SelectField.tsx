import { Check, ChevronDown, Search } from 'lucide-react-native';
import { useState } from 'react';
import { FlatList, Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { searchOptions } from '@/utils/text';
import { AppText } from './AppText';
import { EmptyState } from './EmptyState';
import { Field } from './Field';
import { Icon, type LucideIcon } from './Icon';
import { Sheet } from './Sheet';
import { TextField } from './TextField';

/** Aramalı açılır liste. Arama Türkçe karakter ve büyük/küçük harf ayırmaz. */
export function SelectField({
  label,
  icon,
  value,
  onChange,
  options,
  placeholder,
  searchPlaceholder = 'Ara',
  disabled,
  error,
}: {
  label: string;
  icon?: LucideIcon;
  value: string;
  onChange: (value: string) => void;
  options: readonly string[];
  placeholder: string;
  searchPlaceholder?: string;
  disabled?: boolean;
  error?: string;
}) {
  const { colors } = useTheme();
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState('');
  const list = searchOptions(options, query);

  function close() {
    setOpen(false);
    setQuery('');
  }

  function select(option: string) {
    onChange(option);
    close();
  }

  return (
    <>
      <Pressable
        onPress={() => setOpen(true)}
        disabled={disabled}
        accessibilityRole="button"
        accessibilityLabel={`${label}: ${value || placeholder}`}
        accessibilityState={{ disabled: !!disabled, expanded: open }}>
        <Field label={label} error={error} focused={open}>
          {icon ? <Icon icon={icon} color={colors.textMuted} /> : null}
          <AppText color={disabled ? colors.disabledText : value ? colors.text : colors.placeholder} numberOfLines={1} style={styles.fill}>
            {value || placeholder}
          </AppText>
          <Icon icon={ChevronDown} color={disabled ? colors.border : colors.textMuted} />
        </Field>
      </Pressable>

      <Sheet visible={open} onClose={close} title={label}>
        <TextField
          icon={Search}
          value={query}
          onChangeText={setQuery}
          placeholder={searchPlaceholder}
          accessibilityLabel={searchPlaceholder}
          autoCorrect={false}
          returnKeyType="done"
          onSubmitEditing={() => {
            if (query.trim() && list.length > 0) select(list[0]);
          }}
        />
        <FlatList
          data={list}
          keyExtractor={(x) => x}
          keyboardShouldPersistTaps="handled"
          initialNumToRender={20}
          style={styles.list}
          ListEmptyComponent={
            <View style={styles.empty}>
              <EmptyState message={`“${query.trim()}” bulunamadı.`} actionLabel="Aramayı temizle" onAction={() => setQuery('')} />
            </View>
          }
          renderItem={({ item }) => {
            const selected = item === value;
            return (
              <Pressable
                onPress={() => select(item)}
                accessibilityRole="button"
                accessibilityState={{ selected }}
                style={({ pressed }) => [styles.option, (pressed || selected) && { backgroundColor: colors.rowSelected }]}>
                <AppText variant={selected ? 'cardTitle' : 'body'} style={styles.fill}>
                  {item}
                </AppText>
                {selected ? <Icon icon={Check} color={colors.accent} /> : null}
              </Pressable>
            );
          }}
        />
      </Sheet>
    </>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  // Sabit yükseklik: arama sonucu azalınca sayfa zıplamaz; klavye açılınca küçülür.
  list: { height: 380, flexGrow: 0, flexShrink: 1, marginTop: spacing.sm },
  empty: { paddingVertical: spacing.xs },
  option: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, minHeight: size.input, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
});
