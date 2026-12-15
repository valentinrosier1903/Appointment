import { GOOGLE_IOS_CLIENT_ID, GOOGLE_WEB_CLIENT_ID } from '@/constants/social';
import type { SocialTokenResult } from './google-sign-in';

export type { SocialTokenResult } from './google-sign-in';

const NEEDS_BUILD = 'Google ile giriş Expo Go içinde çalışmaz; uygulamanın geliştirme derlemesi (development build) gerekir.';

/**
 * Google'ın native giriş penceresini açar ve API'ye gönderilecek id_token'ı döner.
 * Kütüphane native kod içerdiği için Expo Go'da yüklenemez; bu yüzden ihtiyaç anında içe aktarılır.
 */
export async function getGoogleIdToken(): Promise<SocialTokenResult> {
  let lib: typeof import('@react-native-google-signin/google-signin');
  try {
    lib = await import('@react-native-google-signin/google-signin');
  } catch {
    return { status: 'unavailable', message: NEEDS_BUILD };
  }
  const { GoogleSignin, isErrorWithCode, isSuccessResponse, statusCodes } = lib;

  try {
    // webClientId: id_token'ın "aud" alanı bu olur ve API bununla doğrular.
    GoogleSignin.configure({ webClientId: GOOGLE_WEB_CLIENT_ID, iosClientId: GOOGLE_IOS_CLIENT_ID });
    await GoogleSignin.hasPlayServices({ showPlayServicesUpdateDialog: true });
    // Önceki hesap hatırlanmasın: her seferinde hesap seçimi gösterilsin.
    await GoogleSignin.signOut().catch(() => undefined);
    const response = await GoogleSignin.signIn();
    if (!isSuccessResponse(response)) return { status: 'cancelled' };
    const token = response.data.idToken;
    if (!token) return { status: 'unavailable', message: 'Google kimlik bilgisi alınamadı. Lütfen tekrar deneyin.' };
    return { status: 'success', token };
  } catch (e) {
    if (isErrorWithCode(e)) {
      if (e.code === statusCodes.SIGN_IN_CANCELLED || e.code === statusCodes.IN_PROGRESS) return { status: 'cancelled' };
      if (e.code === statusCodes.PLAY_SERVICES_NOT_AVAILABLE)
        return { status: 'unavailable', message: 'Bu cihazda Google Play Hizmetleri kullanılamıyor.' };
      // Android'de en sık neden: Google Cloud'daki Android client'ın SHA-1 / paket adı uygulamayla eşleşmiyor.
      return { status: 'unavailable', message: `Google ile giriş başarısız oldu (${e.code}).` };
    }
    return { status: 'unavailable', message: NEEDS_BUILD };
  }
}
