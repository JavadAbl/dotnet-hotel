import { BedDouble, Building2, ChevronRight, ClipboardList, DoorOpen, LogOut, Menu, Settings2, Users, X } from 'lucide-react';
import { useState, type ReactNode } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import { useAuth } from '../../features/auth/AuthContext';
import { cn } from '../cn';
import { Button, IconButton } from '../Button';

const navigation = [
  { href: '/guests', label: 'Guests', description: 'Guest profiles', icon: Users },
  { href: '/employees', label: 'Employees', description: 'Team directory', icon: ClipboardList },
  { href: '/employee-types', label: 'Employee types', description: 'Role definitions', icon: Settings2 },
  { href: '/rooms', label: 'Rooms', description: 'Inventory and status', icon: DoorOpen },
  { href: '/room-types', label: 'Room types', description: 'Room configurations', icon: BedDouble },
];

function Navigation({ onNavigate }: { onNavigate?: () => void }) {
  return <nav className="space-y-1.5" aria-label="Primary navigation">
    {navigation.map(({ href, label, description, icon: Icon }) => <NavLink key={href} to={href} onClick={onNavigate} className={({ isActive }) => cn('group flex items-center gap-3 rounded-2xl px-3 py-3 transition', isActive ? 'bg-white/12 text-white shadow-inner' : 'text-slate-300 hover:bg-white/8 hover:text-white')}>
      {({ isActive }) => <><span className={cn('flex h-10 w-10 shrink-0 items-center justify-center rounded-xl transition', isActive ? 'bg-brand-400 text-brand-950' : 'bg-white/6 text-slate-300 group-hover:bg-white/12')}><Icon className="h-5 w-5" /></span><span className="min-w-0 flex-1"><span className="block truncate text-sm font-bold">{label}</span><span className={cn('mt-0.5 block truncate text-xs', isActive ? 'text-slate-200' : 'text-slate-400')}>{description}</span></span><ChevronRight className={cn('h-4 w-4 transition', isActive ? 'text-brand-300' : 'text-slate-600 group-hover:text-slate-300')} /></>}
    </NavLink>)}
  </nav>;
}

function Sidebar({ onSignOut, onNavigate }: { onSignOut: () => Promise<void>; onNavigate?: () => void }) {
  const { user } = useAuth();
  return <aside className="flex h-full flex-col bg-slate-950 px-4 py-5 text-white">
    <div className="flex items-center gap-3 px-2">
      <div className="flex h-11 w-11 items-center justify-center rounded-2xl bg-brand-400 text-brand-950 shadow-lg shadow-brand-950/30"><Building2 className="h-5 w-5" /></div>
      <div><p className="text-sm font-extrabold tracking-tight">Dotnet Hotel</p><p className="text-xs text-slate-400">Operations console</p></div>
    </div>
    <div className="my-8 h-px bg-white/10" />
    <div className="mb-3 px-3 text-[10px] font-bold uppercase tracking-[0.2em] text-slate-500">Workspace</div>
    <Navigation onNavigate={onNavigate} />
    <div className="mt-auto rounded-2xl border border-white/10 bg-white/5 p-3">
      <div className="flex items-center gap-3">
        <div className="flex h-10 w-10 items-center justify-center rounded-full bg-brand-400/20 text-sm font-bold text-brand-300">{user?.email.slice(0, 1).toUpperCase() ?? 'A'}</div>
        <div className="min-w-0 flex-1"><p className="truncate text-sm font-bold text-white">{user?.email ?? 'Administrator'}</p><p className="text-xs text-slate-400">{user?.roles.join(' · ') || 'Staff account'}</p></div>
      </div>
      <Button variant="ghost" buttonSize="sm" className="mt-3 w-full justify-start text-slate-300 hover:bg-white/10 hover:text-white" onClick={() => void onSignOut()}><LogOut className="h-4 w-4" /> Sign out</Button>
    </div>
  </aside>;
}

export function AppShell({ children, onSignOut }: { children: ReactNode; onSignOut: () => Promise<void> }) {
  const [mobileOpen, setMobileOpen] = useState(false);
  const location = useLocation();
  return <div className="min-h-screen bg-slate-100/70">
    <div className="hidden lg:fixed lg:inset-y-0 lg:flex lg:w-72 lg:flex-col"><Sidebar onSignOut={onSignOut} /></div>
    {mobileOpen && <div className="fixed inset-0 z-50 lg:hidden"><button className="absolute inset-0 bg-slate-950/50" aria-label="Close navigation" onClick={() => setMobileOpen(false)} /><div className="absolute inset-y-0 left-0 w-80 max-w-[calc(100vw-3rem)]"><div className="absolute right-3 top-3 z-10"><IconButton label="Close navigation" className="text-slate-300 hover:bg-white/10 hover:text-white" onClick={() => setMobileOpen(false)}><X className="h-5 w-5" /></IconButton></div><Sidebar onSignOut={onSignOut} onNavigate={() => setMobileOpen(false)} /></div></div>}
    <div className="lg:pl-72">
      <header className="sticky top-0 z-30 border-b border-slate-200/80 bg-slate-100/85 px-4 py-3 backdrop-blur-xl sm:px-6 lg:px-10">
        <div className="flex items-center justify-between"><div className="flex items-center gap-3"><IconButton label="Open navigation" className="lg:hidden" onClick={() => setMobileOpen(true)}><Menu className="h-5 w-5" /></IconButton><div><p className="text-xs font-bold uppercase tracking-[0.18em] text-brand-700">Hotel operations</p><p className="text-sm font-semibold text-slate-700">{navigation.find(item => item.href === location.pathname)?.label ?? 'Management'}</p></div></div><div className="hidden items-center gap-2 rounded-full border border-slate-200 bg-white px-3 py-1.5 text-xs font-semibold text-slate-500 sm:flex"><span className="h-2 w-2 rounded-full bg-emerald-500" /> System online</div></div>
      </header>
      <main className="mx-auto max-w-[1500px] px-4 py-7 sm:px-6 lg:px-10 lg:py-10">{children}</main>
    </div>
  </div>;
}
