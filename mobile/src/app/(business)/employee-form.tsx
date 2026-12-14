import { router, useLocalSearchParams } from 'expo-router';
import { useEffect, useState } from 'react';

import { api, type BusinessService, type EmployeePermission } from '@/api';
import { AppText, Button, Card, Chip, confirm, ErrorBanner, LoadingView, notify, Row, Screen, SectionHeader, SwitchRow, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';

export default function EmployeeFormScreen() {
  const { id } = useLocalSearchParams<{ id?: string }>();
  const employeeId = id ? Number(id) : undefined;
  const [services, setServices] = useState<BusinessService[]>([]);
  const [form, setForm] = useState({ firstName: '', lastName: '', mobileNo: '', email: '', notes: '' });
  const [serviceIds, setServiceIds] = useState<number[]>([]);
  const [permission, setPermission] = useState<EmployeePermission>({ gainSee: false, appointmentsSee: true, addedCustomer: false });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.myBusiness.services(), employeeId ? api.myBusiness.employee(employeeId) : Promise.resolve(null)])
      .then(([s, e]) => {
        setServices(s);
        if (e) {
          setForm({ firstName: e.firstName, lastName: e.lastName, mobileNo: e.mobileNo ?? '', email: e.email ?? '', notes: e.notes ?? '' });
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
    setSaving(true);
    setError(null);
    const body = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      mobileNo: form.mobileNo.trim() || undefined,
      email: form.email.trim() || undefined,
      notes: form.notes.trim() || undefined,
      serviceIds,
      permission,
    };
    try {
      if (employeeId) await api.myBusiness.updateEmployee(employeeId, body);
      else await api.myBusiness.createEmployee(body);
      router.back();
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

  if (loading) return <LoadingView />;

  return (
    <Screen edges={[]}>
      {error ? <ErrorBanner message={error} /> : null}
      <TextField label="Ad" value={form.firstName} onChangeText={set('firstName')} />
      <TextField label="Soyad" value={form.lastName} onChangeText={set('lastName')} />
      <TextField label="Telefon" value={form.mobileNo} onChangeText={set('mobileNo')} keyboardType="phone-pad" />
      <TextField label="E-posta" value={form.email} onChangeText={set('email')} keyboardType="email-address" autoCapitalize="none" />

      <SectionHeader title="Verdiği hizmetler" />
      <AppText variant="caption" style={{ marginBottom: Spacing.sm }}>
        Hiçbirini seçmezseniz tüm hizmetleri verebilir.
      </AppText>
      <Row style={{ flexWrap: 'wrap', marginBottom: Spacing.md }}>
        {services.map((s) => (
          <Chip key={s.no} label={s.name} selected={serviceIds.includes(s.no)} onPress={() => toggleService(s.no)} />
        ))}
      </Row>

      <SectionHeader title="Yetkiler" />
      <Card style={{ marginBottom: Spacing.lg, paddingVertical: Spacing.sm }}>
        <SwitchRow label="Tüm randevuları görebilir" value={permission.appointmentsSee} onChange={(v) => setPermission((p) => ({ ...p, appointmentsSee: v }))} />
        <SwitchRow label="Müşteri ekleyebilir" value={permission.addedCustomer} onChange={(v) => setPermission((p) => ({ ...p, addedCustomer: v }))} />
        <SwitchRow label="Kazanç ve kasayı görebilir" value={permission.gainSee} onChange={(v) => setPermission((p) => ({ ...p, gainSee: v }))} />
      </Card>

      <TextField label="Not" value={form.notes} onChangeText={set('notes')} multiline />
      <Button title={employeeId ? 'Kaydet' : 'Çalışanı ekle'} onPress={save} loading={saving} />
      {employeeId ? <Button title="Çalışanı sil" variant="danger" icon="trash-outline" onPress={remove} style={{ marginTop: Spacing.md, marginBottom: Spacing.xl }} /> : null}
    </Screen>
  );
}
