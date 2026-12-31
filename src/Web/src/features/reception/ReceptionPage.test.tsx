import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ToastProvider } from '../../components/Toast';
import { listReceptionSituations, setReservationStatus, type ReceptionSituation, type Reservation } from '../management/managementApi';
import { ReceptionPage } from './ReceptionPage';

vi.mock('../management/managementApi', () => ({
  listReceptionSituations: vi.fn(),
  setReservationStatus: vi.fn(),
}));

const today = localDate(new Date());
const tomorrow = localDate(new Date(new Date(`${today}T00:00:00`).getTime() + 86400000));
const situation: ReceptionSituation = {
  reservationId: 'reservation-1',
  guestId: 'guest-1',
  guestName: 'Mina Guest',
  guestEmail: 'mina@example.com',
  guestPhone: '555-0110',
  checkInDate: today,
  checkOutDate: tomorrow,
  status: 'Confirmed',
  paymentStatus: 'Pending',
  paymentAmount: 0,
  totalAmount: 175,
  rooms: [{ roomId: 'room-1', roomNumber: '505', floor: 5, roomTypeName: 'Deluxe Queen', housekeepingStatus: 'Available' }],
};
const reservation: Reservation = {
  id: situation.reservationId,
  guestId: situation.guestId,
  guestName: situation.guestName,
  checkInDate: situation.checkInDate,
  checkOutDate: situation.checkOutDate,
  status: 'CheckedIn',
  paymentStatus: situation.paymentStatus,
  nightlyRate: 175,
  paymentAmount: 0,
  totalAmount: 175,
  notes: null,
  rooms: [{ roomId: 'room-1', roomNumber: '505', floor: 5, roomTypeName: 'Deluxe Queen', dailyRate: 175 }],
  createdAtUtc: '2026-01-01T00:00:00Z',
  updatedAtUtc: '2026-01-01T00:00:00Z',
};

describe('ReceptionPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(listReceptionSituations).mockResolvedValue([situation]);
    vi.mocked(setReservationStatus).mockResolvedValue(reservation);
  });

  it('shows guest, room, stay, and payment details in the reception grid', async () => {
    renderPage();

    expect(await screen.findByText('Mina Guest')).toBeInTheDocument();
    expect(screen.getByText('Room 505')).toBeInTheDocument();
    expect(screen.getByText(/Deluxe Queen/)).toBeInTheDocument();
    expect(screen.getByText('Pending')).toBeInTheDocument();
    expect(screen.getByText('175')).toBeInTheDocument();
  });

  it('lets reception check in a confirmed guest and refreshes the table', async () => {
    renderPage();

    fireEvent.click(await screen.findByRole('button', { name: /Actions menu/i }));
    fireEvent.click(await screen.findByRole('menuitem', { name: /Check in/i }));

    await waitFor(() => expect(setReservationStatus).toHaveBeenCalledWith('reservation-1', 'CheckedIn'));
    expect(await screen.findByText('Guest checked in.')).toBeInTheDocument();
    expect(listReceptionSituations).toHaveBeenCalledTimes(2);
  });
});

function renderPage() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  return render(<QueryClientProvider client={client}><ToastProvider><ReceptionPage /></ToastProvider></QueryClientProvider>);
}

function localDate(date: Date) {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}
