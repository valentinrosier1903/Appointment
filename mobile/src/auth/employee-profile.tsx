import { createContext, useContext, type ReactNode } from 'react';

import { api, type EmployeeProfile } from '@/api';
import { useApi } from '@/hooks/use-api';

type ProfileState = ReturnType<typeof useApi<EmployeeProfile>>;

const ProfileContext = createContext<ProfileState | null>(null);

/** Çalışanın bilgileri ve yetkileri. Yetkiler işletme tarafından değiştirilebildiği için ekranlar yenilendikçe tazelenir. */
export function EmployeeProfileProvider({ children }: { children: ReactNode }) {
  return <ProfileContext.Provider value={useApi(() => api.employee.me())}>{children}</ProfileContext.Provider>;
}

export function useEmployeeProfile() {
  const ctx = useContext(ProfileContext);
  if (!ctx) throw new Error('useEmployeeProfile, EmployeeProfileProvider içinde kullanılmalı.');
  return ctx;
}
