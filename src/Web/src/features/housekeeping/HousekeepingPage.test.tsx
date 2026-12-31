import { fireEvent, render, screen, waitFor, within } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AuthContext } from '../auth/AuthContext';
import { ToastProvider } from '../../components/Toast';
import { HousekeepingPage } from './HousekeepingPage';
import {
  assignHousekeepingTask,
  createHousekeepingTask,
  getPushPublicKey,
  listHousekeepingCleaners,
  listHousekeepingTasks,
  reopenHousekeepingTask,
  setHousekeepingTaskStatus,
} from './housekeepingApi';
import { enablePushNotifications, hasPushSubscription } from './pushNotifications';
import { listRooms } from '../management/managementApi';

vi.mock('./housekeepingApi', () => ({
  assignHousekeepingTask: vi.fn(),
  createHousekeepingTask: vi.fn(),
  getPushPublicKey: vi.fn(),
  listHousekeepingCleaners: vi.fn(),
  listHousekeepingTasks: vi.fn(),
  reopenHousekeepingTask: vi.fn(),
  setHousekeepingTaskStatus: vi.fn(),
}));
vi.mock('./pushNotifications', () => ({
  disablePushNotifications: vi.fn(),
  enablePushNotifications: vi.fn(),
  hasPushSubscription: vi.fn(),
}));
vi.mock('../management/managementApi', () => ({ listRooms: vi.fn() }));

afterEach(() => {
  vi.unstubAllGlobals();
  Reflect.deleteProperty(navigator, 'serviceWorker');
  Reflect.deleteProperty(window, 'PushManager');
  Reflect.deleteProperty(window, 'Notification');
});

const mockedTasks = vi.mocked(listHousekeepingTasks);
const mockedCleaners = vi.mocked(listHousekeepingCleaners);
const mockedCreate = vi.mocked(createHousekeepingTask);

