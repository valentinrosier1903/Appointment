import { Platform } from 'react-native';

import { COUNTRIES, DEFAULT_COUNTRY, maskLength, type Country } from './phone';

export interface PhoneContact {
  name: string;
  phoneCountryCode: string;
  mobileNo: string;
}

export type ContactsResult =
  | { status: 'ok'; contacts: PhoneContact[]; /** iOS 18+: kullanıcı yalnızca bazı kişilere izin verdi. */ limited: boolean }
  | { status: 'denied' }
  | { status: 'unavailable' };

/** Rehberdeki serbest yazımı ülke kodu + numaraya ayırır; tanınmayan ya da eksik numarada null. */
export function parsePhone(raw: string): { country: Country; digits: string } | null {
  let text = raw.replace(/[^\d+]/g, '').replace(/^00/, '+');
  // "90 532 ..." biçiminde, artısız yazılmış Türkiye numarası
  if (/^90\d{10}$/.test(text)) text = `+${text}`;

  let country = DEFAULT_COUNTRY;
  if (text.startsWith('+')) {
    const match = COUNTRIES.filter((c) => text.startsWith(c.dial)).sort((a, b) => b.dial.length - a.dial.length)[0];
    if (!match) return null;
    country = match;
    text = text.slice(match.dial.length);
  }
  const digits = text.replace(/\D/g, '').replace(/^0+/, '');
  const max = maskLength(country.mask);
  const min = country === DEFAULT_COUNTRY ? max : 6;
  return digits.length < min || digits.length > max ? null : { country, digits };
}

/** Kişinin ilk geçerli numarası; Türkiye cep numarası (5XX) varsa o seçilir. */
function pickPhone(numbers: (string | null | undefined)[]) {
  const parsed = numbers.map((n) => (n ? parsePhone(n) : null)).filter((p) => p !== null);
  return parsed.find((p) => p.country === DEFAULT_COUNTRY && p.digits.startsWith('5')) ?? parsed[0] ?? null;
}

/** İzin ister ve geçerli telefonu olan kişileri ada göre sıralı döner. Rehber yalnızca cihazda okunur. */
export async function loadContacts(): Promise<ContactsResult> {
  if (Platform.OS === 'web') return { status: 'unavailable' };

  // Rehber modülü içermeyen eski bir derleme açılışta değil, yalnızca burada hata versin.
  let contactsModule: typeof import('expo-contacts');
  try {
    contactsModule = await import('expo-contacts');
  } catch {
    return { status: 'unavailable' };
  }
  const { Contact, ContactField, requestPermissionsAsync } = contactsModule;

  const permission = await requestPermissionsAsync();
  if (!permission.granted) return { status: 'denied' };

  const details = await Contact.getAllDetails([ContactField.FULL_NAME, ContactField.PHONES]);
  const byPhone = new Map<string, PhoneContact>();
  for (const { fullName, phones } of details) {
    const phone = pickPhone((phones ?? []).map((p) => p.number));
    const name = fullName?.trim();
    if (!phone || !name) continue;
    const key = `${phone.country.dial}${phone.digits}`;
    if (!byPhone.has(key)) byPhone.set(key, { name, phoneCountryCode: phone.country.dial, mobileNo: phone.digits });
  }
  const contacts = [...byPhone.values()].sort((a, b) => a.name.localeCompare(b.name, 'tr'));
  return { status: 'ok', contacts, limited: permission.accessPrivileges === 'limited' };
}

/** iOS 18+: uygulamanın görebileceği kişileri genişletme penceresi. */
export async function expandContactAccess() {
  const { Contact } = await import('expo-contacts');
  await Contact.presentAccessPicker();
}
