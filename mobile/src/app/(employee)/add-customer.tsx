import { api } from '@/api';
import { notify } from '@/components/ui';
import { CustomerForm } from '@/screens/CustomerForm';

/** Çalışan müşteri listesini görmez; kaydedildiği ayrıca bildirilir. */
export default function AddCustomerScreen() {
  return (
    <CustomerForm
      onAdd={async (body) => {
        await api.employee.addCustomer(body);
        notify('Müşteri eklendi', body.name);
      }}
    />
  );
}
