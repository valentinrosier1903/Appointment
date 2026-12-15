import { http } from './client';
import type {
  Appointment,
  AppointmentStatus,
  AuthResponse,
  AvailableSlot,
  BusinessDetail,
  BusinessInfo,
  BusinessSearchQuery,
  BusinessService,
  BusinessSummary,
  CreateAppointmentRequest,
  Customer,
  Employee,
  ExternalProvider,
  ExternalProviderInfo,
  RegisterBusinessRequest,
  RegisterCustomerRequest,
  Role,
  SaveEmployeeRequest,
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
    changePassword: (currentPassword: string, newPassword: string) =>
      http.post<boolean>('/api/auth/change-password', { currentPassword, newPassword }),
    /** İşletme ↔ müşteri profili arasında geçiş; yeni rol için token döner. */
    switchRole: () => http.post<AuthResponse>('/api/auth/switch-role'),
    externalProviders: () => http.get<ExternalProviderInfo[]>('/api/auth/external/providers'),
    externalLogin: (provider: ExternalProvider, token: string, role: Role) =>
      http.post<AuthResponse>('/api/auth/external', { provider, token, role }),
  },

  sectors: () => http.get<Sector[]>('/api/sectors'),

  businesses: {
    search: (query: BusinessSearchQuery) => http.get<BusinessSummary[]>('/api/businesses', { ...query }),
    get: (id: number) => http.get<BusinessDetail>(`/api/businesses/${id}`),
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

  customer: {
    me: () => http.get<Customer>('/api/customers/me'),
    update: (body: UpdateCustomerRequest) => http.put<Customer>('/api/customers/me', body),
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

    customers: () => http.get<Customer[]>('/api/my-business/customers'),
    appointments: (query: { from?: string; to?: string; status?: AppointmentStatus }) =>
      http.get<Appointment[]>('/api/my-business/appointments', query),
    approve: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/approve`),
    cancel: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/cancel`),
    complete: (id: number) => http.post<Appointment>(`/api/my-business/appointments/${id}/complete`),
  },
};
