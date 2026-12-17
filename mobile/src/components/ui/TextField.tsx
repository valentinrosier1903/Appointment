import { Eye, EyeOff } from 'lucide-react-native';
import { useState, type ReactNode } from 'react';
import { TextInput, View, type TextInputProps } from 'react-native';

import { spacing, useTheme } from '@/theme';
import { Field, fieldStyles } from './Field';
import { Icon, type LucideIcon } from './Icon';
import { IconButton } from './IconButton';

export function TextField({
  label,
  error,
  icon,
  right,
  style,
  secureTextEntry,
  multiline,
  onFocus,
  onBlur,
  ...props
}: TextInputProps & { label?: string; error?: string; icon?: LucideIcon; /** Sağdaki 44×44 buton. */ right?: ReactNode }) {
  const { colors, scheme } = useTheme();
  const [focused, setFocused] = useState(false);
  const [hidden, setHidden] = useState(true);
  return (
    <Field label={label} error={error} focused={focused} multiline={multiline}>
      {icon ? <Icon icon={icon} color={colors.textMuted} /> : null}
      <TextInput
        accessibilityLabel={label}
        placeholderTextColor={colors.placeholder}
        selectionColor={colors.accent}
        keyboardAppearance={scheme}
        {...props}
        multiline={multiline}
        textAlignVertical={multiline ? 'top' : 'center'}
        secureTextEntry={secureTextEntry && hidden}
        style={[fieldStyles.input, { color: colors.text }, style]}
        onFocus={(e) => {
          setFocused(true);
          onFocus?.(e);
        }}
        onBlur={(e) => {
          setFocused(false);
          onBlur?.(e);
        }}
      />
      {right ? <View style={{ marginRight: -spacing.sm }}>{right}</View> : null}
      {secureTextEntry ? (
        <View style={{ marginRight: -spacing.sm }}>
          <IconButton plain icon={hidden ? Eye : EyeOff} label={hidden ? 'Şifreyi göster' : 'Şifreyi gizle'} color={colors.textMuted} onPress={() => setHidden((h) => !h)} />
        </View>
      ) : null}
    </Field>
  );
}
