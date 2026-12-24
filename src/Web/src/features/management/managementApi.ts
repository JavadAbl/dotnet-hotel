import { apiFetch } from '../../api/client';

export type Page<T> = { items: T[]; page: number; pageSize: number; totalCount: number };
export type Guest = { id: string; name: string; email: string; phone: string | null; nationality: string | null; dateOfBirth: string | null; address: string | null; identityDocumentType: string | null; identityDocumentNumber: string | null; notes: string | null; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type EmployeeType = { id: string; name: string; description: string | null; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type Employee = { id: string; name: string; email: string; phone: string | null; hireDate: string; isActive: boolean; notes: string | null; identityUserId: string | null; employeeTypes: EmployeeType[]; createdAtUtc: string; updatedAtUtc: string };
export type RoomType = { id: string; name: string; description: string | null; maximumOccupancy: number; bedConfiguration: string | null; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type Room = { id: string; roomNumber: string; floor: number; roomTypeId: string; roomTypeName: string; housekeepingStatus: HousekeepingStatus; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type HousekeepingStatus = 'Available' | 'Occupied' | 'Cleaning' | 'Maintenance';

const query = (params: Record<string, string | number | boolean | undefined>) => {
  const values = Object.entries(params).filter(([, value]) => value !== undefined).map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(String(value))}`);
  return values.length ? `?${values.join('&')}` : '';
};

export function listGuests(search = '', page = 1, isActive?: boolean) { return apiFetch<Page<Guest>>(`/api/v1/guests${query({ search: search || undefined, page, isActive })}`); }
export function createGuest(input: Omit<Guest, 'id' | 'isActive' | 'createdAtUtc' | 'updatedAtUtc'>) { return apiFetch<Guest>('/api/v1/guests', { method: 'POST', body: JSON.stringify(input) }); }
export function updateGuest(id: string, input: Omit<Guest, 'id' | 'createdAtUtc' | 'updatedAtUtc'>) { return apiFetch<Guest>(`/api/v1/guests/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteGuest(id: string) { return apiFetch<void>(`/api/v1/guests/${id}`, { method: 'DELETE' }); }

export function listEmployeeTypes(search = '', page = 1) { return apiFetch<Page<EmployeeType>>(`/api/v1/employee-types${query({ search, page })}`); }
export function createEmployeeType(input: { name: string; description: string }) { return apiFetch<EmployeeType>('/api/v1/employee-types', { method: 'POST', body: JSON.stringify(input) }); }
export function updateEmployeeType(id: string, input: { name: string; description: string; isActive: boolean }) { return apiFetch<EmployeeType>(`/api/v1/employee-types/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteEmployeeType(id: string) { return apiFetch<void>(`/api/v1/employee-types/${id}`, { method: 'DELETE' }); }

export function listEmployees(search = '', employeeTypeId?: string, page = 1, isActive?: boolean) { return apiFetch<Page<Employee>>(`/api/v1/employees${query({ search, employeeTypeId, page, isActive })}`); }
export function createEmployee(input: { name: string; email: string; phone: string; hireDate: string; notes: string; identityUserId: string; employeeTypeIds: string[] }) { return apiFetch<Employee>('/api/v1/employees', { method: 'POST', body: JSON.stringify(input) }); }
export function updateEmployee(id: string, input: { name: string; email: string; phone: string; hireDate: string; notes: string; identityUserId: string; employeeTypeIds: string[]; isActive: boolean }) { return apiFetch<Employee>(`/api/v1/employees/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteEmployee(id: string) { return apiFetch<void>(`/api/v1/employees/${id}`, { method: 'DELETE' }); }

export function listRoomTypes(search = '', page = 1) { return apiFetch<Page<RoomType>>(`/api/v1/room-types${query({ search, page })}`); }
export function createRoomType(input: { name: string; description: string; maximumOccupancy: number; bedConfiguration: string }) { return apiFetch<RoomType>('/api/v1/room-types', { method: 'POST', body: JSON.stringify(input) }); }
export function updateRoomType(id: string, input: { name: string; description: string; maximumOccupancy: number; bedConfiguration: string; isActive: boolean }) { return apiFetch<RoomType>(`/api/v1/room-types/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteRoomType(id: string) { return apiFetch<void>(`/api/v1/room-types/${id}`, { method: 'DELETE' }); }

export function listRooms(search = '', roomTypeId?: string, housekeepingStatus?: HousekeepingStatus, page = 1, isActive?: boolean) { return apiFetch<Page<Room>>(`/api/v1/rooms${query({ search, roomTypeId, housekeepingStatus, page, isActive })}`); }
export function createRoom(input: { roomNumber: string; floor: number; roomTypeId: string; housekeepingStatus: HousekeepingStatus }) { return apiFetch<Room>('/api/v1/rooms', { method: 'POST', body: JSON.stringify(input) }); }
export function updateRoom(id: string, input: { roomNumber: string; floor: number; roomTypeId: string; housekeepingStatus: HousekeepingStatus; isActive: boolean }) { return apiFetch<Room>(`/api/v1/rooms/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteRoom(id: string) { return apiFetch<void>(`/api/v1/rooms/${id}`, { method: 'DELETE' }); }
