import { useCallback, useEffect, useState } from 'react';

import { api, type City } from '@/api';
import { errorMessage } from './use-api';

/** Liste değişmediği için uygulama açıkken bir kez indirilir. */
let cache: City[] | null = null;

export function useCities() {
  const [cities, setCities] = useState<City[]>(cache ?? []);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(
    () =>
      api.cities().then(
        (list) => {
          cache = list;
          setCities(list);
          setError(null);
        },
        (e) => setError(errorMessage(e)),
      ),
    [],
  );

  useEffect(() => {
    if (!cache) void load();
  }, [load]);

  return { cities, error, reload: load };
}