describe('HousekeepingPage', () => {
  it('lets a cleaner start and complete an assigned task', async () => {
    mockedTasks.mockResolvedValue([task({ assignedEmployeeId: 'employee-1', assignedEmployeeName: 'Avery Cleaner' })]);
    vi.mocked(getPushPublicKey).mockResolvedValue({ publicKey: null });
    vi.mocked(hasPushSubscription).mockResolvedValue(false);
    vi.mocked(setHousekeepingTaskStatus).mockImplementation(async (_id, status) => task({ status, assignedEmployeeId: 'employee-1', assignedEmployeeName: 'Avery Cleaner' }));
    renderPage({ id: 'cleaner-user', email: 'cleaner@example.com', roles: [], employeeTypes: ['Room Cleaner'] });

    expect(await screen.findByText('Room 104')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Start task' }));
    await waitFor(() => expect(setHousekeepingTaskStatus).toHaveBeenCalledWith('task-1', 'InProgress'));
    fireEvent.click(screen.getByRole('button', { name: 'Mark done' }));
    await waitFor(() => expect(setHousekeepingTaskStatus).toHaveBeenCalledWith('task-1', 'Done'));
  });

  it('lets a manager create general work with default assignment', async () => {
    mockedTasks.mockResolvedValue([]);
    mockedCleaners.mockResolvedValue([{ id: 'employee-1', name: 'Avery Cleaner', email: 'cleaner@example.com' }]);
    vi.mocked(listRooms).mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 });
    vi.mocked(getPushPublicKey).mockResolvedValue({ publicKey: null });
    vi.mocked(hasPushSubscription).mockResolvedValue(false);
    mockedCreate.mockResolvedValue(task({ type: 'Custom', roomId: null, roomNumber: null, description: 'Refill lobby towels', assignedEmployeeId: 'employee-1', assignedEmployeeName: 'Avery Cleaner' }));
    renderPage({ id: 'reception-user', email: 'reception@example.com', roles: [], employeeTypes: ['Reception'] });

    fireEvent.click(await screen.findByRole('button', { name: /Add task/i }));
    const dialog = screen.getByRole('dialog', { name: 'Create custom task' });
    fireEvent.change(within(dialog).getByLabelText('Description'), { target: { value: 'Refill lobby towels' } });
    fireEvent.click(within(dialog).getByRole('button', { name: 'Create task' }));

    await waitFor(() => expect(mockedCreate).toHaveBeenCalledWith({ description: 'Refill lobby towels', roomId: null, assignedEmployeeId: null }));
  });

  it('lets a manager assign an unassigned task and reopen a completed one', async () => {
    mockedTasks.mockResolvedValue([
      task({ id: 'unassigned-task', assignedEmployeeId: null, assignedEmployeeName: null }),
      task({ id: 'done-task', status: 'Done' }),
    ]);
    mockedCleaners.mockResolvedValue([{ id: 'employee-1', name: 'Avery Cleaner', email: 'cleaner@example.com' }]);
    vi.mocked(listRooms).mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 });
    vi.mocked(getPushPublicKey).mockResolvedValue({ publicKey: null });
    vi.mocked(hasPushSubscription).mockResolvedValue(false);
    vi.mocked(assignHousekeepingTask).mockResolvedValue(task({ assignedEmployeeId: 'employee-1', assignedEmployeeName: 'Avery Cleaner' }));
    vi.mocked(reopenHousekeepingTask).mockResolvedValue(task({ status: 'Pending' }));
    renderPage({ id: 'admin', email: 'admin@example.com', roles: ['Admin'], employeeTypes: [] });

    fireEvent.click(await screen.findByRole('button', { name: 'Assign cleaner' }));
    const dialog = screen.getByRole('dialog', { name: 'Assign cleaner' });
    fireEvent.change(within(dialog).getByLabelText('Cleaner'), { target: { value: 'employee-1' } });
    fireEvent.click(within(dialog).getByRole('button', { name: 'Assign' }));
    await waitFor(() => expect(assignHousekeepingTask).toHaveBeenCalledWith('unassigned-task', 'employee-1'));
    fireEvent.click(screen.getByRole('button', { name: 'Reopen' }));
    await waitFor(() => expect(reopenHousekeepingTask).toHaveBeenCalledWith('done-task'));
  });

  it('enables push alerts after the user grants permission', async () => {
    Object.defineProperty(window, 'PushManager', { configurable: true, value: class {} });
    Object.defineProperty(window, 'Notification', { configurable: true, value: {} });
    Object.defineProperty(navigator, 'serviceWorker', { configurable: true, value: {} });
    mockedTasks.mockResolvedValue([]);
    vi.mocked(getPushPublicKey).mockResolvedValue({ publicKey: 'test-key' });
    vi.mocked(hasPushSubscription).mockResolvedValue(false);
    vi.mocked(enablePushNotifications).mockResolvedValue(undefined);
    renderPage({ id: 'cleaner-user', email: 'cleaner@example.com', roles: [], employeeTypes: ['Room Cleaner'] });

    fireEvent.click(await screen.findByRole('button', { name: 'Enable alerts' }));
    await waitFor(() => expect(enablePushNotifications).toHaveBeenCalled());
  });
});

function renderPage(user: { id: string; email: string; roles: string[]; employeeTypes: string[] }) {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  return render(<AuthContext.Provider value={{ user, loading: false, signIn: vi.fn(), signOut: vi.fn() }}><QueryClientProvider client={client}><ToastProvider><HousekeepingPage /></ToastProvider></QueryClientProvider></AuthContext.Provider>);
}

function task(overrides: Partial<import('./housekeepingApi').HousekeepingTask> = {}): import('./housekeepingApi').HousekeepingTask {
  return {
    id: 'task-1',
    type: 'CheckoutCleaning',
    description: 'Clean room 104 after checkout.',
    roomId: 'room-104',
    roomNumber: '104',
    reservationId: 'reservation-1',
    assignedEmployeeId: 'employee-1',
    assignedEmployeeName: 'Avery Cleaner',
    status: 'Pending',
    isUrgent: false,
    createdAtUtc: '',
    updatedAtUtc: '',
    ...overrides,
  };
}
