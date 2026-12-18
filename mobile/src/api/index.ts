import { http } from './client';
import type {
  Announcement,
  AnnouncementOverview,
  AppNotification,
  Appointment,
  AppointmentStatus,
  AuthResponse,
  AvailableSlot,
  BusinessCustomer,
  BusinessDetail,
  BusinessInfo,
  BusinessSearchQuery,
  BusinessService,
  BusinessShare,
  BusinessSummary,
  City,
  CreateAppointmentRequest,
  Customer,
  Employee,
  EmployeeInvite,
  EmployeeProfile,
  EmployeeTimeOff,
  Expense,
  FinanceSummary,
  ExternalProvider,
  ExternalProviderInfo,
  ImportCustomersResult,
  RegisterBusinessRequest,
  RegisterCustomerRequest,
  Role,
  SaveBusinessCustomerRequest,
  SaveEmployeeRequest,
  SaveEmployeeTimeOffRequest,
  SaveExpenseRequest,
  SaveServiceRequest,
  Sector,
  UpdateBusinessRequest,
  UpdateCustomerRequest,
  WorkHour,
} from './types';

export * from './types';
export { ApiError } from './client';
export { API_URL } from './config';

export const api = {
  auth: {
    login: (email: string, password: string, role: Role) =>
      http.post<AuthResponse>('/api/auth/login', { email, password, role }),
    registerBusiness: (body: RegisterBusinessRequest) => http.post<AuthResponse>('/api/auth/register/business', body),
    registerCustomer: (body: RegisterCustomerRequest) => http.post<AuthResponse>('/api/auth/register/customer', body),
    /** Çalışan davet koduyla e-posta ve şifresini belirler; oturum açılır. */
    activateEmployee: (code: string, email: string, password: string) =>
      http.post<AuthResponse>('/api/auth/employee/activate', { code, email, password }),
    changePassword: (currentPassword: string, newPassword: string) =>
      http.post<boolean>('/api/auth/change-password', { currentPassword, newPassword }),
    /** Hesap varsa e-postasına 6 haneli sıfırlama kodu gönderir (yanıt her durumda aynıdır). */
    forgotPassword: (email: string, role: Role) => http.post<boolean>('/api/auth/forgot-password', { email, role }),
    /** Kodla yeni şifre belirler; başarılıysa oturum token'ı döner. */
    resetPassword: (email: string, role: Role, code: string, newPassword: string) =>
      http.post<AuthResponse>('/api/auth/reset-password', { email, role, code, newPassword }),
    /** İşletme ↔ müşteri profili arasında geçiş; yeni rol için token döner. */
    switchRole: () => http.post<AuthResponse>('/api/auth/switch-role'),
    /** switchRole 409 dönerse: aynı e-postalı müşteri hesabını şifresiyle işletmeye bağlar ve ona geçer. */
    linkCustomer: (password: string) => http.post<AuthResponse>('/api/auth/link-customer', { password }),
    externalProviders: () => http.get<ExternalProviderInfo[]>('/api/auth/external/providers'),
    externalLogin: (provider: ExternalProvider, token: string, role: Role) =>
      http.post<AuthResponse>('/api/auth/external', { provider, token, role }),
  },

  sectors: () => http.get<Sector[]>('/api/sectors'),
  /** 81 il ve ilçeleri. */
  cities: () => http.get<City[]>('/api/locations/cities'),

  businesses: {
    search: (query: BusinessSearchQuery) => http.get<BusinessSummary[]>('/api/businesses', { ...query }),
    get: (id: number) => http.get<BusinessDetail>(`/api/businesses/${id}`),
    share: (id: number) => http.get<BusinessShare>(`/api/businesses/${id}/share`),
    slots: (id: number, serviceId: number, date: string, employeeId?: number) =>
      http.get<AvailableSlot[]>(`/api/businesses/${id}/available-slots`, { serviceId, date, employeeId }),
  },

  appointments: {
    mine: () => http.get<Appointment[]>('/api/appointments'),
    create: (body: CreateAppointmentRequest) => http.post<Appointment>('/api/appointments', body),
    cancel: (id: number) => http.post<Appointment>(`/api/appointments/${id}/cancel`),
  },

  favorites: {
    list: (coords?: { latitude: number; longitude: number }) => http.get<BusinessSummary[]>('/api/favorites', { ...coords }),
    add: (businessId: number) => http.put<boolean>(`/api/favorites/${businessId}`, {}),
    remove: (businessId: number) => http.delete<boolean>(`/api/favorites/${businessId}`),
  },

  notifications: {
    list: () => http.get<AppNotification[]>('/api/notifications'),
    unreadCount: () => http.get<number>('/api/notifications/unread-count'),
    readAll: () => http.post<boolean>('/api/notifications/read-all'),
    /** Uygulama kapalıyken bildirim alacak telefonu hesaba bağlar. */
    registerDevice: (token: string, platform: string) => http.post<boolean>('/api/notifications/devices', { token, platform }),
    removeDevice: (token: string) => http.delete<boolean>(`/api/notifications/devices?token=${encodeURIComponent(token)}`),
  },

  customer: {
    me: () => http.get<Customer>('/api/customers/me'),
    update: (body: UpdateCustomerRequest) => http.put<Customer>('/api/customers/me', body),
    setAnnouncements: (enabled: boolean) => http.put<Customer>('/api/customers/me/announcements', { enabled }),
  },

  /** Giriş yapmış çalışan. Yetkisi olmayan uçlar 403 döner. */
  employee: {
    me: () => http.get<EmployeeProfile>('/api/employee'),
    appointments: (query: { from?: string; to?: string; status?: AppointmentStatus }) => http.get<Appointment[]>('/api/employee/appointments', query),
    approve: (id: number) => http.post<Appointment>(`/api/employee/appointments/${id}/approve`),
    cancel: (id: number) => http.post<Appointment>(`/api/employee/appointments/${id}/cancel`),
    complete: (id: number) => http.post<Appointment>(`/api/employee/appointments/${id}/complete`),
    financeSummary: (from: string, to: string) => http.get<FinanceSummary>('/api/employee/finance/summary', { from, to }),
    expenses: (from: string, to: string) => http.get<Expense[]>('/api/employee/finance/expenses', { from, to }),
    addCustomer: (body: SaveBusinessCustomerRequest) => http.post<BusinessCustomer>('/api/employee/customers', body),
  },

  myBusiness: {
    get: () => http.get<BusinessDetail>('/api/my-business'),
    update: (body: UpdateBusinessRequest) => http.put<BusinessDetail>('/api/my-business', body),
    updateInfo: (body: BusinessInfo) => http.put<BusinessInfo>('/api/my-business/info', body),

    services: () => http.get<BusinessService[]>('/api/my-business/services'),
    createService: (body: SaveServiceRequest) => http.post<BusinessService>('/api/my-business/services', body),
    updateService: (id: number, body: SaveServiceRequest) => http.put<BusinessService>(`/api/my-business/services/${id}`, body),
    deleteService: (id: number) => http.delete<boolean>(`/api/my-business/services/${id}`),

    workHours: () => http.get<WorkHour[]>('/api/my-business/work-hours'),
    saveWorkHours: (body: WorkHour[]) => http.put<WorkHour[]>('/api/my-business/work-hours', body),

    employees: () => http.get<Employee[]>('/api/my-business/employees'),
    employee: (id: number) => http.get<Employee>(`/api/my-business/employees/${id}`),
    createEmployee: (body: SaveEmployeeRequest) => http.post<Employee>('/api/my-business/employees', body),
    updateEmployee: (id: number, body: SaveEmployeeRequest) => http.put<Employee>(`/api/my-business/employees/${id}`, body),
    deleteEmployee: (id: number) => http.delete<boolean>(`/api/my-business/employees/${id}`),

    /** 7 gün geçerli davet kodu; önceki kod geçersiz olur. */
    inviteEmployee: (id: number) => http.post<EmployeeInvite>(`/api/my-business/employees/${id}/invite`),
    revokeEmployeeAccess: (id: number) => http.delete<boolean>(`/api/my-business/employees/${id}/access`),

    /** Çalışanın bugünden itibaren izin (off) saatleri. */
    timeOffs: (employeeId: number) => http.get<EmployeeTimeOff[]>(`/api/my-business/employees/${employeeId}/time-offs`),
    addTimeOff: (employeeId: number, body: SaveEmployeeTimeOffRequest) =>
      http.post<EmployeeTimeOff>(`/api/my-business/employees/${employeeId}/time-offs`, body),
    deleteTimeOff: (employeeId: number, id: number) =>
      http.delete<boolean>(`/api/my-business/employees/${employeeId}/time-offs/${id}`),

    /** Gelir, gider ve komisyon özeti (tarihler "YYYY-MM-DD", ikisi de dahil). */
    financeSummary: (from: string, to: string) => http.get<FinanceSummary>('/api/my-business/finance/summary', { from, to }),
    expenses: (from: string, to: string) => http.get<Expense[]>('/api/my-business/finance/expenses', { from, to }),
    addExpense: (body: SaveExpenseRequest) => http.post<Expense>('/api/my-business/finance/expenses', body),
    deleteExpense: (id: number) => http.delete<boolean>(`/api/my-business/finance/expenses/${id}`),

    /** İşletmenin eklediği müşteriler ve randevu almış uygulama kullanıcıları. */
    customers: () => http.get<BusinessCustomer[]>('/api/my-business/customers'),
    addCustomer: (body: SaveBusinessCustomerRequest) => http.post<BusinessCustomer>('/api/my-business/customers', body),
    updateCustomer: (id: number, body: SaveBusinessCustomerRequest) => http.put<BusinessCustomer>(`/api/my-business/customers/${id}`, body),
    deleteCustomer: (id: number) => http.delete<boolean>(`/api/my-business/customers/${id}`),
    /** Rehberden toplu ekleme; kayıtlı ve geçersiz numaralar atlanır. */
    importCustomers: (customers: { name: string; phoneCountryCode: string; mobileNo: string }[]) =>
      http.post<ImportCustomersResult>('/api/my-business/customers/import', { customers }),
    /** Müşterilere toplu duyuru. */
    announcements: () => http.get<AnnouncementOverview>('/api/my-business/announcements'),
    sendAnnouncement: (body: { title: string; body: string }) => http.post<Announcement>('/api/my-business/announcements', body),

    appointments: (query: { from?: string; to?: string; status?: AppointmentStatus }) =>
      http.get<Appointment[]>('/api/my-business/appointments', query),
    approve: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/approve`),
    cancel: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/cancel`),
    complete: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/complete`),
  },
};
