import { Building2, MapPin } from 'lucide-react-native';

import { ErrorBanner, SelectField } from '@/components/ui';
import { useCities } from '@/hooks/use-cities';
import { fold } from '@/utils/text';

/** Aramalı il ve ona bağlı ilçe seçimi. `onDistrictChange` verilmezse yalnızca il sorulur. */
export function CityFields({
  city,
  district = '',
  onCityChange,
  onDistrictChange,
  placeholder = 'İl seçin',
  error,
}: {
  city: string;
  district?: string;
  onCityChange: (city: string) => void;
  onDistrictChange?: (district: string) => void;
  placeholder?: string;
  error?: string;
}) {
  const { cities, error: loadError, reload } = useCities();
  // Liste gelmeden önce elle yazılmış değerler ("antalya") listedeki karşılığıyla gösterilir.
  const current = cities.find((c) => fold(c.name) === fold(city));
  const districts = current?.districts ?? [];
  const cityName = current?.name ?? city;

  return (
    <>
      {loadError ? <ErrorBanner message={`İl listesi yüklenemedi. ${loadError}`} onRetry={() => void reload()} /> : null}
      <SelectField
        label="İl"
        icon={MapPin}
        value={cityName}
        onChange={(next) => {
          if (next === cityName) return;
          onCityChange(next);
          onDistrictChange?.('');
        }}
        options={cities.map((c) => c.name)}
        placeholder={placeholder}
        searchPlaceholder="İl ara"
        disabled={cities.length === 0}
        error={error}
      />
      {onDistrictChange ? (
        <SelectField
          label="İlçe"
          icon={Building2}
          value={districts.find((d) => fold(d) === fold(district)) ?? district}
          onChange={onDistrictChange}
          options={districts}
          placeholder={city ? 'İlçe seçin' : 'Önce il seçin'}
          searchPlaceholder={`${cityName} ilçelerinde ara`}
          disabled={districts.length === 0}
        />
      ) : null}
    </>
  );
}
