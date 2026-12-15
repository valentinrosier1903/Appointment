import { Ionicons } from '@expo/vector-icons';
import { LinearGradient } from 'expo-linear-gradient';
import { useState, type ComponentProps, type ReactNode } from 'react';
import {
  ActivityIndicator,
  Alert,
  Modal,
  Platform,
  Pressable,
  RefreshControl,
  ScrollView,
  StyleSheet,
  Switch,
  Text,
  TextInput,
  View,
  type StyleProp,
  type TextInputProps,
  type TextStyle,
  type ViewStyle,
} from 'react-native';
import { SafeAreaView, type Edge } from 'react-native-safe-area-context';

import type { AppointmentStatus } from '@/api';
import { BrandGradient, MaxContentWidth, Radius, Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import { STATUS_LABEL } from '@/utils/format';

export type IconName = ComponentProps<typeof Ionicons>['name'];

// ---------- Yerleşim ----------

export function Screen({
  children,
  scroll = true,
  refreshing,
  onRefresh,
  edges = ['top'],
  contentStyle,
  footer,
  hero,
}: {
  children: ReactNode;
  /** İçerikle birlikte kayan, tam genişlikte üst alan (ör. <Hero />). */
  hero?: ReactNode;
  scroll?: boolean;
  refreshing?: boolean;
  onRefresh?: () => void;
  edges?: Edge[];
  contentStyle?: StyleProp<ViewStyle>;
  footer?: ReactNode;
}) {
  const c = useTheme();
  const inner = (
    <>
      {hero}
      <View style={[styles.content, contentStyle]}>{children}</View>
    </>
  );
  return (
    <SafeAreaView edges={hero ? edges.filter((e) => e !== 'top') : edges} style={{ flex: 1, backgroundColor: c.background }}>
      {scroll ? (
        <ScrollView
          contentContainerStyle={{ flexGrow: 1 }}
          showsVerticalScrollIndicator={false}
          keyboardShouldPersistTaps="handled"
          refreshControl={
            onRefresh ? <RefreshControl refreshing={!!refreshing} onRefresh={onRefresh} tintColor={c.primary} /> : undefined
          }>
          {inner}
        </ScrollView>
      ) : (
        inner
      )}
      {footer ? (
        <SafeAreaView edges={['bottom']} style={[styles.footer, { backgroundColor: c.card, borderTopColor: c.border }]}>
          <View style={styles.footerInner}>{footer}</View>
        </SafeAreaView>
      ) : null}
    </SafeAreaView>
  );
}

export function Row({ children, style, gap = Spacing.sm }: { children: ReactNode; style?: StyleProp<ViewStyle>; gap?: number }) {
  return <View style={[{ flexDirection: 'row', alignItems: 'center', gap }, style]}>{children}</View>;
}

/**
 * Degrade üst alan: sekme ekranlarının başlığı. Durum çubuğunun altına kadar uzanır,
 * alt köşeleri yuvarlaktır; children ile arama kutusu vb. eklenebilir.
 */
export function Hero({
  eyebrow,
  title,
  subtitle,
  right,
  children,
}: {
  eyebrow?: string;
  title: string;
  subtitle?: string;
  right?: ReactNode;
  children?: ReactNode;
}) {
  const c = useTheme();
  return (
    <LinearGradient colors={[c.heroFrom, c.heroTo]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.hero}>
      <View style={[styles.heroBubble, { top: -40, right: -30, width: 160, height: 160 }]} />
      <View style={[styles.heroBubble, { bottom: -50, left: -20, width: 120, height: 120 }]} />
      <SafeAreaView edges={['top']}>
        <View style={styles.heroInner}>
          <Row style={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
            <View style={{ flex: 1 }}>
              {eyebrow ? <Text style={styles.heroEyebrow}>{eyebrow}</Text> : null}
              <Text style={styles.heroTitle}>{title}</Text>
              {subtitle ? <Text style={styles.heroSubtitle}>{subtitle}</Text> : null}
            </View>
            {right}
          </Row>
          {children ? <View style={{ marginTop: Spacing.lg }}>{children}</View> : null}
        </View>
      </SafeAreaView>
    </LinearGradient>
  );
}

/** Hero üzerinde kullanılan yarı saydam yuvarlak ikon butonu. */
export function HeroButton({ icon, onPress, label }: { icon: IconName; onPress: () => void; label?: string }) {
  return (
    <Pressable onPress={onPress} hitSlop={8} accessibilityLabel={label} style={({ pressed }) => [styles.heroButton, pressed && { opacity: 0.7 }]}>
      <Ionicons name={icon} size={20} color="#FFFFFF" />
    </Pressable>
  );
}

// ---------- Metin ----------

type TextVariant = 'title' | 'heading' | 'body' | 'caption' | 'label';

export function AppText({
  children,
  variant = 'body',
  color,
  style,
  numberOfLines,
}: {
  children: ReactNode;
  variant?: TextVariant;
  color?: string;
  style?: StyleProp<TextStyle>;
  numberOfLines?: number;
}) {
  const c = useTheme();
  const base = textStyles[variant];
  const defaultColor = variant === 'caption' ? c.textSecondary : c.text;
  return (
    <Text numberOfLines={numberOfLines} style={[base, { color: color ?? defaultColor }, style]}>
      {children}
    </Text>
  );
}

export function SectionHeader({ title, action }: { title: string; action?: ReactNode }) {
  return (
    <Row style={{ justifyContent: 'space-between', marginTop: Spacing.lg, marginBottom: Spacing.sm }}>
      {/* textTransform Türkçe i/İ dönüşümünü yanlış yapar; büyük harfe JS ile çevrilir. */}
      <AppText variant="label">{title.toLocaleUpperCase('tr-TR')}</AppText>
      {action}
    </Row>
  );
}

// ---------- Kart ve liste ----------

export function Card({
  children,
  style,
  onPress,
}: {
  children: ReactNode;
  style?: StyleProp<ViewStyle>;
  onPress?: () => void;
}) {
  const c = useTheme();
  const cardStyle = [styles.card, { backgroundColor: c.card, borderColor: c.border, boxShadow: `0 6px 20px ${c.shadow}` }, style];
  if (!onPress) return <View style={cardStyle}>{children}</View>;
  return (
    <Pressable onPress={onPress} style={({ pressed }) => [cardStyle, pressed && { opacity: 0.9, transform: [{ scale: 0.99 }] }]}>
      {children}
    </Pressable>
  );
}

export function ListItem({
  icon,
  title,
  subtitle,
  onPress,
  right,
  danger,
}: {
  icon?: IconName;
  title: string;
  subtitle?: string;
  onPress?: () => void;
  right?: ReactNode;
  danger?: boolean;
}) {
  const c = useTheme();
  const color = danger ? c.danger : c.text;
  return (
    <Pressable
      onPress={onPress}
      disabled={!onPress}
      style={({ pressed }) => [styles.listItem, { borderBottomColor: c.border }, pressed && { backgroundColor: c.muted }]}>
      {icon ? (
        <View style={[styles.listIcon, { backgroundColor: danger ? c.dangerSoft : c.primarySoft }]}>
          <Ionicons name={icon} size={18} color={danger ? c.danger : c.primary} />
        </View>
      ) : null}
      <View style={{ flex: 1 }}>
        <AppText color={color} style={{ fontWeight: '600' }}>
          {title}
        </AppText>
        {subtitle ? <AppText variant="caption">{subtitle}</AppText> : null}
      </View>
      {right ?? (onPress ? <Ionicons name="chevron-forward" size={18} color={c.textSecondary} /> : null)}
    </Pressable>
  );
}

export function Avatar({ name, size = 44 }: { name: string; size?: number }) {
  const c = useTheme();
  const initials = name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0]!.toLocaleUpperCase('tr-TR'))
    .join('');
  // İsme göre sabit bir degrade seç: listelerde işletmeler birbirinden ayrışsın.
  const palettes = [BrandGradient, ['#0EA5E9', '#6366F1'], ['#F59E0B', '#EF4444'], ['#10B981', '#0EA5E9'], ['#EC4899', '#8B5CF6']] as const;
  const hash = [...name].reduce((sum, ch) => sum + ch.charCodeAt(0), 0);
  const colors = palettes[hash % palettes.length];
  void c;
  return (
    <LinearGradient
      colors={[colors[0], colors[1]]}
      start={{ x: 0, y: 0 }}
      end={{ x: 1, y: 1 }}
      style={{ width: size, height: size, borderRadius: size * 0.32, alignItems: 'center', justifyContent: 'center' }}>
      <Text style={{ color: '#FFFFFF', fontWeight: '800', fontSize: size * 0.36 }}>{initials || '?'}</Text>
    </LinearGradient>
  );
}

