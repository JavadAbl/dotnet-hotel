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
});
