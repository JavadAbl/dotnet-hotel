import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { AuthContext, type AuthContextValue } from './features/auth/AuthContext';
import type { CurrentUser } from './features/auth/auth';
import App from './App';

vi.mock('./features/management/ManagementPages', () => ({
  EmployeeTypesPage: () => <div>Employee types workspace</div>,
  EmployeesPage: () => <div>Employees workspace</div>,
  GuestsPage: () => <div>Guests workspace</div>,
  RoomTypesPage: () => <div>Room types workspace</div>,
  RoomsPage: () => <div>Rooms workspace</div>,
}));
vi.mock('./features/management/FloorLayoutPage', () => ({ FloorLayoutPage: () => <div>Floor layout workspace</div> }));
vi.mock('./features/management/ReservationsPage', () => ({ ReservationsPage: () => <div>Reservations workspace</div> }));
vi.mock('./features/reception/ReceptionPage', () => ({ ReceptionPage: () => <div>Reception workspace</div> }));

describe('application role routes', () => {
  it('lets Admins open Reception without a Reception employee type', () => {
    renderAt('/reception', { id: 'admin-1', email: 'admin@example.com', roles: ['Admin'], employeeTypes: [] });

    expect(screen.getByText('Reception workspace')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Reception desk/i })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Rooms/i })).toBeInTheDocument();
  });

  it('redirects Reception employees from management routes to Reception', () => {
    renderAt('/rooms', { id: 'reception-1', email: 'reception@example.com', roles: [], employeeTypes: ['Reception'] });

    expect(screen.getByText('Reception workspace')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Reception desk/i })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /Rooms/i })).not.toBeInTheDocument();
  });

  it('redirects users without Admin or Reception access away from Reception', () => {
    renderAt('/reception', { id: 'staff-1', email: 'staff@example.com', roles: [], employeeTypes: [] });

    expect(screen.getByText('Guests workspace')).toBeInTheDocument();
    expect(screen.queryByText('Reception workspace')).not.toBeInTheDocument();
  });
});

function renderAt(path: string, user: CurrentUser) {
  const auth: AuthContextValue = { user, loading: false, signIn: vi.fn(), signOut: vi.fn() };
  return render(<AuthContext.Provider value={auth}><MemoryRouter initialEntries={[path]}><App /></MemoryRouter></AuthContext.Provider>);
}
