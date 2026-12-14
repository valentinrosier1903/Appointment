import { useFocusEffect } from 'expo-router';
import { useCallback, useEffect, useRef, useState } from 'react';

import { ApiError } from '@/api';

/**
 * Basit veri çekme hook'u: ekran her odaklandığında ve deps değiştiğinde yeniden yükler,
 * pull-to-refresh için refresh() döner.
 */
export function useApi<T>(fetcher: () => Promise<T>, deps: unknown[] = []) {
  const [data, setData] = useState<T | undefined>(undefined);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const requestId = useRef(0);
  const fetcherRef = useRef(fetcher);
  const key = JSON.stringify(deps);

  useEffect(() => {
    fetcherRef.current = fetcher;
  });

  const load = useCallback(async (mode: 'refresh' | 'silent') => {
    const id = ++requestId.current;
    if (mode === 'refresh') setRefreshing(true);
    try {
      const result = await fetcherRef.current();
      if (id === requestId.current) {
        setData(result);
        setError(null);
      }
    } catch (e) {
      if (id === requestId.current) setError(e instanceof ApiError ? e.message : 'Bir hata oluştu.');
    } finally {
      if (id === requestId.current) {
        setLoading(false);
        setRefreshing(false);
      }
    }
  }, []);

  useFocusEffect(
    useCallback(() => {
      void load('silent');
      // key: deps değiştiğinde yeniden yükle
      // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [load, key]),
  );

  return {
    data,
    setData,
    error,
    loading: loading && data === undefined,
    refreshing,
    refresh: () => load('refresh'),
    reload: () => load('silent'),
  };
}

export function errorMessage(e: unknown): string {
  return e instanceof ApiError ? e.message : 'Bir hata oluştu.';
}
