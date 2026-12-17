import { StyleSheet, View } from 'react-native';

import { radius, useTheme } from '@/theme';
import { formatDateShort } from '@/utils/format';
import { AppText } from './AppText';

/** Gün numarası + ay kısaltması. `onInverse`: koyu kartın üstündeki ters renkli hâli. */
export function DateBox({ date, onInverse, muted }: { date: string; onInverse?: boolean; muted?: boolean }) {
  const { colors } = useTheme();
  const [day, month] = formatDateShort(date).split(' ');
  const bg = muted ? colors.surfaceAlt : onInverse ? colors.onInverse : colors.inverse;
  const fg = muted ? colors.text : onInverse ? colors.inverse : colors.onInverse;
  return (
    <View style={[styles.box, { backgroundColor: bg }]}>
      <AppText variant="price" color={fg}>
        {day}
      </AppText>
      <AppText variant="smallStrong" color={fg}>
        {month}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  box: { width: 60, height: 68, borderRadius: radius.input, alignItems: 'center', justifyContent: 'center' },
});
