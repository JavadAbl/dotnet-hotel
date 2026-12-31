import { apiFetch } from '../../api/client';

export type Page<T> = { items: T[]; page: number; pageSize: number; totalCount: number };
export type Guest = { id: string; name: string; email: string; phone: string | null; nationality: string | null; dateOfBirth: string | null; address: string | null; identityDocumentType: string | null; identityDocumentNumber: string | null; notes: string | null; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type EmployeeType = { id: string; name: string; description: string | null; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type Employee = { id: string; name: string; email: string; phone: string | null; hireDate: string; isActive: boolean; notes: string | null; identityUserId: string | null; employeeTypes: EmployeeType[]; createdAtUtc: string; updatedAtUtc: string };
export type RoomType = { id: string; name: string; description: string | null; maximumOccupancy: number; bedConfiguration: string | null; dailyRate: number; isActive: boolean; createdAtUtc: string; updatedAtUtc: string };
export type Room = { id: string; roomNumber: string; floor: number; roomTypeId: string; roomTypeName: string; housekeepingStatus: HousekeepingStatus; isActive: boolean; gridRow: number; gridColumn: number; createdAtUtc: string; updatedAtUtc: string };
export type HousekeepingStatus = 'Available' | 'Occupied' | 'Cleaning' | 'Maintenance';
export type Floor = { id: string; number: number; name: string; isActive: boolean; rooms: Room[] };
export type AvailabilityRoom = { id: string; roomNumber: string; floor: number; roomTypeId: string; roomTypeName: string; housekeepingStatus: HousekeepingStatus; isAvailable: boolean; gridRow: number; gridColumn: number; dailyRate: number; requiresCleaning: boolean };
export type AvailabilityFloor = { number: number; name: string; rooms: AvailabilityRoom[] };
export type ReservationStatus = 'Draft' | 'Confirmed' | 'CheckedIn' | 'CheckedOut' | 'Cancelled' | 'NoShow';
export type PaymentStatus = 'Pending' | 'PartiallyPaid' | 'Paid' | 'Refunded';
export type ReservationRoom = { roomId: string; roomNumber: string; floor: number; roomTypeName: string; dailyRate: number };
export type Reservation = { id: string; guestId: string; guestName: string; checkInDate: string; checkOutDate: string; status: ReservationStatus; paymentStatus: PaymentStatus; nightlyRate: number; paymentAmount: number; totalAmount: number; notes: string | null; rooms: ReservationRoom[]; createdAtUtc: string; updatedAtUtc: string };
export type ReceptionRoom = { roomId: string; roomNumber: string; floor: number; roomTypeName: string; housekeepingStatus: HousekeepingStatus };
export type ReceptionSituation = { reservationId: string; guestId: string; guestName: string; guestEmail: string; guestPhone: string | null; checkInDate: string; checkOutDate: string; status: ReservationStatus; paymentStatus: PaymentStatus; paymentAmount: number; totalAmount: number; rooms: ReceptionRoom[] };

const query = (params: Record<string, string | number | boolean | undefined>) => {
  const values = Object.entries(params).filter(([, value]) => value !== undefined).map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(String(value))}`);
  return values.length ? `?${values.join('&')}` : '';
};

export function listGuests(search = '', page = 1, isActive?: boolean, pageSize = 20, signal?: AbortSignal) { return apiFetch<Page<Guest>>(`/api/v1/guests${query({ search: search || undefined, page, pageSize, isActive })}`, { signal }); }
export function createGuest(input: Omit<Guest, 'id' | 'isActive' | 'createdAtUtc' | 'updatedAtUtc'>) { return apiFetch<Guest>('/api/v1/guests', { method: 'POST', body: JSON.stringify(input) }); }
export function updateGuest(id: string, input: Omit<Guest, 'id' | 'createdAtUtc' | 'updatedAtUtc'>) { return apiFetch<Guest>(`/api/v1/guests/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteGuest(id: string) { return apiFetch<void>(`/api/v1/guests/${id}`, { method: 'DELETE' }); }

export function listEmployeeTypes(search = '', page = 1) { return apiFetch<Page<EmployeeType>>(`/api/v1/employee-types${query({ search, page })}`); }
export function createEmployeeType(input: { name: string; description: string }) { return apiFetch<EmployeeType>('/api/v1/employee-types', { method: 'POST', body: JSON.stringify(input) }); }
export function updateEmployeeType(id: string, input: { name: string; description: string; isActive: boolean }) { return apiFetch<EmployeeType>(`/api/v1/employee-types/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteEmployeeType(id: string) { return apiFetch<void>(`/api/v1/employee-types/${id}`, { method: 'DELETE' }); }

export function listEmployees(search = '', employeeTypeId?: string, page = 1, isActive?: boolean) { return apiFetch<Page<Employee>>(`/api/v1/employees${query({ search, employeeTypeId, page, isActive })}`); }
export function createEmployee(input: { name: string; email: string; phone: string; hireDate: string; notes: string; employeeTypeIds: string[]; password?: string }) { return apiFetch<Employee>('/api/v1/employees', { method: 'POST', body: JSON.stringify(input) }); }
export function updateEmployee(id: string, input: { name: string; email: string; phone: string; hireDate: string; notes: string; identityUserId: string; employeeTypeIds: string[]; isActive: boolean }) { return apiFetch<Employee>(`/api/v1/employees/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteEmployee(id: string) { return apiFetch<void>(`/api/v1/employees/${id}`, { method: 'DELETE' }); }

export function listRoomTypes(search = '', page = 1) { return apiFetch<Page<RoomType>>(`/api/v1/room-types${query({ search, page })}`); }
export function createRoomType(input: { name: string; description: string; maximumOccupancy: number; bedConfiguration: string; dailyRate: number }) { return apiFetch<RoomType>('/api/v1/room-types', { method: 'POST', body: JSON.stringify(input) }); }
export function updateRoomType(id: string, input: { name: string; description: string; maximumOccupancy: number; bedConfiguration: string; dailyRate: number; isActive: boolean }) { return apiFetch<RoomType>(`/api/v1/room-types/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteRoomType(id: string) { return apiFetch<void>(`/api/v1/room-types/${id}`, { method: 'DELETE' }); }

export function listRooms(search = '', roomTypeId?: string, housekeepingStatus?: HousekeepingStatus, page = 1, isActive?: boolean) { return apiFetch<Page<Room>>(`/api/v1/rooms${query({ search, roomTypeId, housekeepingStatus, page, isActive })}`); }
export function createRoom(input: { roomNumber: string; floor: number; roomTypeId: string; housekeepingStatus: HousekeepingStatus }) { return apiFetch<Room>('/api/v1/rooms', { method: 'POST', body: JSON.stringify(input) }); }
export function updateRoom(id: string, input: { roomNumber: string; floor: number; roomTypeId: string; housekeepingStatus: HousekeepingStatus; isActive: boolean }) { return apiFetch<Room>(`/api/v1/rooms/${id}`, { method: 'PUT', body: JSON.stringify(input) }); }
export function deleteRoom(id: string) { return apiFetch<void>(`/api/v1/rooms/${id}`, { method: 'DELETE' }); }

export function getFloorLayout() { return apiFetch<Floor[]>('/api/v1/floors/layout'); }
export function generateFloorLayout(input: { floors: { number: number; roomCount: number; name?: string | null }[] }) { return apiFetch<Floor[]>('/api/v1/floors/layout', { method: 'POST', body: JSON.stringify(input) }); }
export function getAvailability(checkInDate: string, checkOutDate: string) { return apiFetch<AvailabilityFloor[]>(`/api/v1/reservations/availability${query({ checkInDate, checkOutDate })}`); }
export function listReservations() { return apiFetch<Reservation[]>('/api/v1/reservations'); }
export function listReceptionSituations() { return apiFetch<ReceptionSituation[]>('/api/v1/reception/situations'); }
export function createReservation(input: { guestId: string; checkInDate: string; checkOutDate: string; roomIds: string[]; paymentAmount: number; paymentStatus: PaymentStatus; status: ReservationStatus; notes: string }) { return apiFetch<Reservation>('/api/v1/reservations', { method: 'POST', body: JSON.stringify(input) }); }
export function setReservationStatus(id: string, status: ReservationStatus) { return apiFetch<Reservation>(`/api/v1/reservations/${id}/status?status=${encodeURIComponent(status)}`, { method: 'POST' }); }
