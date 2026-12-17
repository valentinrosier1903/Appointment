import { Bell, Calendar, Heart, LogOut, Mail, Map, Moon, Plus, Scissors, Search, Smartphone, Store, Sun, User } from 'lucide-react-native';
import { useState, type ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';

import {
  AppointmentCard,
  AppText,
  Avatar,
  BottomActionBar,
  BusinessCard,
  Button,
  Card,
  Chip,
  ChipScroller,
  DayStrip,
  EmptyState,
  InfoNote,
  ListGroup,
  ListRow,
  NextAppointmentCard,
  PastAppointmentCard,
  PhoneField,
  Screen,
  ScreenHeader,
  Segmented,
  ServiceRow,
  StatTile,
  StatusBadge,
  TabBar,
  TextField,
  TimelineGap,
  TimelineItem,
  TimeSlotGrid,
  type BadgeStatus,
} from '@/components/ui';
import { spacing, useTheme, type ThemePreference } from '@/theme';
import { addDays, formatPrice, parseIsoDate, toIsoDate } from '@/utils/format';
import { DEFAULT_COUNTRY } from '@/utils/phone';

const noop = () => undefined;
const STATUSES: BadgeStatus[] = ['Pending', 'Approved', 'Completed', 'Cancelled', 'Rejected', 'NoShow'];
const DAYS = Array.from({ length: 7 }, (_, i) => {
  const date = addDays(parseIsoDate('2026-12-14'), i);
  return { iso: toIsoDate(date), closed: date.getDay() === 0 };
});
const SLOTS = ['13:00', '13:30', '14:00', '14:30', '15:00', '15:30'].map((time, i) => ({ time, taken: i === 1 || i === 4 }));
const SERVICES = [
  { id: 1, name: 'Saç kesimi', duration: 45, price: 450 },
  { id: 2, name: 'Fön', duration: 30, price: 250 },
  { id: 3, name: 'Boya ve bakım', duration: 120, price: 1850 },
];
const TABS = [
  { key: 'discover', label: 'Keşfet', icon: Search },
  { key: 'map', label: 'Harita', icon: Map },
  { key: 'appointments', label: 'Randevularım', icon: Calendar },
  { key: 'favorites', label: 'Favoriler', icon: Heart },
  { key: 'profile', label: 'Profil', icon: User },
];

/** Yalnızca geliştirmede açılan bileşen vitrini (/showcase). Veriler örnektir. */
export function Showcase() {
  const { preference, setPreference } = useTheme();
  const [chip, setChip] = useState('Tümü');
  const [staff, setStaff] = useState('Elif');
  const [day, setDay] = useState('2026-12-16');
  const [time, setTime] = useState<string | null>('15:30');
  const [picked, setPicked] = useState([1]);
  const [favorite, setFavorite] = useState(true);
  const [tab, setTab] = useState('discover');
  const [country, setCountry] = useState(DEFAULT_COUNTRY);
  const [phone, setPhone] = useState('5321234567');
  const [email, setEmail] = useState('');

  const total = SERVICES.filter((s) => picked.includes(s.id)).reduce((sum, s) => sum + s.price, 0);
  const toggle = (id: number) => setPicked((p) => (p.includes(id) ? p.filter((x) => x !== id) : [...p, id]));

  return (
    <Screen
      footer={
        <>
          <BottomActionBar summary={`${picked.length} hizmet`} price={formatPrice(total)}>
            <Button title="Saat seç" onPress={noop} disabled={picked.length === 0} />
          </BottomActionBar>
          <TabBar items={TABS} activeKey={tab} onPress={setTab} />
        </>
      }>
      <ScreenHeader title="Bileşenler" subtitle="ç ğ ı İ ö ş ü · Ç Ğ I Ö Ş Ü" actions={[{ icon: Bell, label: 'Bildirimler', onPress: noop, dot: true }]} />
      <View style={styles.sections}>
        <Segmented<ThemePreference>
          value={preference}
          onChange={setPreference}
          options={[
            { value: 'system', label: 'Sistem', icon: Smartphone },
            { value: 'light', label: 'Açık', icon: Sun },
            { value: 'dark', label: 'Koyu', icon: Moon },
          ]}
        />

        <Section title="ScreenHeader (küçük)">
          <ScreenHeader small title="Randevu al" subtitle="Salon Işıltı" onBack={noop} actions={[{ icon: Heart, label: 'Favori', onPress: noop }]} />
        </Section>

        <Section title="Button">
          <Button title="Giriş yap" onPress={noop} />
          <Button title="İkincil" variant="secondary" icon={Mail} onPress={noop} />
          <Button title="Sil" variant="danger" onPress={noop} />
          <Button title="Koyu" variant="dark" onPress={noop} />
          <Button title="Yükleniyor" loading onPress={noop} />
          <Button title="Pasif" disabled onPress={noop} />
          <View style={styles.wrap}>
            <Button title="Gider" size="sm" icon={Plus} onPress={noop} />
            <Button title="Metin buton" size="sm" variant="ghost" onPress={noop} />
          </View>
        </Section>

        <Section title="TextField · PhoneField">
          <TextField label="E-posta" icon={Mail} placeholder="ornek@mail.com" value={email} onChangeText={setEmail} />
          <TextField label="Şifre" secureTextEntry placeholder="En az 6 karakter" />
          <TextField label="Ad soyad" defaultValue="A" error="Ad soyad en az 2 karakter olmalı." />
          <PhoneField
            country={country}
            value={phone}
            onChange={(digits, next) => {
              setPhone(digits);
              setCountry(next);
            }}
          />
        </Section>

        <Section title="Chip">
          <ChipScroller>
            {['Tümü', 'Kuaför', 'Berber', 'Güzellik merkezi', 'Tırnak', 'Spa ve masaj'].map((x) => (
              <Chip key={x} label={x} selected={chip === x} showCheck onPress={() => setChip(x)} />
            ))}
          </ChipScroller>
          <ChipScroller>
            {['Fark etmez', 'Elif', 'Çağrı'].map((x) => (
              <Chip key={x} soft label={x} selected={staff === x} onPress={() => setStaff(x)} leading={x === 'Fark etmez' ? undefined : <Avatar name={x} size={24} tone={staff === x ? 'accent' : 'soft'} />} />
            ))}
          </ChipScroller>
        </Section>

        <Section title="StatusBadge">
          <View style={styles.wrap}>
            {STATUSES.map((s) => (
              <StatusBadge key={s} status={s} />
            ))}
          </View>
        </Section>

        <Section title="Avatar">
          <View style={styles.wrap}>
            <Avatar name="Elif Demir" size={40} />
            <Avatar name="İrem Şahin" size={48} tone="neutral" />
            <Avatar name="Çağrı Öz" size={52} />
            <Avatar name="Salon Işıltı" size={64} shape="square" />
            <Avatar name="Salon Işıltı" size={72} shape="square" tone="accent" />
          </View>
        </Section>

        <Section title="Müşteri kartları">
          <NextAppointmentCard date="2026-12-16" businessName="Salon Işıltı" detail="15:30 · Saç kesimi · Elif" status="Pending" onPress={noop} />
          <BusinessCard name="Salon Işıltı" meta="Kuaför · İstanbul · 1,2 km" highlight="Bugün 15:30'da boş · 250 ₺'den" isFavorite={favorite} onPress={noop} onToggleFavorite={() => setFavorite((f) => !f)} />
          <AppointmentCard date="2026-12-16" timeRange="15:30 – 16:15" businessName="Salon Işıltı" detail="Saç kesimi · Elif · 450 ₺" status="Pending" onDirections={noop} onAddToCalendar={noop} onCancel={noop} />
          <PastAppointmentCard date="2026-11-28" businessName="Berber Çınar" detail="Sakal tıraşı" status="Completed" onRebook={noop} />
        </Section>

        <Section title="DayStrip · TimeSlotGrid">
          <DayStrip days={DAYS} value={day} onChange={setDay} />
          <DayStrip days={DAYS} value={day} onChange={setDay} tone="business" />
          <TimeSlotGrid slots={SLOTS} value={time} onChange={setTime} hint="Bugün için kalan saatler" />
        </Section>

        <Section title="ServiceRow">
          <ListGroup>
            {SERVICES.map((s) => (
              <ServiceRow key={s.id} name={s.name} duration={s.duration} price={s.price} selected={picked.includes(s.id)} onPress={() => toggle(s.id)} />
            ))}
          </ListGroup>
        </Section>

        <Section title="İşletme">
          <View style={styles.row}>
            <StatTile label="Randevu" value="8" />
            <StatTile label="Bekleyen" value="2" tone="warning" />
            <StatTile label="Tahmini ciro" value="12.450 ₺" tone="accent" />
          </View>
          <TimelineItem start="10:00" end="10:45" title="Ayşe Yılmaz · Saç kesimi" detail="Elif · 450 ₺" status="Pending" onCall={noop} decline={{ title: 'Reddet', onPress: noop }} accept={{ title: 'Onayla', onPress: noop }} />
          <TimelineGap start="10:45" end="13:00" />
          <TimelineItem start="13:00" end="13:30" title="Gül Şen · Fön" detail="Çağrı · 250 ₺" status="Cancelled" />
        </Section>

        <Section title="ListGroup · Card">
          <ListGroup>
            <ListRow icon={Store} title="İşletme bilgileri" subtitle="Ad, telefon, adres" onPress={noop} />
            <ListRow icon={Scissors} title="Hizmetler" subtitle="3 hizmet" onPress={noop} />
            <ListRow icon={LogOut} title="Çıkış yap" danger onPress={noop} />
          </ListGroup>
          <Card>
            <AppText>Düz kart</AppText>
          </Card>
        </Section>

        <Section title="EmptyState · InfoNote">
          <EmptyState message="Bu ay gider kaydı yok" actionLabel="Kira, malzeme ekle" onAction={noop} />
          <InfoNote>Her çalışan aynı saatte ayrı randevu alabilir. Çalışanı olmayan işletme aynı anda tek randevu alır.</InfoNote>
        </Section>
      </View>
    </Screen>
  );
}

function Section({ title, children }: { title: string; children: ReactNode }) {
  return (
    <View style={styles.section}>
      <AppText variant="section">{title}</AppText>
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  sections: { gap: spacing.xl },
  section: { gap: spacing.sm },
  wrap: { flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: spacing.xs },
  row: { flexDirection: 'row', gap: spacing.xs },
});
