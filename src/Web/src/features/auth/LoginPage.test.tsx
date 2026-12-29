import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter, useLocation } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { LoginPage } from './LoginPage';
import { useAuth } from './AuthContext';

vi.mock('./AuthContext', () => ({ useAuth: vi.fn() }));

const mockedUseAuth = vi.mocked(useAuth);

describe('LoginPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('routes Reception employees to the reception workspace after sign in', async () => {
    const signIn = vi.fn().mockResolvedValue({ id: 'reception-1', email: 'reception@example.com', roles: [], employeeTypes: ['Reception'] });
    mockedUseAuth.mockReturnValue({ user: null, loading: false, signIn, signOut: vi.fn() });

    render(<MemoryRouter><LoginPage /><CurrentPath /></MemoryRouter>);
    fireEvent.change(screen.getByLabelText('Email address'), { target: { value: 'admin@example.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'secret' } });
    fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(signIn).toHaveBeenCalledWith('admin@example.com', 'secret'));
    await waitFor(() => expect(screen.getByLabelText('Current path')).toHaveTextContent('/reception'));
  });

  it('routes Admin users to the management workspace after sign in', async () => {
    const signIn = vi.fn().mockResolvedValue({ id: 'admin-1', email: 'admin@example.com', roles: ['Admin'], employeeTypes: [] });
    mockedUseAuth.mockReturnValue({ user: null, loading: false, signIn, signOut: vi.fn() });

    render(<MemoryRouter><LoginPage /><CurrentPath /></MemoryRouter>);
    fireEvent.change(screen.getByLabelText('Email address'), { target: { value: 'admin@example.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'secret' } });
    fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(screen.getByLabelText('Current path')).toHaveTextContent('/guests'));
  });

  it('shows an authentication error and keeps the form available', async () => {
    const signIn = vi.fn().mockRejectedValue(new Error('Invalid credentials'));
    mockedUseAuth.mockReturnValue({ user: null, loading: false, signIn, signOut: vi.fn() });

    render(<MemoryRouter><LoginPage /></MemoryRouter>);
    fireEvent.change(screen.getByLabelText('Email address'), { target: { value: 'admin@example.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'wrong' } });
    fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Invalid credentials');
    expect(screen.getByRole('button', { name: 'Sign in' })).toBeEnabled();
  });
});

function CurrentPath() {
  const location = useLocation();
  return <output aria-label="Current path">{location.pathname}</output>;
}
