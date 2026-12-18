import { router, useLocalSearchParams } from 'expo-router';
import { Trash2 } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type BusinessService, type Employee, type EmployeePermission } from '@/api';
import { EmployeeAccessSection } from '@/components/employee-access';
import { EmployeeTimeOffSection } from '@/components/employee-time-off';
import { AppText, Button, Chip, confirm, FormScreen, InfoNote, ListGroup, notify, Section, SwitchRow, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';

export default function EmployeeFormScreen() {
  const { colors } = useTheme();
  const { id } = useLocalSearchParams<{ id?: string }>();
  const employeeId = id ? Number(id) : undefined;
  const [services, setServices] = useState<BusinessService[]>([]);
  const [form, setForm] = useState({ firstName: '', lastName: '', mobileNo: '', email: '', notes: '', commissionRate: '0' });
  const [serviceIds, setServiceIds] = useState<number[]>([]);
  const [permission, setPermission] = useState<EmployeePermission>({ gainSee: false, appointmentsSee: true, addedCustomer: false, appointmentsManage: false });
  const [employee, setEmployee] = useState<Employee | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.myBusiness.services(), employeeId ? api.myBusiness.employee(employeeId) : Promise.resolve(null)])
      .then(([s, e]) => {
        setServices(s);
        if (e) {
          setEmployee(e);
          setForm({ firstName: e.firstName, lastName: e.lastName, mobileNo: e.mobileNo ?? '', email: e.email ?? '', notes: e.notes ?? '', commissionRate: String(e.commissionRate ?? 0) });
          setServiceIds(e.serviceIds);
          setPermission(e.permission);
        }
      })
      .catch((e) => setError(errorMessage(e)))
      .finally(() => setLoading(false));
  }, [employeeId]);

  const set = (key: keyof typeof form) => (value: string) => setForm((f) => ({ ...f, [key]: value }));
  const toggleService = (sid: number) => setServiceIds((ids) => (ids.includes(sid) ? ids.filter((x) => x !== sid) : [...ids, sid]));

  async function save() {
    if (!form.firstName.trim()) return setError('Ad zorunludur.');
    const commissionRate = Number(form.commissionRate.replace(',', '.') || '0');
    if (!Number.isFinite(commissionRate) || commissionRate < 0 || commissionRate > 100) return setError('Komisyon oranı 0 ile 100 arasında olmalıdır.');
    setSaving(true);
    setError(null);
    const body = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      mobileNo: form.mobileNo.trim() || undefined,
      email: form.email.trim() || undefined,
      notes: form.notes.trim() || undefined,
      commissionRate,
      serviceIds,
      permission,
    };
    try {
      if (employeeId) {
        await api.myBusiness.updateEmployee(employeeId, body);
        router.back();
      } else {
        // Yeni çalışanın kartı açık kalır: sıradaki adım davet kodunu göndermek.
        const created = await api.myBusiness.createEmployee(body);
        setEmployee(created);
        router.setParams({ id: String(created.no) });
      }
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  async function remove() {
    if (!employeeId || !(await confirm('Çalışanı sil', `${form.firstName} ${form.lastName} silinsin mi?`, 'Sil', true))) return;
    try {
      await api.myBusiness.deleteEmployee(employeeId);
      router.back();
    } catch (e) {
      notify('Silinemedi', errorMessage(e));
    }
  }

  return (
    <FormScreen
      title={employeeId ? 'Çalışanı düzenle' : 'Yeni çalışan'}
      submitTitle={employeeId ? 'Kaydet' : 'Çalışanı ekle'}
      onSubmit={save}
      saving={saving}
      loading={loading}
      error={error}>
      {employee ? (
        <EmployeeAccessSection employee={employee} onChange={setEmployee} />
      ) : (
        <InfoNote>Çalışanı ekledikten sonra burada davet kodu oluşturup gönderebilirsiniz.</InfoNote>
      )}
      <TextField label="Ad" value={form.firstName} onChangeText={set('firstName')} />
      <TextField label="Soyad" value={form.lastName} onChangeText={set('lastName')} />
      <TextField label="Telefon" value={form.mobileNo} onChangeText={set('mobileNo')} keyboardType="phone-pad" />
      <TextField label="E-posta" value={form.email} onChangeText={set('email')} keyboardType="email-address" autoCapitalize="none" />

      <View style={styles.sections}>
        <Section title="Verdiği hizmetler">
          <AppText variant="caption" color={colors.textMuted}>
            Hiçbirini seçmezseniz tüm hizmetleri verebilir.
          </AppText>
          <View style={styles.chips}>
            {services.map((s) => (
              <Chip key={s.no} label={s.name} showCheck selected={serviceIds.includes(s.no)} onPress={() => toggleService(s.no)} />
            ))}
          </View>
        </Section>

        <Section title="Komisyon">
          <TextField label="Komisyon oranı (%)" value={form.commissionRate} onChangeText={set('commissionRate')} keyboardType="decimal-pad" placeholder="0" />
          <AppText variant="caption" color={colors.textMuted}>
            Çalışanın tamamladığı her randevunun ücretinden alacağı pay. Kasa sekmesinde toplamı görürsünüz.
          </AppText>
        </Section>

        <Section title="Yetkiler">
          <ListGroup>
            <SwitchRow title="Tüm randevuları görebilir" value={permission.appointmentsSee} onChange={(v) => setPermission((p) => ({ ...p, appointmentsSee: v }))} />
            <SwitchRow title="Kendi randevularını onaylayabilir" value={permission.appointmentsManage} onChange={(v) => setPermission((p) => ({ ...p, appointmentsManage: v }))} />
            <SwitchRow title="Müşteri ekleyebilir" value={permission.addedCustomer} onChange={(v) => setPermission((p) => ({ ...p, addedCustomer: v }))} />
            <SwitchRow title="Kazanç ve kasayı görebilir" value={permission.gainSee} onChange={(v) => setPermission((p) => ({ ...p, gainSee: v }))} />
          </ListGroup>
        </Section>
      </View>

      <TextField label="Not" value={form.notes} onChangeText={set('notes')} multiline />

      {employeeId ? (
        <View style={styles.timeOff}>
          <EmployeeTimeOffSection employeeId={employeeId} />
        </View>
      ) : (
        <InfoNote>İzin / dışarıda olduğu saatleri, çalışanı kaydettikten sonra buradan ekleyebilirsiniz.</InfoNote>
      )}
      {employeeId ? <Button title="Çalışanı sil" variant="danger" icon={Trash2} onPress={remove} /> : null}
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
  sections: { gap: spacing.xl, marginVertical: spacing.xs },
  timeOff: { gap: spacing.md, marginVertical: spacing.xs },
});
