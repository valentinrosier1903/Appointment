import { Redirect } from 'expo-router';

import { api } from '@/api';
import { useEmployeeProfile } from '@/auth/employee-profile';
import { FinanceBoard } from '@/screens/FinanceBoard';

export default function EmployeeFinanceScreen() {
  const { data: me } = useEmployeeProfile();
  if (!me) return null;
  if (!me.permission.gainSee) return <Redirect href="/(employee)/(tabs)" />;
  return <FinanceBoard source={api.employee} />;
}
