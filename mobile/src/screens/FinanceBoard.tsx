import { router } from 'expo-router';
import { Plus, Trash2 } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type EmployeeEarning, type Expense, type FinanceSummary } from '@/api';
import {
  AppText,
  Avatar,
  Button,
  Card,
  confirm,
  EmptyState,
  ErrorBanner,
  IconButton,
  ListGroup,
  ListRow,
  LoadingView,
  notify,
  Screen,
  ScreenHeader,
  Section,
  Segmented,
} from '@/components/ui';
import { errorMessage, useApi } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';
import { addDays, formatDateShort, formatPrice, toIsoDate } from '@/utils/format';

type Period = 'day' | 'week' | 'month';
const PERIOD_LABEL: Record<Period, string> = { day: 'Bugün', week: 'Bu hafta', month: 'Bu ay' };

const addExpense = () => router.push('/expense-form');

/** Seçilen dönemin başlangıç ve bitiş günü (hafta Pazartesi başlar). */
function rangeOf(period: Period): { from: string; to: string } {
  const now = new Date();
  if (period === 'day') return { from: toIsoDate(now), to: toIsoDate(now) };
  if (period === 'week') {
    const monday = addDays(now, -((now.getDay() + 6) % 7));
    return { from: toIsoDate(monday), to: toIsoDate(addDays(monday, 6)) };
  }
  return { from: toIsoDate(new Date(now.getFullYear(), now.getMonth(), 1)), to: toIsoDate(new Date(now.getFullYear(), now.getMonth() + 1, 0)) };
}

interface FinanceSource {
  financeSummary: (from: string, to: string) => Promise<FinanceSummary>;
  expenses: (from: string, to: string) => Promise<Expense[]>;
}

