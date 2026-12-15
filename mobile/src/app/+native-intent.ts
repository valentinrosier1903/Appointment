/**
 * Sosyal girişten uygulamaya dönen bağlantılar (fb<AppId>://authorize, Google oauth2callback)
 * bir ekran değildir; yönlendirici "sayfa bulunamadı" göstermesin diye köke çevrilir.
 */
export function redirectSystemPath({ path }: { path: string; initial: boolean }) {
  if (/authorize|oauth2callback|oauthredirect/i.test(path)) return '/';
  return path;
}