// ---------- Butonlar ----------

type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'ghost' | 'success';

export function Button({
  title,
  onPress,
  variant = 'primary',
  loading,
  disabled,
  icon,
  size = 'md',
  style,
}: {
  title: string;
  onPress: () => void;
  variant?: ButtonVariant;
  loading?: boolean;
  disabled?: boolean;
  icon?: IconName;
  size?: 'sm' | 'md';
  style?: StyleProp<ViewStyle>;
}) {
  const c = useTheme();
  const palette: Record<ButtonVariant, { bg: string; fg: string; border?: string }> = {
    primary: { bg: 'transparent', fg: '#FFFFFF' },
    secondary: { bg: c.card, fg: c.text, border: c.border },
    danger: { bg: c.dangerSoft, fg: c.danger },
    success: { bg: c.successSoft, fg: c.success },
    ghost: { bg: 'transparent', fg: c.primary },
  };
  const p = palette[variant];
  const isDisabled = disabled || loading;
  return (
    <Pressable
      onPress={onPress}
      disabled={isDisabled}
      accessibilityRole="button"
      style={({ pressed }) => [
        styles.button,
        size === 'sm' && styles.buttonSm,
        { backgroundColor: p.bg, borderColor: p.border ?? 'transparent', opacity: isDisabled ? 0.55 : pressed ? 0.88 : 1 },
        variant === 'primary' && !isDisabled && { boxShadow: '0 8px 18px rgba(79, 70, 229, 0.32)' },
        style,
      ]}>
      {variant === 'primary' ? (
        <LinearGradient colors={[...BrandGradient]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 0 }} style={[StyleSheet.absoluteFill, { borderRadius: size === 'sm' ? Radius.sm : Radius.md }]} />
      ) : null}
      {loading ? (
        <ActivityIndicator color={p.fg} />
      ) : (
        <Row gap={6} style={{ justifyContent: 'center' }}>
          {icon ? <Ionicons name={icon} size={size === 'sm' ? 16 : 18} color={p.fg} /> : null}
          <Text style={{ color: p.fg, fontWeight: '700', fontSize: size === 'sm' ? 14 : 16 }}>{title}</Text>
        </Row>
      )}
    </Pressable>
  );
}

