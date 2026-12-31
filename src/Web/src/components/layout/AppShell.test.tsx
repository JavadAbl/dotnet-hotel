import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { AppShell } from './AppShell';
import { useAuth } from '../../features/auth/AuthContext';

vi.mock('../../features/auth/AuthContext', () => ({ useAuth: vi.fn() }));

describe('AppShell', () => {
  it('highlights the current management section', () => {
    vi.mocked(useAuth).mockReturnValue({ user: { id: '1', email: 'admin@example.com', roles: ['Admin'], employeeTypes: [] }, loading: false, signIn: vi.fn(), signOut: vi.fn() });

    render(<MemoryRouter initialEntries={['/rooms']}><AppShell onSignOut={vi.fn()}><div>Room content</div></AppShell></MemoryRouter>);

    expect(screen.getByText('Room content')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Rooms/i })).toHaveClass('bg-white/12');
  });

  it('shows only housekeeping navigation to Room Cleaners', () => {
    vi.mocked(useAuth).mockReturnValue({ user: { id: 'cleaner', email: 'cleaner@example.com', roles: [], employeeTypes: ['Room Cleaner'] }, loading: false, signIn: vi.fn(), signOut: vi.fn() });

    render(<MemoryRouter initialEntries={['/housekeeping']}><AppShell onSignOut={vi.fn()}><div>Tasks</div></AppShell></MemoryRouter>);

    expect(screen.getByRole('link', { name: /Cleaning tasks/i })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /Guests/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /Reception desk/i })).not.toBeInTheDocument();
  });
});
