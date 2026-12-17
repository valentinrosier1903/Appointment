import { Check, ChevronDown, Search } from 'lucide-react-native';
import { useState } from 'react';
import { FlatList, Pressable, StyleSheet } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Field } from './Field';
import { Icon, type LucideIcon } from './Icon';
import { Sheet } from './Sheet';
import { TextField } from './TextField';

const lower = (s: string) => s.toLocaleLowerCase('tr-TR');

/** Aramalı liste seçici. Listede olmayan bir değer de yazılıp seçilebilir. */
export function SelectField({
  label,
  icon,
  value,
  onChange,
  options,
  placeholder,
  error,
}: {
  label: string;
  icon?: LucideIcon;
  value: string;
  onChange: (value: string) => void;
  options: readonly string[];
  placeholder: string;
  error?: string;
}) {
  const { colors } = useTheme();
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState('');

  const typed = query.trim();
  const matches = options.filter((o) => lower(o).includes(lower(typed)));
  const list = typed && !options.some((o) => lower(o) === lower(typed)) ? [...matches, typed] : matches;

  function close() {
    setOpen(false);
    setQuery('');
  }

  return (
    <>
      <Pressable onPress={() => setOpen(true)} accessibilityRole="button" accessibilityLabel={`${label}: ${value || 'seçilmedi'}`}>
        <Field label={label} error={error} focused={open}>
          {icon ? <Icon icon={icon} color={colors.textMuted} /> : null}
          <AppText color={value ? colors.text : colors.placeholder} numberOfLines={1} style={styles.fill}>
            {value || placeholder}
          </AppText>
          <Icon icon={ChevronDown} color={colors.textMuted} />
        </Field>
      </Pressable>

      <Sheet visible={open} onClose={close} title={label}>
        <TextField icon={Search} value={query} onChangeText={setQuery} placeholder="Ara" accessibilityLabel={`${label} ara`} autoCorrect={false} />
        <FlatList
          data={list}
          keyExtractor={(x) => x}
          keyboardShouldPersistTaps="handled"
          style={styles.list}
          renderItem={({ item }) => {
            const selected = item === value;
            return (
              <Pressable
                onPress={() => {
                  onChange(item);
                  close();
                }}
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
  list: { maxHeight: 380, marginTop: spacing.sm },
  option: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, minHeight: size.input, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
});