export function IconButton({ icon, onPress, color }: { icon: IconName; onPress: () => void; color?: string }) {
  const c = useTheme();
  return (
    <Pressable onPress={onPress} hitSlop={10} style={({ pressed }) => ({ opacity: pressed ? 0.6 : 1, padding: 4 })}>
      <Ionicons name={icon} size={24} color={color ?? c.primary} />
    </Pressable>
  );
}

// ---------- Form ----------

export function FieldLabel({ children }: { children: ReactNode }) {
  return (
    <AppText variant="caption" style={{ marginBottom: 6, fontWeight: '600' }}>
      {children}
    </AppText>
  );
}

export function TextField({
  label,
  error,
  icon,
  style,
  ...props
}: TextInputProps & { label?: string; error?: string; icon?: IconName }) {
  const c = useTheme();
  const [focused, setFocused] = useState(false);
  const [hidden, setHidden] = useState(true);
  const isPassword = !!props.secureTextEntry;
  return (
    <View style={{ marginBottom: Spacing.md }}>
      {label ? (
        <FieldLabel>{label}</FieldLabel>
      ) : null}
      <View style={[styles.input, { backgroundColor: c.input, borderColor: error ? c.danger : focused ? c.primary : c.border }]}>
        {icon ? <Ionicons name={icon} size={18} color={focused ? c.primary : c.textSecondary} style={{ marginRight: 10 }} /> : null}
        <TextInput
          placeholderTextColor={c.textMuted}
          style={[styles.inputText, { color: c.text }, style]}
          {...props}
          secureTextEntry={isPassword && hidden}
          onFocus={(e) => {
            setFocused(true);
            props.onFocus?.(e);
          }}
          onBlur={(e) => {
            setFocused(false);
            props.onBlur?.(e);
          }}
        />
        {isPassword ? (
          <Pressable onPress={() => setHidden((h) => !h)} hitSlop={10} accessibilityLabel={hidden ? 'Şifreyi göster' : 'Şifreyi gizle'}>
            <Ionicons name={hidden ? 'eye-outline' : 'eye-off-outline'} size={20} color={c.textSecondary} />
          </Pressable>
        ) : null}
      </View>
      {error ? (
        <AppText variant="caption" color={c.danger} style={{ marginTop: 4 }}>
          {error}
        </AppText>
      ) : null}
    </View>
  );
}

