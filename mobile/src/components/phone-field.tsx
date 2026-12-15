import { Ionicons } from '@expo/vector-icons';
import { useState } from 'react';
import { FlatList, Platform, Pressable, StyleSheet, Text, TextInput, View } from 'react-native';

import { Radius, Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import { applyMask, cleanDigits, COUNTRIES, maskPlaceholder, type Country } from '@/utils/phone';
import { AppText, FieldLabel, Sheet } from './ui';

/**
 * Ülke kodu seçicili, şablonlu telefon alanı.
 * `value` yalnızca rakamlardan oluşur (API'ye böyle gider); ekranda ülkenin şablonuyla gösterilir.
 */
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
  const c = useTheme();
  const [open, setOpen] = useState(false);
  const [focused, setFocused] = useState(false);
  const [query, setQuery] = useState('');

  const q = query.trim().toLocaleLowerCase('tr-TR');
  const list = q ? COUNTRIES.filter((x) => x.name.toLocaleLowerCase('tr-TR').includes(q) || x.dial.includes(q)) : COUNTRIES;

  return (
    <View style={{ marginBottom: Spacing.md }}>
      <FieldLabel>{label}</FieldLabel>
      <View style={[styles.box, { backgroundColor: c.input, borderColor: error ? c.danger : focused ? c.primary : c.border }]}>
        <Pressable
          onPress={() => setOpen(true)}
          accessibilityRole="button"
          accessibilityLabel={`Ülke kodu: ${country.name} ${country.dial}`}
          style={({ pressed }) => [styles.country, { borderRightColor: c.border }, pressed && { opacity: 0.7 }]}>
          <Text style={{ fontSize: 20 }}>{country.flag}</Text>
          <Text style={{ color: c.text, fontWeight: '700', fontSize: 16 }}>{country.dial}</Text>
          <Ionicons name="chevron-down" size={14} color={c.textSecondary} />
        </Pressable>
        <TextInput
          value={applyMask(value, country.mask)}
          onChangeText={(text) => onChange(cleanDigits(text, country), country)}
          placeholder={maskPlaceholder(country.mask)}
          placeholderTextColor={c.textMuted}
          keyboardType="phone-pad"
          autoComplete="tel-national"
          textContentType="telephoneNumber"
          maxLength={country.mask.length}
          onFocus={() => setFocused(true)}
          onBlur={() => setFocused(false)}
          style={[styles.input, { color: c.text }]}
        />
      </View>
      {error ? (
        <AppText variant="caption" color={c.danger} style={{ marginTop: 4 }}>
          {error}
        </AppText>
      ) : null}

      <Sheet visible={open} onClose={() => setOpen(false)} title="Ülke kodu">
        <View style={[styles.search, { backgroundColor: c.input, borderColor: c.border }]}>
          <Ionicons name="search" size={18} color={c.textSecondary} />
          <TextInput
            value={query}
            onChangeText={setQuery}
            placeholder="Ülke veya kod ara"
            placeholderTextColor={c.textMuted}
            autoCorrect={false}
            style={[styles.input, { color: c.text, paddingHorizontal: 0 }]}
          />
        </View>
        <FlatList
          data={list}
          keyExtractor={(x) => x.iso}
          keyboardShouldPersistTaps="handled"
          style={{ maxHeight: 380 }}
          renderItem={({ item }) => {
            const selected = item.iso === country.iso;
            return (
              <Pressable
                onPress={() => {
                  // Ülke değişince fazla haneler yeni şablona göre kırpılır.
                  onChange(cleanDigits(value, item), item);
                  setOpen(false);
                  setQuery('');
                }}
                style={({ pressed }) => [styles.option, { borderBottomColor: c.border }, (pressed || selected) && { backgroundColor: c.muted }]}>
                <Text style={{ fontSize: 22 }}>{item.flag}</Text>
                <AppText style={{ flex: 1, fontWeight: selected ? '700' : '400' }}>{item.name}</AppText>
                <AppText color={c.textSecondary} style={{ fontWeight: '600' }}>
                  {item.dial}
                </AppText>
                {selected ? <Ionicons name="checkmark-circle" size={18} color={c.primary} /> : null}
              </Pressable>
            );
          }}
        />
      </Sheet>
    </View>
  );
}

const styles = StyleSheet.create({
  box: { flexDirection: 'row', alignItems: 'center', borderWidth: 1, borderRadius: Radius.md, overflow: 'hidden' },
  country: { flexDirection: 'row', alignItems: 'center', gap: 6, paddingHorizontal: Spacing.md, alignSelf: 'stretch', borderRightWidth: 1 },
  input: {
    flex: 1,
    fontSize: 16,
    letterSpacing: 0.5,
    paddingHorizontal: Spacing.md,
    paddingVertical: Platform.OS === 'ios' ? 14 : 11,
    outlineWidth: 0,
  },
  search: { flexDirection: 'row', alignItems: 'center', gap: 8, borderWidth: 1, borderRadius: Radius.md, paddingHorizontal: Spacing.md, marginBottom: Spacing.sm },
  option: { flexDirection: 'row', alignItems: 'center', gap: Spacing.md, paddingVertical: 12, paddingHorizontal: Spacing.sm, borderBottomWidth: StyleSheet.hairlineWidth, borderRadius: Radius.sm },
});
