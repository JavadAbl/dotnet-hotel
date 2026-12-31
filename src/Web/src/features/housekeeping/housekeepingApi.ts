import { apiFetch } from '../../api/client';

export type HousekeepingTaskType = 'CheckoutCleaning' | 'Custom';
export type HousekeepingTaskStatus = 'Pending' | 'InProgress' | 'Done';
export type HousekeepingTask = {
  id: string;
  type: HousekeepingTaskType;
  description: string;
  roomId: string | null;
  roomNumber: string | null;
  reservationId: string | null;
  assignedEmployeeId: string | null;
  assignedEmployeeName: string | null;
  status: HousekeepingTaskStatus;
  isUrgent: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
};
export type HousekeepingCleaner = { id: string; name: string; email: string };
export type WebPushSubscriptionInput = { endpoint: string; p256dh: string; auth: string };

export function listHousekeepingTasks(signal?: AbortSignal) {
  return apiFetch<HousekeepingTask[]>('/api/v1/housekeeping/tasks', { signal });
}

export function listHousekeepingCleaners(signal?: AbortSignal) {
  return apiFetch<HousekeepingCleaner[]>('/api/v1/housekeeping/cleaners', { signal });
}

export function createHousekeepingTask(input: { description: string; roomId: string | null; assignedEmployeeId: string | null }) {
  return apiFetch<HousekeepingTask>('/api/v1/housekeeping/tasks', { method: 'POST', body: JSON.stringify(input) });
}

export function setHousekeepingTaskStatus(id: string, status: HousekeepingTaskStatus) {
  return apiFetch<HousekeepingTask>(`/api/v1/housekeeping/tasks/${id}/status`, { method: 'PUT', body: JSON.stringify({ status }) });
}

export function assignHousekeepingTask(id: string, employeeId: string | null) {
  return apiFetch<HousekeepingTask>(`/api/v1/housekeeping/tasks/${id}/assignment`, { method: 'PUT', body: JSON.stringify({ employeeId }) });
}

export function reopenHousekeepingTask(id: string) {
  return apiFetch<HousekeepingTask>(`/api/v1/housekeeping/tasks/${id}/reopen`, { method: 'POST' });
}

export function getPushPublicKey(signal?: AbortSignal) {
  return apiFetch<{ publicKey: string | null }>('/api/v1/housekeeping/push/public-key', { signal });
}

export function registerPushSubscription(input: WebPushSubscriptionInput) {
  return apiFetch<void>('/api/v1/housekeeping/push/subscriptions', { method: 'POST', body: JSON.stringify(input) });
}

export function removePushSubscription(endpoint: string) {
  return apiFetch<void>('/api/v1/housekeeping/push/subscriptions/remove', { method: 'POST', body: JSON.stringify({ endpoint }) });
}