export function SwitchRow({ label, value, onChange, description }: { label: string; value: boolean; onChange: (v: boolean) => void; description?: string }) {
  const c = useTheme();
  return (
    <Row style={{ justifyContent: 'space-between', paddingVertical: Spacing.sm }}>
      <View style={{ flex: 1, paddingRight: Spacing.md }}>
        <AppText>{label}</AppText>
        {description ? <AppText variant="caption">{description}</AppText> : null}
      </View>
      <Switch value={value} onValueChange={onChange} trackColor={{ true: c.primary, false: c.border }} />
    </Row>
  );
}

export function Chip({ label, selected, onPress, icon }: { label: string; selected?: boolean; onPress?: () => void; icon?: IconName }) {
  const c = useTheme();
  const fg = selected ? '#FFFFFF' : c.text;
  return (
    <Pressable
      onPress={onPress}
      style={[styles.chip, { backgroundColor: selected ? c.primaryDark : c.card, borderColor: selected ? c.primaryDark : c.border }]}>
      {icon ? <Ionicons name={icon} size={15} color={selected ? '#FFFFFF' : c.primary} /> : null}
      <Text style={{ color: fg, fontWeight: '600', fontSize: 14 }}>{label}</Text>
    </Pressable>
  );
}

/** Küçük bilgi etiketi (mesafe, fiyat vb.). */
export function Pill({ icon, label, tone = 'primary' }: { icon?: IconName; label: string; tone?: 'primary' | 'neutral' | 'success' }) {
  const c = useTheme();
  const map = {
    primary: { bg: c.primarySoft, fg: c.primary },
    neutral: { bg: c.muted, fg: c.textSecondary },
    success: { bg: c.successSoft, fg: c.success },
  }[tone];
  return (
    <View style={[styles.pill, { backgroundColor: map.bg }]}>
      {icon ? <Ionicons name={icon} size={12} color={map.fg} /> : null}
      <Text style={{ color: map.fg, fontSize: 12, fontWeight: '700' }}>{label}</Text>
    </View>
  );
}

/** Yatay kaydırılabilir chip satırı. flexGrow: 0 olmazsa üst ScrollView içinde dikey uzar. */
export function ChipScroller({ children }: { children: ReactNode }) {
  return (
    <ScrollView
      horizontal
      showsHorizontalScrollIndicator={false}
      style={{ flexGrow: 0 }}
      contentContainerStyle={{ gap: Spacing.sm, alignItems: 'center', paddingVertical: 2 }}>
      {children}
    </ScrollView>
  );
}

export function Segmented<T extends string>({
  options,
  value,
  onChange,
}: {
  options: { value: T; label: string; icon?: IconName }[];
  value: T;
  onChange: (v: T) => void;
}) {
  const c = useTheme();
  return (
    <View style={[styles.segmented, { backgroundColor: c.muted }]}>
      {options.map((o) => {
        const active = o.value === value;
        return (
          <Pressable
            key={o.value}
            onPress={() => onChange(o.value)}
            style={[styles.segment, active && { backgroundColor: c.elevated, boxShadow: `0 2px 8px ${c.shadow}` }]}>
            {o.icon ? <Ionicons name={o.icon} size={16} color={active ? c.primary : c.textSecondary} /> : null}
            <Text style={{ color: active ? c.text : c.textSecondary, fontWeight: '600' }} numberOfLines={1}>
              {o.label}
            </Text>
          </Pressable>
        );
      })}
    </View>
  );
}

