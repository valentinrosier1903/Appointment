export type SocialTokenResult =
  | { status: 'success'; token: string }
  | { status: 'cancelled' }
  | { status: 'unavailable'; message: string };

/** Web sürümü: Google girişi yalnızca iOS/Android uygulamasında (google-sign-in.native.ts). */
export async function getGoogleIdToken(): Promise<SocialTokenResult> {
  return { status: 'unavailable', message: 'Google ile giriş mobil uygulamada kullanılabilir.' };
}
