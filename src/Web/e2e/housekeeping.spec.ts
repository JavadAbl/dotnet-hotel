import { expect, test } from '@playwright/test';

test('Reception checks out a guest and a cleaner completes the resulting room task', async ({ page }) => {
  const today = new Date().toISOString().slice(0, 10);
  let currentRole: 'Reception' | 'Room Cleaner' = 'Reception';
  let reservationStatus = 'CheckedIn';
  let taskStatus = 'Pending';
  const task = {
    id: 'task-1',
    type: 'CheckoutCleaning',
    description: 'Clean room 104 after checkout.',
    roomId: 'room-104',
    roomNumber: '104',
    reservationId: 'reservation-1',
    assignedEmployeeId: 'employee-1',
    assignedEmployeeName: 'Avery Cleaner',
    status: taskStatus,
    isUrgent: false,
    createdAtUtc: new Date().toISOString(),
    updatedAtUtc: new Date().toISOString(),
  };

  await page.route('**/api/v1/**', async route => {
    const request = route.request();
    const url = new URL(request.url());
    if (url.pathname === '/api/v1/auth/me') {
      await route.fulfill({ json: { id: currentRole === 'Reception' ? 'reception-user' : 'cleaner-user', email: `${currentRole.toLowerCase().replace(' ', '.')}@example.com`, roles: [], employeeTypes: [currentRole] } });
      return;
    }
    if (url.pathname === '/api/v1/reception/situations') {
      await route.fulfill({ json: [{
        reservationId: 'reservation-1', guestId: 'guest-1', guestName: 'Morgan Reed', guestEmail: 'morgan@example.com', guestPhone: null,
        checkInDate: today, checkOutDate: today, status: reservationStatus, paymentStatus: 'Paid', paymentAmount: 240, totalAmount: 240,
        rooms: [{ roomId: 'room-104', roomNumber: '104', floor: 1, roomTypeName: 'Standard', housekeepingStatus: reservationStatus === 'CheckedOut' ? 'Available' : 'Occupied' }],
      }] });
      return;
    }
    if (url.pathname === '/api/v1/reservations/reservation-1/status' && request.method() === 'POST') {
      reservationStatus = url.searchParams.get('status') ?? reservationStatus;
      await route.fulfill({ json: { id: 'reservation-1', status: reservationStatus } });
      return;
    }
    if (url.pathname === '/api/v1/housekeeping/tasks' && request.method() === 'GET') {
      task.status = taskStatus;
      await route.fulfill({ json: [task] });
      return;
    }
    if (url.pathname === '/api/v1/housekeeping/tasks/task-1/status' && request.method() === 'PUT') {
      const body = request.postDataJSON() as { status: string };
      taskStatus = body.status;
      task.status = taskStatus;
      await route.fulfill({ json: task });
      return;
    }
    if (url.pathname === '/api/v1/housekeeping/push/public-key') {
      await route.fulfill({ json: { publicKey: null } });
      return;
    }
    await route.fulfill({ status: 404, json: { title: `Unhandled test API request: ${request.method()} ${url.pathname}` } });
  });

  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/reception');
  await expect(page.getByText('Morgan Reed')).toBeVisible();
  await page.getByRole('button', { name: 'Actions menu' }).click();
  await page.getByRole('menuitem', { name: 'Check out' }).click();
  await expect.poll(() => reservationStatus).toBe('CheckedOut');

  await page.getByRole('button', { name: 'Open navigation' }).click();
  await page.getByRole('link', { name: /Cleaning tasks/i }).click();
  await expect(page.getByText('Clean room 104 after checkout.')).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBe(true);

  currentRole = 'Room Cleaner';
  await page.reload();
  await expect(page.getByRole('heading', { name: /Room 104/ })).toBeVisible();
  await page.getByRole('button', { name: 'Start task' }).click();
  await expect.poll(() => taskStatus).toBe('InProgress');
  await page.getByRole('button', { name: 'Mark done' }).click();
  await expect.poll(() => taskStatus).toBe('Done');
});