// ---------- Durumlar ----------

export function StatusBadge({ status }: { status: AppointmentStatus }) {
  const c = useTheme();
  const map: Record<AppointmentStatus, { bg: string; fg: string }> = {
    Pending: { bg: c.warningSoft, fg: c.warning },
    Approved: { bg: c.successSoft, fg: c.success },
    Cancelled: { bg: c.dangerSoft, fg: c.danger },
    Completed: { bg: c.muted, fg: c.textSecondary },
  };
  const p = map[status];
  return (
    <View style={[styles.badge, { backgroundColor: p.bg }]}>
      <Text style={{ color: p.fg, fontSize: 12, fontWeight: '700' }}>{STATUS_LABEL[status]}</Text>
    </View>
  );
}

export function LoadingView() {
  const c = useTheme();
  return (
    <View style={styles.center}>
      <ActivityIndicator size="large" color={c.primary} />
    </View>
  );
}

export function EmptyState({ icon, title, message, action }: { icon: IconName; title: string; message?: string; action?: ReactNode }) {
  const c = useTheme();
  return (
    <View style={[styles.center, { paddingVertical: Spacing.xxl }]}>
      <View style={[styles.emptyIcon, { backgroundColor: c.primarySoft }]}>
        <Ionicons name={icon} size={28} color={c.primary} />
      </View>
      <AppText variant="heading" style={{ textAlign: 'center', marginTop: Spacing.md }}>
        {title}
      </AppText>
      {message ? (
        <AppText variant="caption" style={{ textAlign: 'center', marginTop: 4, maxWidth: 300 }}>
          {message}
        </AppText>
      ) : null}
      {action ? <View style={{ marginTop: Spacing.lg }}>{action}</View> : null}
    </View>
  );
}

export function ErrorBanner({ message, onRetry }: { message: string; onRetry?: () => void }) {
  const c = useTheme();
  return (
    <View style={[styles.errorBanner, { backgroundColor: c.dangerSoft }]}>
      <Ionicons name="alert-circle" size={18} color={c.danger} />
      <AppText color={c.danger} style={{ flex: 1 }}>
        {message}
      </AppText>
      {onRetry ? (
        <Pressable onPress={onRetry}>
          <Text style={{ color: c.danger, fontWeight: '700' }}>Tekrar dene</Text>
        </Pressable>
      ) : null}
    </View>
  );
}

// ---------- Alt sayfa (bottom sheet) ----------

export function Sheet({ visible, onClose, title, children }: { visible: boolean; onClose: () => void; title: string; children: ReactNode }) {
  const c = useTheme();
  return (
    <Modal visible={visible} transparent animationType="slide" onRequestClose={onClose}>
      <View style={{ flex: 1, justifyContent: 'flex-end' }}>
        <Pressable style={[StyleSheet.absoluteFill, { backgroundColor: c.overlay }]} onPress={onClose} accessibilityLabel="Kapat" />
        <SafeAreaView edges={['bottom']} style={[styles.sheet, { backgroundColor: c.card }]}>
          <View style={[styles.sheetHandle, { backgroundColor: c.border }]} />
          <Row style={{ justifyContent: 'space-between', marginBottom: Spacing.md }}>
            <AppText variant="heading">{title}</AppText>
            <IconButton icon="close" color={c.textSecondary} onPress={onClose} />
          </Row>
          {children}
        </SafeAreaView>
      </View>
    </Modal>
  );
}

// ---------- Diyaloglar (web'de tarayıcı diyaloğu) ----------

export function confirm(title: string, message: string, confirmText = 'Evet', destructive = false): Promise<boolean> {
  if (Platform.OS === 'web') return Promise.resolve(globalThis.confirm?.(`${title}\n\n${message}`) ?? false);
  return new Promise((resolve) =>
    Alert.alert(title, message, [
      { text: 'Vazgeç', style: 'cancel', onPress: () => resolve(false) },
      { text: confirmText, style: destructive ? 'destructive' : 'default', onPress: () => resolve(true) },
    ]),
  );
}

export function notify(title: string, message?: string) {
  if (Platform.OS === 'web') globalThis.alert?.(message ? `${title}\n\n${message}` : title);
  else Alert.alert(title, message);
}

