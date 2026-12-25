import { Navigate, Route, Routes } from 'react-router-dom';
import { AppShell } from './components/layout/AppShell';
import { ToastProvider } from './components/Toast';
import { LoginPage } from './features/auth/LoginPage';
import { useAuth } from './features/auth/AuthContext';
import { EmployeeTypesPage, EmployeesPage, GuestsPage, RoomTypesPage, RoomsPage } from './features/management/ManagementPages';
import { FloorLayoutPage } from './features/management/FloorLayoutPage';
import { ReservationsPage } from './features/management/ReservationsPage';

function App() {
  const { user, loading, signOut } = useAuth();
  if (loading) return <div className="flex min-h-screen items-center justify-center bg-slate-100"><div className="rounded-2xl border border-slate-200 bg-white px-6 py-4 text-sm font-semibold text-slate-600 shadow-card">Loading your workspace…</div></div>;
  return <ToastProvider><Routes>
    <Route path="/login" element={user ? <Navigate to="/guests" /> : <LoginPage />} />
    <Route path="/guests" element={user ? <AppShell onSignOut={signOut}><GuestsPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/employees" element={user ? <AppShell onSignOut={signOut}><EmployeesPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/employee-types" element={user ? <AppShell onSignOut={signOut}><EmployeeTypesPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/rooms" element={user ? <AppShell onSignOut={signOut}><RoomsPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/room-types" element={user ? <AppShell onSignOut={signOut}><RoomTypesPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/floors" element={user ? <AppShell onSignOut={signOut}><FloorLayoutPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/reservations" element={user ? <AppShell onSignOut={signOut}><ReservationsPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="/reservations/new" element={user ? <AppShell onSignOut={signOut}><ReservationsPage /></AppShell> : <Navigate to="/login" />} />
    <Route path="*" element={<Navigate to={user ? '/guests' : '/login'} />} />
  </Routes></ToastProvider>;
}

export default App;
