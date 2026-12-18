// API sözleşmesi: Appointment.Service/DTOs ile birebir aynı alan adları (camelCase).

export type Role = 'Business' | 'Customer' | 'Employee';
export type AppointmentStatus = 'Pending' | 'Approved' | 'Cancelled' | 'Completed';
export type DayOfWeek = 'Sunday' | 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday';

export interface ServiceResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: Record<string, string[]>;
}

/** Hesabın geçebileceği bir mod: müşteri, sahibi olduğu işletme ya da çalıştığı bir işletme. */
export interface AuthMode {
  role: Role;
  /** İşletme No, çalışan kaydı No ya da hesap No. */
  id: number;
  /** İşletme ve çalışan modunda işletmenin adı. */
  name: string;
}

/** Tek hesap vardır (accountId); role ve id o an açık olan modu gösterir. */
export interface AuthUser {
  accountId: number;
  id: number;
  role: Role;
  name: string;
  email: string;
  modes: AuthMode[];
}

/** Giriş yapmış kullanıcının hesabına işletme açması. */
export interface OpenBusinessRequest {
  name: string;
  businessSectorId: number;
  phoneCountryCode?: string;
  phoneNumber: string;
  city?: string;
}

export type ExternalProvider = 'Google' | 'Facebook';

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

export interface City {
  plateCode: number;
  name: string;
  districts: string[];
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
  /** Kendi randevularını onaylayabilir, iptal edip tamamlayabilir. */
  appointmentsManage: boolean;
}

/** Çalışan kaydının bir kullanıcı hesabıyla bağı. None: bağlı değil, Invited: davet yanıt bekliyor, Active: kişi kabul etti. */
export type EmployeeAccess = 'None' | 'Invited' | 'Active';

/** Kullanıcıya gelen, yanıt bekleyen ekip daveti. */
export interface EmployeeInvitation {
  /** Kabul / ret bu kimlikle yapılır. */
  id: number;
  businessId: number;
  businessName: string;
  fullName: string;
  expiresAt: string; // UTC ISO
}

/** Giriş yapmış çalışanın kendi görünümü. */
export interface EmployeeProfile {
  no: number;
  fullName: string;
  email: string;
  mobileNo?: string;
  businessId: number;
  businessName: string;
  permission: EmployeePermission;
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
  /** Tamamladığı randevulardan aldığı komisyon yüzdesi (0–100). */
  commissionRate: number;
  serviceIds: number[];
  permission: EmployeePermission;
  access: EmployeeAccess;
  /** false: daveti henüz kabul etmedi; müşterilere görünmez, randevu alamaz. */
  isInTeam: boolean;
  /** Bağlı hesabın ya da davet edilen kişinin e-postası. */
  loginEmail?: string;
  inviteExpiresAt?: string; // UTC ISO
}

export type NotificationType = 'General' | 'AppointmentRequested' | 'AppointmentApproved' | 'AppointmentCancelled' | 'Announcement' | 'EmployeeInvite';

export interface AppNotification {
  no: number;
  /** Alıcı mod. Kişi hangi modda olursa olsun hesabının tüm modlarına gelen bildirimleri alır. */
  role: Role;
  /** Alıcı modun kimliği (işletme No, çalışan kaydı No ya da hesap No). */
  userId: number;
  type: NotificationType;
  title: string;
  body: string;
  appointmentId?: number;
  /** Müşteri bildirimlerinde ilgili işletme. */
  businessId?: number;
  isRead: boolean;
  createdAt: string; // UTC ISO
}

export interface Announcement {
  no: number;
  title: string;
  body: string;
  recipientCount: number;
  createdAt: string; // UTC ISO
}

export interface AnnouncementOverview {
  /** Şu an duyuru gönderilse kaç müşteriye ulaşır. */
  audienceCount: number;
  /** Son 24 saatteki sınırdan kalan gönderim hakkı. */
  remainingToday: number;
  items: Announcement[];
}

export interface Expense {
  no: number;
  date: string;
  amount: number;
  category: string;
  description?: string;
}

export interface SaveExpenseRequest {
  date: string;
  amount: number;
  category: string;
  description?: string;
}

export interface EmployeeEarning {
  employeeId?: number | null;
  employeeName: string;
  completedCount: number;
  revenue: number;
  commission: number;
}

/** Dönem özeti. net = income − expenses − commissions. */
export interface FinanceSummary {
  from: string;
  to: string;
  income: number;
  completedCount: number;
  expectedIncome: number;
  expectedCount: number;
  expenses: number;
  commissions: number;
  net: number;
  employees: EmployeeEarning[];
}

/** Çalışanın randevu alamayacağı saat aralığı. */
export interface EmployeeTimeOff {
  no: number;
  employeeId: number;
  date: string; // "2026-12-14"
  startHour: string; // "13:00:00"
  endHour: string;
  note?: string;
}

export interface SaveEmployeeTimeOffRequest {
  date: string;
  startHour: string;
  endHour: string;
  note?: string;
}

/** İşletme sayfasının paylaşım bağlantısı. */
export interface BusinessShare {
  url: string;
  title: string;
  text: string;
}

/** İşletmenin müşteri listesindeki satır. */
export interface BusinessCustomer {
  /** İşletmenin kendi kaydı; yalnızca dolu olanlar düzenlenip silinebilir. */
  recordNo?: number;
  /** Randevu almış uygulama kullanıcısıysa dolu. */
  customerNo?: number;
  name: string;
  phoneCountryCode: string;
  mobileNo: string;
  email?: string;
  notes?: string;
  appointmentCount: number;
}

export interface Customer {
  no: number;
  name: string;
  email: string;
  phoneCountryCode: string;
  mobileNo: string;
  linkedBusinessId?: number | null;
  /** İşletme duyurularını alıyor mu. */
  announcementsEnabled: boolean;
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

export interface SaveBusinessCustomerRequest {
  name: string;
  phoneCountryCode: string;
  mobileNo: string;
  email?: string;
  notes?: string;
}

export interface ImportCustomersResult {
  added: number;
  alreadyRegistered: number;
  invalid: number;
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
  commissionRate: number;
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