const textStyles = StyleSheet.create({
  title: { fontSize: 26, fontWeight: '800', letterSpacing: -0.5 },
  heading: { fontSize: 18, fontWeight: '700' },
  body: { fontSize: 16 },
  caption: { fontSize: 14 },
  label: { fontSize: 13, fontWeight: '700', letterSpacing: 0.6, opacity: 0.7 },
});

const styles = StyleSheet.create({
  content: { padding: Spacing.lg, width: '100%', maxWidth: MaxContentWidth, alignSelf: 'center', flexGrow: 1 },
  footer: { borderTopWidth: StyleSheet.hairlineWidth },
  footerInner: { padding: Spacing.lg, width: '100%', maxWidth: MaxContentWidth, alignSelf: 'center' },
  hero: { borderBottomLeftRadius: Radius.xl, borderBottomRightRadius: Radius.xl, overflow: 'hidden' },
  heroInner: { paddingHorizontal: Spacing.lg, paddingTop: Spacing.lg, paddingBottom: Spacing.xl, width: '100%', maxWidth: MaxContentWidth, alignSelf: 'center' },
  heroBubble: { position: 'absolute', borderRadius: 999, backgroundColor: 'rgba(255,255,255,0.09)' },
  heroEyebrow: { color: 'rgba(255,255,255,0.8)', fontSize: 14, fontWeight: '600', marginBottom: 2 },
  heroTitle: { color: '#FFFFFF', fontSize: 26, fontWeight: '800', letterSpacing: -0.5 },
  heroSubtitle: { color: 'rgba(255,255,255,0.8)', fontSize: 14, marginTop: 4 },
  heroButton: { width: 40, height: 40, borderRadius: 20, backgroundColor: 'rgba(255,255,255,0.18)', alignItems: 'center', justifyContent: 'center' },
  card: { borderRadius: Radius.lg, borderWidth: StyleSheet.hairlineWidth, padding: Spacing.lg },
  pill: { flexDirection: 'row', alignItems: 'center', gap: 4, paddingHorizontal: 8, paddingVertical: 4, borderRadius: Radius.pill },
  inputText: { flex: 1, fontSize: 16, paddingVertical: Platform.OS === 'ios' ? 14 : 11, outlineWidth: 0 },
  sheet: { borderTopLeftRadius: Radius.xl, borderTopRightRadius: Radius.xl, padding: Spacing.lg, maxHeight: '80%', width: '100%', maxWidth: MaxContentWidth, alignSelf: 'center' },
  sheetHandle: { width: 40, height: 4, borderRadius: 2, alignSelf: 'center', marginBottom: Spacing.md },
  listItem: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.md,
    paddingVertical: Spacing.md,
    borderBottomWidth: StyleSheet.hairlineWidth,
  },
  listIcon: { width: 38, height: 38, borderRadius: Radius.sm, alignItems: 'center', justifyContent: 'center' },
  button: {
    minHeight: 52,
    paddingHorizontal: Spacing.lg,
    borderRadius: Radius.md,
    borderWidth: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  buttonSm: { minHeight: 38, paddingHorizontal: Spacing.md, borderRadius: Radius.sm },
  input: { flexDirection: 'row', alignItems: 'center', borderWidth: 1, borderRadius: Radius.md, paddingHorizontal: Spacing.md },
  chip: { flexDirection: 'row', alignItems: 'center', gap: 6, paddingHorizontal: 14, paddingVertical: 9, borderRadius: Radius.pill, borderWidth: 1 },
  segmented: { flexDirection: 'row', borderRadius: Radius.md, padding: 4 },
  segment: { flex: 1, flexDirection: 'row', gap: 6, alignItems: 'center', justifyContent: 'center', paddingVertical: 10, borderRadius: Radius.sm },
  badge: { paddingHorizontal: 10, paddingVertical: 4, borderRadius: Radius.pill, alignSelf: 'flex-start' },
  center: { flex: 1, alignItems: 'center', justifyContent: 'center' },
  emptyIcon: { width: 64, height: 64, borderRadius: 32, alignItems: 'center', justifyContent: 'center' },
  errorBanner: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.sm,
    padding: Spacing.md,
    borderRadius: Radius.md,
    marginBottom: Spacing.md,
  },
});
