import { Platform, Share } from 'react-native';

import { api } from '@/api';
import { notify } from '@/components/ui/dialogs';
import { errorMessage } from '@/hooks/use-api';

/** Metni cihazın paylaşım penceresinde (WhatsApp, SMS…) açar; tarayıcıda pencere yoksa kopyalar. */
export async function shareText(title: string, message: string) {
  if (Platform.OS === 'web' && !globalThis.navigator?.share) {
    try {
      await globalThis.navigator.clipboard.writeText(message);
      notify('Mesaj kopyalandı', message);
    } catch {
      notify(title, message);
    }
    return;
  }
  try {
    await Share.share({ title, message });
  } catch (e) {
    if ((e as Error)?.name !== 'AbortError') notify(title, message);
  }
}

/** İşletme sayfasının bağlantısını cihazın paylaşım penceresinde açar. */
export async function shareBusiness(businessId: number) {
  let share;
  try {
    share = await api.businesses.share(businessId);
  } catch (e) {
    notify('Paylaşılamadı', errorMessage(e));
    return;
  }
  const { url, title, text } = share;

  if (Platform.OS === 'web' && !globalThis.navigator?.share) {
    // Paylaşım penceresi olmayan tarayıcı: bağlantı kopyalanır, o da olmazsa gösterilir.
    try {
      await globalThis.navigator.clipboard.writeText(url);
      notify('Bağlantı kopyalandı', url);
    } catch {
      notify('Sayfa bağlantısı', url);
    }
    return;
  }
  try {
    // Android `url` alanını yok sayar; bağlantı metne eklenir.
    await Share.share(Platform.OS === 'android' ? { title, message: `${text} ${url}` } : { title, message: text, url });
  } catch (e) {
    // Web'de paylaşım penceresini kapatmak da hata olarak gelir.
    if ((e as Error)?.name !== 'AbortError') notify('Paylaşılamadı', url);
  }
}
