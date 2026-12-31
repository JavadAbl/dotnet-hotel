import { Navigate, Route, Routes } from 'react-router-dom';
import type { ReactNode } from 'react';
import { AppShell } from './components/layout/AppShell';
import { ToastProvider } from './components/Toast';
import { LoginPage } from './features/auth/LoginPage';
import { useAuth } from './features/auth/AuthContext';
import { EmployeeTypesPage, EmployeesPage, GuestsPage, RoomTypesPage, RoomsPage } from './features/management/ManagementPages';
import { FloorLayoutPage } from './features/management/FloorLayoutPage';
import { ReservationsPage } from './features/management/ReservationsPage';
import { ReceptionPage } from './features/reception/ReceptionPage';
import { HousekeepingPage } from './features/housekeeping/HousekeepingPage';

function App() {
  const { user, loading, signOut } = useAuth();
  if (loading) return <div className="flex min-h-screen items-center justify-center bg-slate-100"><div className="rounded-2xl border border-slate-200 bg-white px-6 py-4 text-sm font-semibold text-slate-600 shadow-card">Loading your workspace…</div></div>;
  const hasReceptionType = user?.employeeTypes.includes('Reception') ?? false;
  const hasRoomCleanerType = user?.employeeTypes.includes('Room Cleaner') ?? false;
  const isAdmin = user?.roles.includes('Admin') ?? false;
  const canAccessReception = hasReceptionType || isAdmin;
  const canAccessHousekeeping = hasRoomCleanerType || hasReceptionType || isAdmin;
  const receptionOnly = hasReceptionType && !isAdmin;
  const cleanerOnly = hasRoomCleanerType && !hasReceptionType && !isAdmin;
  const homePath = isAdmin ? '/guests' : hasReceptionType ? '/reception' : cleanerOnly ? '/housekeeping' : '/guests';
  const protectedPage = (page: ReactNode) => !user
    ? <Navigate to="/login" replace />
    : receptionOnly
      ? <Navigate to="/reception" replace />
      : cleanerOnly
        ? <Navigate to="/housekeeping" replace />
      : <AppShell onSignOut={signOut}>{page}</AppShell>;

  return <ToastProvider><Routes>
    <Route path="/login" element={user ? <Navigate to={homePath} replace /> : <LoginPage />} />
    <Route path="/reception" element={user ? canAccessReception ? <AppShell onSignOut={signOut}><ReceptionPage /></AppShell> : <Navigate to={homePath} replace /> : <Navigate to="/login" replace />} />
    <Route path="/housekeeping" element={user ? canAccessHousekeeping ? <AppShell onSignOut={signOut}><HousekeepingPage /></AppShell> : <Navigate to={homePath} replace /> : <Navigate to="/login" replace />} />
    <Route path="/guests" element={protectedPage(<GuestsPage />)} />
    <Route path="/employees" element={protectedPage(<EmployeesPage />)} />
    <Route path="/employee-types" element={protectedPage(<EmployeeTypesPage />)} />
    <Route path="/rooms" element={protectedPage(<RoomsPage />)} />
    <Route path="/room-types" element={protectedPage(<RoomTypesPage />)} />
    <Route path="/floors" element={protectedPage(<FloorLayoutPage />)} />
    <Route path="/reservations" element={protectedPage(<ReservationsPage />)} />
    <Route path="/reservations/new" element={protectedPage(<ReservationsPage />)} />
    <Route path="*" element={<Navigate to={user ? homePath : '/login'} replace />} />
  </Routes></ToastProvider>;
}

export default App;