/** Dönem özeti ve giderler. `editable`: gider ekleme ve silme yalnızca işletmede. */
export function FinanceBoard({ source, editable = false }: { source: FinanceSource; editable?: boolean }) {
  const { colors } = useTheme();
  const [period, setPeriod] = useState<Period>('month');
  const { from, to } = rangeOf(period);

  const summary = useApi(() => source.financeSummary(from, to), [from, to]);
  const expenses = useApi(() => source.expenses(from, to), [from, to]);
  const s = summary.data;

  const refresh = () => {
    void summary.refresh();
    void expenses.refresh();
  };

  async function removeExpense(e: Expense) {
    if (!(await confirm('Gideri sil', `${e.category} · ${formatPrice(e.amount)} silinsin mi?`, 'Sil', true))) return;
    try {
      await api.myBusiness.deleteExpense(e.no);
      await Promise.all([summary.reload(), expenses.reload()]);
    } catch (err) {
      notify('Silinemedi', errorMessage(err));
    }
  }

  return (
    <Screen refreshing={summary.refreshing} onRefresh={refresh}>
      <ScreenHeader title="Kasa" subtitle="Gelir, gider ve komisyonlar" right={editable ? <Button size="sm" icon={Plus} title="Gider" onPress={addExpense} /> : undefined} />
      <View style={styles.content}>
        <Segmented
          value={period}
          onChange={setPeriod}
          options={[
            { value: 'day', label: 'Bugün' },
            { value: 'week', label: 'Bu hafta' },
            { value: 'month', label: 'Bu ay' },
          ]}
        />

        {summary.error ? <ErrorBanner message={summary.error} onRetry={refresh} /> : null}
        {summary.loading || !s ? (
          summary.error ? null : <LoadingView />
        ) : (
          <>
            <Card style={styles.net}>
              <View>
                <AppText variant="label" color={colors.textMuted}>
                  {`Net kazanç · ${from === to ? formatDateShort(from) : `${formatDateShort(from)} – ${formatDateShort(to)}`}`}
                </AppText>
                {/* Uzun tutarlar dar ekranda kesilmesin. */}
                <AppText variant={formatPrice(s.net).length > 11 ? 'title' : 'hero'} color={s.net < 0 ? colors.dangerText : colors.text} numberOfLines={1} adjustsFontSizeToFit>
                  {formatPrice(s.net)}
                </AppText>
              </View>
              <View style={styles.lines}>
                <Line dot={colors.accent} label={`Gelir · ${s.completedCount} tamamlanan randevu`} value={s.income} />
                <Line dot={colors.dangerText} label="Gider" value={s.expenses} />
                <Line dot={colors.infoText} label="Çalışan komisyonu" value={s.commissions} />
              </View>
            </Card>

            {s.expectedCount > 0 ? (
              <View style={[styles.expected, { backgroundColor: colors.accentSoft }]}>
                <AppText variant="note" color={colors.accentSoftText}>
                  {`Bekleyen ${s.expectedCount} randevu tamamlanınca `}
                  <AppText variant="noteStrong" color={colors.accentSoftText}>
                    {`+${formatPrice(s.expectedIncome)}`}
                  </AppText>
                  {' gelir eklenecek.'}
                </AppText>
              </View>
            ) : null}

            <Section title="Çalışan komisyonları">
              {s.employees.length === 0 ? (
                <EmptyState message="Bu dönemde tamamlanan randevu yok" />
              ) : (
                <ListGroup>
                  {s.employees.map((e) => (
                    <View key={e.employeeId ?? 0} style={styles.employee}>
                      <Avatar name={e.employeeName} size={40} />
                      <View style={styles.fill}>
                        <AppText variant="cardTitle" numberOfLines={1}>
                          {e.employeeName}
                        </AppText>
                        <AppText variant="caption" color={colors.textMuted}>
                          {[commissionShare(e), `${e.completedCount}\u00A0tamamlanan`].filter(Boolean).join(' · ')}
                        </AppText>
                      </View>
                      <View style={styles.amounts}>
                        <AppText variant="rowPrice">{formatPrice(e.commission)}</AppText>
                        <AppText variant="small" color={colors.textMuted}>{`${formatPrice(e.revenue)} ciro`}</AppText>
                      </View>
                    </View>
                  ))}
                </ListGroup>
              )}
              {editable ? (
                <AppText variant="note" color={colors.textMuted}>
                  Komisyon oranını Ekip sekmesinde çalışanın formundan belirlersiniz; randevu tamamlandığı andaki oranla hesaplanır.
                </AppText>
              ) : null}
            </Section>
          </>
        )}

        <Section title="Giderler">
          {expenses.error ? <ErrorBanner message={expenses.error} onRetry={refresh} /> : null}
          {expenses.loading ? (
            <LoadingView />
          ) : !expenses.data?.length ? (
            expenses.error ? null : <EmptyState message={`${PERIOD_LABEL[period]} gider kaydı yok`} actionLabel={editable ? 'Kira, malzeme ekle' : undefined} onAction={editable ? addExpense : undefined} />
          ) : (
            <ListGroup>
              {expenses.data.map((e) => (
                <ListRow
                  key={e.no}
                  title={e.category}
                  subtitle={[formatDateShort(e.date), e.description].filter(Boolean).join(' · ')}
                  right={
                    <View style={editable ? styles.expense : undefined}>
                      <AppText variant="rowPrice">{formatPrice(e.amount)}</AppText>
                      {editable ? <IconButton plain icon={Trash2} label={`${e.category} giderini sil`} color={colors.textMuted} onPress={() => void removeExpense(e)} /> : null}
                    </View>
                  }
                />
              ))}
            </ListGroup>
          )}
        </Section>
      </View>
    </Screen>
  );
}

/** Dönemdeki cironun yüzde kaçı komisyon oldu (oran dönem içinde değişmiş olabilir). */
function commissionShare(e: EmployeeEarning): string | null {
  if (e.employeeId == null || e.revenue <= 0) return null;
  return `%${((e.commission / e.revenue) * 100).toLocaleString('tr-TR', { maximumFractionDigits: 1 })} komisyon`;
}

function Line({ dot, label, value }: { dot: string; label: string; value: number }) {
  const { colors } = useTheme();
  return (
    <View style={styles.line}>
      <View style={[styles.dot, { backgroundColor: dot }]} />
      <AppText variant="caption" color={colors.textMuted} style={styles.fill}>
        {label}
      </AppText>
      <AppText variant="cardTitle">{formatPrice(value)}</AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.lg },
  net: { gap: spacing.md, borderRadius: radius.cardLg },
  lines: { gap: spacing.xs },
  line: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  dot: { width: 8, height: 8, borderRadius: radius.pill },
  expected: { borderRadius: radius.input, padding: 14 },
  employee: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: spacing.sm },
  amounts: { alignItems: 'flex-end' },
  expense: { flexDirection: 'row', alignItems: 'center', marginRight: -spacing.sm },
});
