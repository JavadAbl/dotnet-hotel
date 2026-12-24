import { fireEvent, render, screen, waitFor, within } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { describe, expect, it, vi } from 'vitest';
import { GuestsPage } from './ManagementPages';
import { ToastProvider } from '../../components/Toast';
import { createGuest, deleteGuest, listGuests } from './managementApi';

vi.mock('./managementApi', () => ({
  createGuest: vi.fn(),
  deleteGuest: vi.fn(),
  listGuests: vi.fn(),
  updateGuest: vi.fn(),
}));

const mockedListGuests = vi.mocked(listGuests);
const mockedCreateGuest = vi.mocked(createGuest);
const mockedDeleteGuest = vi.mocked(deleteGuest);

function renderPage() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  return render(<QueryClientProvider client={client}><ToastProvider><GuestsPage /></ToastProvider></QueryClientProvider>);
}

describe('GuestsPage', () => {
  it('opens the add drawer with accessible fields', async () => {
    mockedListGuests.mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 });
    renderPage();

    await screen.findByText('No guests found');
    fireEvent.click(screen.getAllByRole('button', { name: 'Add guest' })[0]);

    expect(screen.getByRole('dialog', { name: 'Add guest' })).toBeInTheDocument();
    expect(screen.getByLabelText('Full name')).toBeInTheDocument();
    expect(screen.getByLabelText('Email address')).toBeInTheDocument();
  });

  it('requires confirmation before deleting a guest', async () => {
    mockedListGuests.mockResolvedValue({ items: [{ id: 'guest-1', name: 'Jane Doe', email: 'jane@example.com', phone: null, nationality: 'Canadian', dateOfBirth: null, address: null, identityDocumentType: null, identityDocumentNumber: null, notes: null, isActive: true, createdAtUtc: '', updatedAtUtc: '' }], page: 1, pageSize: 20, totalCount: 1 });
    mockedDeleteGuest.mockResolvedValue(undefined);
    renderPage();

    await screen.findAllByText('Jane Doe');
    fireEvent.click(screen.getAllByRole('button', { name: /Delete/i })[0]);

    expect(screen.getByRole('alertdialog')).toHaveTextContent('Delete Jane Doe?');
    expect(mockedDeleteGuest).not.toHaveBeenCalled();
    fireEvent.click(within(screen.getByRole('alertdialog')).getByRole('button', { name: 'Delete' }));
    await waitFor(() => expect(mockedDeleteGuest.mock.calls[0]?.[0]).toBe('guest-1'));
  });

  it('submits a new guest from the drawer', async () => {
    mockedListGuests.mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 });
    mockedCreateGuest.mockResolvedValue({ id: 'guest-1', name: 'Jane Doe', email: 'jane@example.com', phone: null, nationality: null, dateOfBirth: null, address: null, identityDocumentType: null, identityDocumentNumber: null, notes: null, isActive: true, createdAtUtc: '', updatedAtUtc: '' });
    renderPage();

    await screen.findByText('No guests found');
    fireEvent.click(screen.getAllByRole('button', { name: 'Add guest' })[0]);
    fireEvent.change(screen.getByLabelText('Full name'), { target: { value: 'Jane Doe' } });
    fireEvent.change(screen.getByLabelText('Email address'), { target: { value: 'jane@example.com' } });
    fireEvent.click(within(screen.getByRole('dialog', { name: 'Add guest' })).getByRole('button', { name: 'Add guest' }));

    await waitFor(() => expect(mockedCreateGuest).toHaveBeenCalledWith(expect.objectContaining({ name: 'Jane Doe', email: 'jane@example.com' })));
  });
});
