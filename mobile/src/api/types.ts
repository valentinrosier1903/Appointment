// API sözleşmesi: Appointment.Service/DTOs ile birebir aynı alan adları (camelCase).

export type Role = 'Business' | 'Customer';
export type AppointmentStatus = 'Pending' | 'Approved' | 'Cancelled' | 'Completed';
export type DayOfWeek = 'Sunday' | 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday';

export interface ServiceResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: Record<string, string[]>;
}

export interface AuthUser {
  id: number;
  role: Role;
  name: string;
  email: string;
  /** Diğer role (işletme ↔ müşteri) geçilebilir mi? */
  canSwitchRole: boolean;
}

export type ExternalProvider = 'Google' | 'Facebook' | 'Apple';

export interface ExternalProviderInfo {
  provider: ExternalProvider;
  enabled: boolean;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: AuthUser;
}

export interface Sector {
  no: number;
  name: string;
  description?: string;
}

export interface BusinessSummary {
  no: number;
  name: string;
  businessSectorId: number;
  sectorName?: string;
  city?: string;
  address?: string;
  logoPath?: string;
  serviceCount: number;
  minPrice?: number;
  latitude?: number | null;
  longitude?: number | null;
  /** Aramada konum verildiyse kuş uçuşu mesafe (km). */
  distanceKm?: number | null;
  isFavorite: boolean;
}

export interface BusinessSearchQuery {
  search?: string;
  sectorId?: number;
  city?: string;
  latitude?: number;
  longitude?: number;
  radiusKm?: number;
  onlyWithLocation?: boolean;
}

export interface BusinessInfo {
  address?: string | null;
  city?: string | null;
  region?: string | null;
  country?: string | null;
  postalCode?: string | null;
  notes?: string | null;
  company?: string | null;
  companyPhone?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  logoPath?: string | null;
}

export interface BusinessService {
  no: number;
  businessId: number;
  name: string;
  description?: string;
  price: number;
  duration: number;
  order: number;
}

export interface WorkHour {
  dayOfWeek: DayOfWeek;
  startHour: string; // "09:00:00"
  endHour: string;
  isActive: boolean;
}

export interface EmployeeSummary {
  no: number;
  fullName: string;
  profileImagePath?: string;
  serviceIds: number[];
}

export interface BusinessDetail {
  no: number;
  name: string;
  businessSectorId: number;
  sectorName?: string;
  mail: string;
  phoneCountryCode: string;
  phoneNumber: string;
  authorisedName: string;
  info: BusinessInfo;
  services: BusinessService[];
  workHours: WorkHour[];
  employees: EmployeeSummary[];
  isFavorite: boolean;
}

export interface EmployeePermission {
  gainSee: boolean;
  appointmentsSee: boolean;
  addedCustomer: boolean;
}

export interface Employee {
  no: number;
  businessId: number;
  firstName: string;
  lastName: string;
  fullName: string;
  mobileNo?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  notes?: string;
  profileImagePath?: string;
  serviceIds: number[];
  permission: EmployeePermission;
}

export interface Customer {
  no: number;
  name: string;
  email: string;
  phoneCountryCode: string;
  mobileNo: string;
  linkedBusinessId?: number | null;
  address?: string;
  phone?: string;
  city?: string;
  region?: string;
  country?: string;
  postalCode?: string;
  notes?: string;
  company?: string;
  companyPhone?: string;
}

export interface Appointment {
  no: number;
  businessId: number;
  businessName: string;
  employeeId?: number;
  employeeName?: string;
  customerId: number;
  customerName: string;
  customerMobileNo?: string;
  businessServiceId: number;
  serviceName: string;
  price: number;
  appointmentDate: string; // "2026-12-14"
  startHour: string;
  endHour: string;
  notes?: string;
  status: AppointmentStatus;
  createdAt: string;
}

export interface AvailableSlot {
  startHour: string;
  endHour: string;
}

// İstek gövdeleri
export interface RegisterBusinessRequest {
  name: string;
  businessSectorId: number;
  mail: string;
  phoneCountryCode?: string;
  phoneNumber: string;
  authorisedName: string;
  password: string;
  city?: string;
}

export interface RegisterCustomerRequest {
  name: string;
  email: string;
  phoneCountryCode: string;
  mobileNo: string;
  password: string;
}

export interface SaveServiceRequest {
  name: string;
  description?: string;
  price: number;
  duration: number;
  order: number;
}

export interface SaveEmployeeRequest {
  firstName: string;
  lastName: string;
  mobileNo?: string;
  email?: string;
  notes?: string;
  serviceIds: number[];
  permission: EmployeePermission;
}

export interface UpdateBusinessRequest {
  name: string;
  businessSectorId: number;
  phoneCountryCode: string;
  phoneNumber: string;
  authorisedName: string;
}

export interface UpdateCustomerRequest {
  name: string;
  phoneCountryCode: string;
  mobileNo: string;
  city?: string;
  address?: string;
}

export interface CreateAppointmentRequest {
  businessId: number;
  businessServiceId: number;
  employeeId?: number;
  appointmentDate: string;
  startHour: string;
  notes?: string;
}
