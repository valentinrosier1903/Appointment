/** Ülke kodu + yerel numara şablonu. `#` bir rakamı temsil eder. */
export interface Country {
  iso: string;
  name: string;
  dial: string;
  flag: string;
  mask: string;
}

export const COUNTRIES: Country[] = [
  { iso: 'TR', name: 'Türkiye', dial: '+90', flag: '🇹🇷', mask: '(###) ### ## ##' },
  { iso: 'DE', name: 'Almanya', dial: '+49', flag: '🇩🇪', mask: '#### #######' },
  { iso: 'GB', name: 'Birleşik Krallık', dial: '+44', flag: '🇬🇧', mask: '#### ######' },
  { iso: 'US', name: 'ABD / Kanada', dial: '+1', flag: '🇺🇸', mask: '(###) ###-####' },
  { iso: 'FR', name: 'Fransa', dial: '+33', flag: '🇫🇷', mask: '# ## ## ## ##' },
  { iso: 'NL', name: 'Hollanda', dial: '+31', flag: '🇳🇱', mask: '# ########' },
  { iso: 'BE', name: 'Belçika', dial: '+32', flag: '🇧🇪', mask: '### ## ## ##' },
  { iso: 'AT', name: 'Avusturya', dial: '+43', flag: '🇦🇹', mask: '### #######' },
  { iso: 'CH', name: 'İsviçre', dial: '+41', flag: '🇨🇭', mask: '## ### ## ##' },
  { iso: 'IT', name: 'İtalya', dial: '+39', flag: '🇮🇹', mask: '### ### ####' },
  { iso: 'ES', name: 'İspanya', dial: '+34', flag: '🇪🇸', mask: '### ## ## ##' },
  { iso: 'GR', name: 'Yunanistan', dial: '+30', flag: '🇬🇷', mask: '### ### ####' },
  { iso: 'BG', name: 'Bulgaristan', dial: '+359', flag: '🇧🇬', mask: '### ### ###' },
  { iso: 'AZ', name: 'Azerbaycan', dial: '+994', flag: '🇦🇿', mask: '## ### ## ##' },
  { iso: 'CY', name: 'Kıbrıs', dial: '+357', flag: '🇨🇾', mask: '## ######' },
  { iso: 'RU', name: 'Rusya', dial: '+7', flag: '🇷🇺', mask: '(###) ###-##-##' },
  { iso: 'UA', name: 'Ukrayna', dial: '+380', flag: '🇺🇦', mask: '## ### ## ##' },
  { iso: 'SA', name: 'Suudi Arabistan', dial: '+966', flag: '🇸🇦', mask: '## ### ####' },
  { iso: 'AE', name: 'Birleşik Arap Emirlikleri', dial: '+971', flag: '🇦🇪', mask: '## ### ####' },
];

export const DEFAULT_COUNTRY = COUNTRIES[0];

export function countryByDial(dial?: string | null): Country {
  return COUNTRIES.find((c) => c.dial === dial) ?? DEFAULT_COUNTRY;
}

export const maskLength = (mask: string) => mask.split('#').length - 1;

/** Yalnızca rakamları bırakır; şablondaki hane sayısını aşmaz. Baştaki 0 atılır (0532 → 532). */
export function cleanDigits(input: string, country: Country): string {
  return input.replace(/\D/g, '').replace(/^0+/, '').slice(0, maskLength(country.mask));
}

/** "5321234567" → "(532) 123 45 67" (yazıldığı kadarını biçimlendirir). */
export function applyMask(digits: string, mask: string): string {
  let out = '';
  let i = 0;
  for (const ch of mask) {
    if (i >= digits.length) break;
    if (ch === '#') out += digits[i++];
    else out += ch;
  }
  return out;
}

/** Şablonun boş hâli: "(___) ___ __ __" */
export const maskPlaceholder = (mask: string) => mask.replace(/#/g, '_');

export const isCompletePhone = (digits: string, country: Country) => digits.length === maskLength(country.mask);

/** Gösterim: "+90 (532) 123 45 67" */
export function formatPhone(dial: string | undefined | null, digits: string): string {
  const country = countryByDial(dial);
  return `${country.dial} ${applyMask(digits, country.mask)}`.trim();
}
