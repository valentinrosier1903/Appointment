import { api } from '@/api';
import { FinanceBoard } from '@/screens/FinanceBoard';

export default function FinanceScreen() {
  return <FinanceBoard source={api.myBusiness} editable />;
}
