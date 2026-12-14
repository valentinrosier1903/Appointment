import { useRef } from 'react';
import { Pressable, ScrollView, Text, View, type ScrollViewInstance } from 'react-native';

import { Radius, Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import { addDays, dayShort, toIsoDate } from '@/utils/format';

/** Yatay kaydırılabilir gün seçici. */
export function DateStrip({
  value,
  onChange,
  days = 30,
  startOffset = 0,
}: {
  value: string;
  onChange: (iso: string) => void;
  days?: number;
  startOffset?: number;
}) {
  const c = useTheme();
  const start = addDays(new Date(), startOffset);
  const items = Array.from({ length: days }, (_, i) => addDays(start, i));
  const scrollRef = useRef<ScrollViewInstance>(null);
  const initialIndex = Math.max(0, items.findIndex((d) => toIsoDate(d) === value));
  const ITEM = 56 + Spacing.sm;
  return (
    <ScrollView
      ref={scrollRef}
      horizontal
      showsHorizontalScrollIndicator={false}
      style={{ flexGrow: 0 }}
      onLayout={() => scrollRef.current?.scrollTo({ x: Math.max(0, (initialIndex - 1) * ITEM), animated: false })}
      contentContainerStyle={{ gap: Spacing.sm, paddingVertical: 4 }}>
      {items.map((d) => {
        const iso = toIsoDate(d);
        const selected = iso === value;
        return (
          <Pressable
            key={iso}
            onPress={() => onChange(iso)}
            style={{
              width: 56,
              paddingVertical: 10,
              borderRadius: Radius.md,
              alignItems: 'center',
              borderWidth: 1,
              backgroundColor: selected ? c.primary : c.card,
              borderColor: selected ? c.primary : c.border,
            }}>
            <Text style={{ color: selected ? c.onPrimary : c.textSecondary, fontSize: 12, fontWeight: '600' }}>{dayShort(d)}</Text>
            <View style={{ height: 2 }} />
            <Text style={{ color: selected ? c.onPrimary : c.text, fontSize: 18, fontWeight: '700' }}>{d.getDate()}</Text>
          </Pressable>
        );
      })}
    </ScrollView>
  );
}
