import { useLocalSearchParams } from 'expo-router';

import { BusinessDetail } from '@/screens/BusinessDetail';

export default function BusinessDetailScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  return <BusinessDetail businessId={Number(id)} />;
}
