/**
 * Paylaşılan sayfadan "giriş yap" denince açılacak işletme; giriş ya da kayıt bitince oraya dönülür.
 * Uygulama kapanınca unutulması yeterli olduğu için bellekte tutulur.
 */
let pending: number | null = null;

export const pendingBusiness = {
  get: () => pending,
  set: (id: number | null) => {
    pending = id;
  },
};
