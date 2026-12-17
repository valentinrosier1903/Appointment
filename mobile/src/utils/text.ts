/** Arama için sadeleştirir: "İstanbul" → "istanbul", "Şişli" → "sisli". Türkçe karakter yazılmasa da eşleşir. */
export const fold = (s: string) =>
  s.toLocaleLowerCase('tr-TR').normalize('NFD').replace(/[̀-ͯ]/g, '').replace(/ı/g, 'i').trim();

/** Aranan metinle başlayanlar önce, içinde geçenler sonra. */
export function searchOptions(options: readonly string[], query: string): readonly string[] {
  const q = fold(query);
  if (!q) return options;
  const starts: string[] = [];
  const contains: string[] = [];
  for (const option of options) {
    const at = fold(option).indexOf(q);
    if (at === 0) starts.push(option);
    else if (at > 0) contains.push(option);
  }
  return [...starts, ...contains];
}

/** Ad (Türkçe karakter duyarsız) veya telefon rakamlarıyla kişi arama. */
export function searchPeople<T extends { name: string; mobileNo: string }>(people: T[], query: string): T[] {
  const q = fold(query);
  if (!q) return people;
  const digits = query.replace(/\D/g, '').replace(/^0+/, '');
  return people.filter((p) => fold(p.name).includes(q) || (digits.length > 0 && p.mobileNo.includes(digits)));
}
