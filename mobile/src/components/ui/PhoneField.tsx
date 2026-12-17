import { Check, ChevronDown, Search } from 'lucide-react-native';
import { useState } from 'react';
import { FlatList, Pressable, StyleSheet, TextInput, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { applyMask, cleanDigits, COUNTRIES, type Country } from '@/utils/phone';
import { AppText } from './AppText';
import { Field, fieldStyles } from './Field';
import { Icon } from './Icon';
import { Sheet } from './Sheet';
import { TextField } from './TextField';

/** Tasarımda parantez yok: "(###) ### ## ##" → "### ### ## ##". */
const displayMask = (country: Country) => country.mask.replace(/[()]/g, '');
const placeholderOf = (country: Country) => {
  const text = displayMask(country).replace(/#/g, 'X');
  return country.iso === 'TR' ? text.replace('X', '5') : text;
};

/** `value` yalnızca rakamlardan oluşur (API'ye böyle gider); maske sadece gösterimdedir. */
export function PhoneField({
  label = 'Telefon',
  country,
  value,
  onChange,
  error,
}: {
  label?: string;
  country: Country;
  value: string;
  onChange: (digits: string, country: Country) => void;
  error?: string;
}) {
  const { colors, scheme } = useTheme();
  const [open, setOpen] = useState(false);
  const [focused, setFocused] = useState(false);
  const [query, setQuery] = useState('');
  const mask = displayMask(country);

  const q = query.trim().toLocaleLowerCase('tr-TR');
  const list = q ? COUNTRIES.filter((x) => x.name.toLocaleLowerCase('tr-TR').includes(q) || x.dial.includes(q)) : COUNTRIES;

  function close() {
    setOpen(false);
    setQuery('');
  }

  return (
    <>
      <Field label={label} error={error} focused={focused}>
        <Pressable
          onPress={() => setOpen(true)}
          accessibilityRole="button"
          accessibilityLabel={`Ülke kodu: ${country.name} ${country.dial}`}
          style={({ pressed }) => [styles.country, pressed && { opacity: 0.7 }]}>
          <AppText variant="cardTitle">{`${country.iso} ${country.dial}`}</AppText>
          <Icon icon={ChevronDown} size={16} color={colors.textMuted} />
        </Pressable>
        <View style={[styles.divider, { backgroundColor: colors.border }]} />
        <TextInput
          accessibilityLabel={label}
          value={applyMask(value, mask)}
          onChangeText={(text) => onChange(cleanDigits(text, country), country)}
          placeholder={placeholderOf(country)}
          placeholderTextColor={colors.placeholder}
          selectionColor={colors.accent}
          keyboardAppearance={scheme}
          keyboardType="phone-pad"
          autoComplete="tel-national"
          textContentType="telephoneNumber"
          onFocus={() => setFocused(true)}
          onBlur={() => setFocused(false)}
          style={[fieldStyles.input, { color: colors.text }]}
        />
      </Field>

      <Sheet visible={open} onClose={close} title="Ülke kodu">
        <TextField icon={Search} value={query} onChangeText={setQuery} placeholder="Ülke veya kod ara" accessibilityLabel="Ülke veya kod ara" autoCorrect={false} />
        <FlatList
          data={list}
          keyExtractor={(x) => x.iso}
          keyboardShouldPersistTaps="handled"
          style={styles.list}
          renderItem={({ item }) => {
            const selected = item.iso === country.iso;
            return (
              <Pressable
                onPress={() => {
                  // Ülke değişince fazla haneler yeni şablona göre kırpılır.
                  onChange(cleanDigits(value, item), item);
                  close();
                }}
                accessibilityRole="button"
                accessibilityState={{ selected }}
                style={({ pressed }) => [styles.option, (pressed || selected) && { backgroundColor: colors.rowSelected }]}>
                <AppText variant={selected ? 'cardTitle' : 'body'} style={styles.name}>
                  {item.name}
                </AppText>
                <AppText color={colors.textMuted}>{item.dial}</AppText>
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
  country: { flexDirection: 'row', alignItems: 'center', gap: spacing.xxs, minHeight: size.iconButton },
  divider: { width: 1, height: 24 },
  list: { maxHeight: 380, marginTop: spacing.sm },
  option: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, minHeight: size.input, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
  name: { flex: 1 },
});
