import { Redirect } from 'expo-router';

import { Showcase } from '@/screens/_Showcase';

/** Bileşen vitrini; yayın sürümünde ana sayfaya yönlendirir. */
export default function ShowcaseRoute() {
  return __DEV__ ? <Showcase /> : <Redirect href="/" />;
}
