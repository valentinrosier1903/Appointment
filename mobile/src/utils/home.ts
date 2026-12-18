import type { Href } from 'expo-router';

import type { Role } from '@/api';

const HOME: Record<Role, Href> = { Business: '/(business)/(tabs)', Customer: '/(customer)/(tabs)', Employee: '/(employee)/(tabs)' };

/** Rolün ana ekranı. */
export const homeOf = (role: Role): Href => HOME[role];
