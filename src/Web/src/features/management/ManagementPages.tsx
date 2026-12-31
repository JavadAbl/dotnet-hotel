import { Edit3, Plus, Search, Trash2 } from 'lucide-react';
import { useState, type FormEvent, type ReactNode } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  createEmployee, createEmployeeType, createGuest, createRoomType, deleteEmployee, deleteEmployeeType, deleteGuest, deleteRoom, deleteRoomType,
  getFloorLayout, listEmployeeTypes, listEmployees, listGuests, listRoomTypes, listRooms, updateEmployee, updateEmployeeType, updateGuest, updateRoom, updateRoomType,
  type Employee, type EmployeeType, type Floor, type Guest, type HousekeepingStatus, type Room, type RoomType,
} from './managementApi';
import { useToast } from '../../components/ToastContext';
import { Badge, StatusBadge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { DataGrid, type DataGridAction, type DataGridColumn } from '../../components/DataGrid';
import { EmptyState, ErrorState } from '../../components/Feedback';
import { CheckboxField, Field, Input, Select } from '../../components/FormControls';
import { ConfirmationModal, Drawer } from '../../components/Overlay';
import { PageHeader, Toolbar } from '../../components/PageHeader';
import { Pagination } from '../../components/Pagination';

const statuses: HousekeepingStatus[] = ['Available', 'Occupied', 'Cleaning', 'Maintenance'];
const errorMessage = (error: unknown) => error instanceof Error ? error.message : 'Request failed. Please try again.';
const dateValue = (date: string | null | undefined) => date ? date.slice(0, 10) : '';

function SearchField({ value: search, onChange, placeholder }: { value: string; onChange: (value: string) => void; placeholder: string }) {
  return <div className="relative min-w-0 flex-1 lg:min-w-64"><Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" /><Input className="pl-10" placeholder={placeholder} value={search} onChange={event => onChange(event.target.value)} /></div>;
}

function Actions({ onEdit, onDelete }: { onEdit: () => void; onDelete: () => void }) {
  return <div className="flex items-center justify-end gap-1"><Button variant="ghost" buttonSize="sm" onClick={onEdit}><Edit3 className="h-4 w-4" /> Edit</Button><Button variant="ghost" buttonSize="sm" className="text-red-600 hover:bg-red-50 hover:text-red-700" onClick={onDelete}><Trash2 className="h-4 w-4" /> Delete</Button></div>;
}

function getRecordActions<Row>(onEdit: (row: Row) => void, onDelete: (row: Row) => void): DataGridAction<Row>[] {
  return [
    { id: 'edit', label: 'Edit', icon: <Edit3 className="h-4 w-4" />, variant: 'ghost', onSelect: onEdit },
    { id: 'delete', label: 'Delete', icon: <Trash2 className="h-4 w-4" />, variant: 'ghost', className: 'text-red-600 hover:bg-red-50 hover:text-red-700', destructive: true, onSelect: onDelete },
  ];
}

function TableEmpty({ title, description, action }: { title: string; description: string; action?: ReactNode }) {
  return <EmptyState title={title} description={description} action={action} />;
}

function DeleteDialog({ recordName, open, loading, onCancel, onConfirm }: { recordName: string; open: boolean; loading: boolean; onCancel: () => void; onConfirm: () => void }) {
  return <ConfirmationModal open={open} title={`Delete ${recordName}?`} description={`This will permanently remove ${recordName.toLowerCase()} from the hotel workspace. This action cannot be undone.`} confirmLabel="Delete" confirmVariant="danger" loading={loading} onCancel={onCancel} onConfirm={onConfirm} />;
}

type GuestForm = { name: string; email: string; phone: string; nationality: string; dateOfBirth: string; address: string; identityDocumentType: string; identityDocumentNumber: string; notes: string; isActive: boolean };
const emptyGuest: GuestForm = { name: '', email: '', phone: '', nationality: '', dateOfBirth: '', address: '', identityDocumentType: '', identityDocumentNumber: '', notes: '', isActive: true };

export function GuestsPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [search, setSearch] = useState('');
  const [activeFilter, setActiveFilter] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<Guest | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [form, setForm] = useState<GuestForm>(emptyGuest);
  const [deleting, setDeleting] = useState<Guest | null>(null);
  const query = useQuery({ queryKey: ['guests', search, activeFilter, page], queryFn: () => listGuests(search, page, activeFilter === '' ? undefined : activeFilter === 'true') });
  const save = useMutation({ mutationFn: (input: GuestForm) => editing ? updateGuest(editing.id, input) : createGuest({ name: input.name, email: input.email, phone: input.phone || null, nationality: input.nationality || null, dateOfBirth: input.dateOfBirth || null, address: input.address || null, identityDocumentType: input.identityDocumentType || null, identityDocumentNumber: input.identityDocumentNumber || null, notes: input.notes || null }), onSuccess: () => { setDrawerOpen(false); setEditing(null); void client.invalidateQueries({ queryKey: ['guests'] }); toast.success(editing ? 'Guest updated.' : 'Guest added.'); }, onError: error => toast.error(errorMessage(error)) });
  const remove = useMutation({ mutationFn: deleteGuest, onSuccess: () => { setDeleting(null); void client.invalidateQueries({ queryKey: ['guests'] }); toast.success('Guest deleted.'); }, onError: error => toast.error(errorMessage(error)) });
  function openCreate() { setEditing(null); setForm(emptyGuest); setDrawerOpen(true); }
  function openEdit(guest: Guest) { setEditing(guest); setForm({ name: guest.name, email: guest.email, phone: guest.phone ?? '', nationality: guest.nationality ?? '', dateOfBirth: dateValue(guest.dateOfBirth), address: guest.address ?? '', identityDocumentType: guest.identityDocumentType ?? '', identityDocumentNumber: guest.identityDocumentNumber ?? '', notes: guest.notes ?? '', isActive: guest.isActive }); setDrawerOpen(true); }
  function submit(event: FormEvent<HTMLFormElement>) { event.preventDefault(); save.mutate(form); }
  const columns: DataGridColumn<Guest>[] = [
    { id: 'guest', header: 'Guest', render: guest => <><p className="font-bold text-slate-900">{guest.name}</p><p className="mt-1 text-xs text-slate-400">{guest.identityDocumentType ? `${guest.identityDocumentType}${guest.identityDocumentNumber ? ` · ${guest.identityDocumentNumber}` : ''}` : 'No identity document'}</p></> },
    { id: 'contact', header: 'Contact', render: guest => <><p>{guest.email}</p><p className="mt-1 text-xs text-slate-400">{guest.phone ?? 'No phone number'}</p></> },
    { id: 'nationality', header: 'Nationality', render: guest => guest.nationality ?? 'Not provided' },
    { id: 'status', header: 'Status', render: guest => <StatusBadge active={guest.isActive} /> },
  ];
  return <>
    <PageHeader title="Guests" description="Maintain guest profiles and contact details from one focused workspace." meta={query.data && <Badge tone="info">{query.data.totalCount} total</Badge>} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add guest</Button>} />
    <Toolbar><SearchField value={search} onChange={next => { setSearch(next); setPage(1); }} placeholder="Search by name or email" /><Select className="lg:w-44" value={activeFilter} onChange={event => { setActiveFilter(event.target.value); setPage(1); }}><option value="">All states</option><option value="true">Active only</option><option value="false">Inactive only</option></Select></Toolbar>
    <Card className="overflow-hidden p-0">
      {query.isLoading ? <div className="p-5"><div className="space-y-3"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div></div> : query.error ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : query.data?.items.length === 0 ? <TableEmpty title="No guests found" description={search || activeFilter ? 'Try adjusting the filters or add a new guest profile.' : 'Start building your guest directory by adding the first profile.'} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add guest</Button>} /> : <>
        <DataGrid caption="Guest records" containerClassName="hidden md:block" rows={query.data?.items ?? []} columns={columns} getRowKey={guest => guest.id} actions={{ mode: 'buttons', getActions: () => getRecordActions(openEdit, setDeleting) }} />
        <div className="divide-y divide-slate-100 md:hidden">{query.data?.items.map(guest => <div key={guest.id} className="space-y-4 p-5"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{guest.name}</p><p className="mt-1 text-sm text-slate-500">{guest.email}</p></div><StatusBadge active={guest.isActive} /></div><p className="text-sm text-slate-500">{guest.phone ?? 'No phone number'} · {guest.nationality ?? 'Nationality not provided'}</p><Actions onEdit={() => openEdit(guest)} onDelete={() => setDeleting(guest)} /></div>)}</div>
        <Pagination page={page} totalCount={query.data?.totalCount ?? 0} pageSize={query.data?.pageSize ?? 20} onPageChange={setPage} loading={query.isFetching} />
      </>}
    </Card>
    <Drawer open={drawerOpen} title={editing ? 'Edit guest' : 'Add guest'} description="Keep identity and contact information accurate for the front desk." onClose={() => setDrawerOpen(false)} footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={() => setDrawerOpen(false)}>Cancel</Button><Button type="submit" form="guest-form" loading={save.isPending}>{editing ? 'Save changes' : 'Add guest'}</Button></div>}>
      <form id="guest-form" className="space-y-5" onSubmit={submit}><div className="grid gap-5 sm:grid-cols-2"><Field label="Full name" htmlFor="guest-name"><Input id="guest-name" name="name" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required /></Field><Field label="Email address" htmlFor="guest-email"><Input id="guest-email" name="email" type="email" value={form.email} onChange={event => setForm({ ...form, email: event.target.value })} required /></Field><Field label="Phone number" htmlFor="guest-phone"><Input id="guest-phone" name="phone" value={form.phone} onChange={event => setForm({ ...form, phone: event.target.value })} /></Field><Field label="Nationality" htmlFor="guest-nationality"><Input id="guest-nationality" name="nationality" value={form.nationality} onChange={event => setForm({ ...form, nationality: event.target.value })} /></Field><Field label="Date of birth" htmlFor="guest-dob"><Input id="guest-dob" name="dateOfBirth" type="date" value={form.dateOfBirth} onChange={event => setForm({ ...form, dateOfBirth: event.target.value })} /></Field><Field label="Document type" htmlFor="guest-doc-type"><Input id="guest-doc-type" name="identityDocumentType" placeholder="Passport" value={form.identityDocumentType} onChange={event => setForm({ ...form, identityDocumentType: event.target.value })} /></Field><Field label="Document number" htmlFor="guest-doc-number"><Input id="guest-doc-number" name="identityDocumentNumber" value={form.identityDocumentNumber} onChange={event => setForm({ ...form, identityDocumentNumber: event.target.value })} /></Field><Field label="Address" htmlFor="guest-address" className="sm:col-span-2"><Input id="guest-address" name="address" value={form.address} onChange={event => setForm({ ...form, address: event.target.value })} /></Field><Field label="Notes" htmlFor="guest-notes" className="sm:col-span-2"><Input id="guest-notes" name="notes" value={form.notes} onChange={event => setForm({ ...form, notes: event.target.value })} /></Field></div><CheckboxField label="Guest is active" checked={form.isActive} onChange={isActive => setForm({ ...form, isActive })} /></form>
      {save.error && <p className="mt-4 text-sm font-medium text-red-600" role="alert">{errorMessage(save.error)}</p>}
    </Drawer>
    <DeleteDialog recordName={deleting?.name ?? 'guest'} open={Boolean(deleting)} loading={remove.isPending} onCancel={() => setDeleting(null)} onConfirm={() => deleting && remove.mutate(deleting.id)} />
  </>;
}

type EmployeeTypeForm = { name: string; description: string; isActive: boolean };
const emptyEmployeeType: EmployeeTypeForm = { name: '', description: '', isActive: true };

export function EmployeeTypesPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<EmployeeType | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [form, setForm] = useState<EmployeeTypeForm>(emptyEmployeeType);
  const [deleting, setDeleting] = useState<EmployeeType | null>(null);
  const query = useQuery({ queryKey: ['employee-types', search, page], queryFn: () => listEmployeeTypes(search, page) });
  const save = useMutation({ mutationFn: (input: EmployeeTypeForm) => editing ? updateEmployeeType(editing.id, input) : createEmployeeType({ name: input.name, description: input.description }), onSuccess: () => { setDrawerOpen(false); setEditing(null); void client.invalidateQueries({ queryKey: ['employee-types'] }); toast.success(editing ? 'Employee type updated.' : 'Employee type added.'); }, onError: error => toast.error(errorMessage(error)) });
  const remove = useMutation({ mutationFn: deleteEmployeeType, onSuccess: () => { setDeleting(null); void client.invalidateQueries({ queryKey: ['employee-types'] }); toast.success('Employee type deleted.'); }, onError: error => toast.error(errorMessage(error)) });
  function openCreate() { setEditing(null); setForm(emptyEmployeeType); setDrawerOpen(true); }
  function openEdit(item: EmployeeType) { setEditing(item); setForm({ name: item.name, description: item.description ?? '', isActive: item.isActive }); setDrawerOpen(true); }
  const columns: DataGridColumn<EmployeeType>[] = [
    { id: 'role', header: 'Role', render: item => <p className="font-bold text-slate-900">{item.name}</p> },
    { id: 'description', header: 'Description', render: item => item.description ?? 'No description' },
    { id: 'status', header: 'Status', render: item => <StatusBadge active={item.isActive} /> },
  ];
  return <>
    <PageHeader title="Employee types" description="Define the roles your team can hold and keep role data consistent." meta={query.data && <Badge tone="info">{query.data.totalCount} total</Badge>} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add type</Button>} />
    <Toolbar><SearchField value={search} onChange={next => { setSearch(next); setPage(1); }} placeholder="Search employee types" /></Toolbar>
    <Card className="overflow-hidden p-0">{query.isLoading ? <div className="p-5"><div className="space-y-3"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div></div> : query.error ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : query.data?.items.length === 0 ? <TableEmpty title="No employee types found" description="Add a role such as Front desk, Housekeeping, or Manager to get started." action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add type</Button>} /> : <><DataGrid caption="Employee types" containerClassName="hidden md:block" rows={query.data?.items ?? []} columns={columns} getRowKey={item => item.id} actions={{ mode: 'buttons', getActions: () => getRecordActions(openEdit, setDeleting) }} /><div className="divide-y divide-slate-100 md:hidden">{query.data?.items.map(item => <div key={item.id} className="space-y-3 p-5"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{item.name}</p><p className="mt-1 text-sm text-slate-500">{item.description ?? 'No description'}</p></div><StatusBadge active={item.isActive} /></div><Actions onEdit={() => openEdit(item)} onDelete={() => setDeleting(item)} /></div>)}</div><Pagination page={page} totalCount={query.data?.totalCount ?? 0} pageSize={query.data?.pageSize ?? 20} onPageChange={setPage} loading={query.isFetching} /></>}</Card>
    <Drawer open={drawerOpen} title={editing ? 'Edit employee type' : 'Add employee type'} description="Use clear role names so assignments stay understandable across the team." onClose={() => setDrawerOpen(false)} footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={() => setDrawerOpen(false)}>Cancel</Button><Button type="submit" form="employee-type-form" loading={save.isPending}>{editing ? 'Save changes' : 'Add type'}</Button></div>}><form id="employee-type-form" className="space-y-5" onSubmit={event => { event.preventDefault(); save.mutate(form); }}><Field label="Role name" htmlFor="employee-type-name"><Input id="employee-type-name" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required /></Field><Field label="Description" htmlFor="employee-type-description"><Input id="employee-type-description" value={form.description} onChange={event => setForm({ ...form, description: event.target.value })} /></Field><CheckboxField label="Role is active" checked={form.isActive} onChange={isActive => setForm({ ...form, isActive })} /></form>{save.error && <p className="mt-4 text-sm font-medium text-red-600" role="alert">{errorMessage(save.error)}</p>}</Drawer>
    <DeleteDialog recordName={deleting?.name ?? 'employee type'} open={Boolean(deleting)} loading={remove.isPending} onCancel={() => setDeleting(null)} onConfirm={() => deleting && remove.mutate(deleting.id)} />
  </>;
}

type EmployeeForm = { name: string; email: string; phone: string; hireDate: string; notes: string; identityUserId: string; employeeTypeIds: string[]; password: string; isActive: boolean };
const emptyEmployee: EmployeeForm = { name: '', email: '', phone: '', hireDate: '', notes: '', identityUserId: '', employeeTypeIds: [], password: '', isActive: true };

export function EmployeesPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [search, setSearch] = useState('');
  const [typeFilter, setTypeFilter] = useState('');
  const [activeFilter, setActiveFilter] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<Employee | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [form, setForm] = useState<EmployeeForm>(emptyEmployee);
  const [deleting, setDeleting] = useState<Employee | null>(null);
  const types = useQuery({ queryKey: ['employee-types'], queryFn: () => listEmployeeTypes() });
  const query = useQuery({ queryKey: ['employees', search, typeFilter, activeFilter, page], queryFn: () => listEmployees(search, typeFilter || undefined, page, activeFilter === '' ? undefined : activeFilter === 'true') });
  const save = useMutation({ mutationFn: (input: EmployeeForm) => editing ? updateEmployee(editing.id, { name: input.name, email: input.email, phone: input.phone, hireDate: input.hireDate, notes: input.notes, identityUserId: input.identityUserId, employeeTypeIds: input.employeeTypeIds, isActive: input.isActive }) : createEmployee({ name: input.name, email: input.email, phone: input.phone, hireDate: input.hireDate, notes: input.notes, employeeTypeIds: input.employeeTypeIds, password: input.password || undefined }), onSuccess: () => { setDrawerOpen(false); setEditing(null); void client.invalidateQueries({ queryKey: ['employees'] }); toast.success(editing ? 'Employee updated.' : 'Employee added.'); }, onError: error => toast.error(errorMessage(error)) });
  const remove = useMutation({ mutationFn: deleteEmployee, onSuccess: () => { setDeleting(null); void client.invalidateQueries({ queryKey: ['employees'] }); toast.success('Employee deleted.'); }, onError: error => toast.error(errorMessage(error)) });
  function openCreate() { setEditing(null); setForm(emptyEmployee); setDrawerOpen(true); }
  function openEdit(employee: Employee) { setEditing(employee); setForm({ name: employee.name, email: employee.email, phone: employee.phone ?? '', hireDate: dateValue(employee.hireDate), notes: employee.notes ?? '', identityUserId: employee.identityUserId ?? '', employeeTypeIds: employee.employeeTypes.map(type => type.id), password: '', isActive: employee.isActive }); setDrawerOpen(true); }
  const columns: DataGridColumn<Employee>[] = [
    { id: 'employee', header: 'Employee', render: employee => <><p className="font-bold text-slate-900">{employee.name}</p><p className="mt-1 text-xs text-slate-400">{employee.email}</p></> },
    { id: 'roles', header: 'Roles', render: employee => <div className="flex flex-wrap gap-1.5">{employee.employeeTypes.length ? employee.employeeTypes.map(type => <Badge key={type.id} tone="info">{type.name}</Badge>) : <span className="text-sm text-slate-400">No roles assigned</span>}</div> },
    { id: 'access', header: 'Login access', render: employee => employee.identityUserId ? <Badge tone="success">Enabled</Badge> : <span className="text-sm text-slate-400">Not provisioned</span> },
    { id: 'status', header: 'Status', render: employee => <StatusBadge active={employee.isActive} /> },
  ];
  return <>
    <PageHeader title="Employees" description="Manage your team, assign roles, and provision login access when needed." meta={query.data && <Badge tone="info">{query.data.totalCount} total</Badge>} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add employee</Button>} />
    <Toolbar><SearchField value={search} onChange={next => { setSearch(next); setPage(1); }} placeholder="Search by name or email" /><Select className="lg:w-52" value={typeFilter} onChange={event => { setTypeFilter(event.target.value); setPage(1); }}><option value="">All employee types</option>{types.data?.items.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</Select><Select className="lg:w-44" value={activeFilter} onChange={event => { setActiveFilter(event.target.value); setPage(1); }}><option value="">All states</option><option value="true">Active only</option><option value="false">Inactive only</option></Select></Toolbar>
    <Card className="overflow-hidden p-0">{query.isLoading ? <div className="p-5"><div className="space-y-3"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div></div> : query.error ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : query.data?.items.length === 0 ? <TableEmpty title="No employees found" description={search || typeFilter || activeFilter ? 'Try adjusting your filters or add a new employee.' : 'Add the first team member to begin managing hotel operations.'} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add employee</Button>} /> : <><DataGrid caption="Employees" containerClassName="hidden md:block" rows={query.data?.items ?? []} columns={columns} getRowKey={employee => employee.id} actions={{ mode: 'buttons', getActions: () => getRecordActions(openEdit, setDeleting) }} /><div className="divide-y divide-slate-100 md:hidden">{query.data?.items.map(employee => <div key={employee.id} className="space-y-4 p-5"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{employee.name}</p><p className="mt-1 text-sm text-slate-500">{employee.email}</p></div><StatusBadge active={employee.isActive} /></div><div className="flex flex-wrap gap-1.5">{employee.employeeTypes.length ? employee.employeeTypes.map(type => <Badge key={type.id} tone="info">{type.name}</Badge>) : <span className="text-sm text-slate-400">No roles assigned</span>}</div><Actions onEdit={() => openEdit(employee)} onDelete={() => setDeleting(employee)} /></div>)}</div><Pagination page={page} totalCount={query.data?.totalCount ?? 0} pageSize={query.data?.pageSize ?? 20} onPageChange={setPage} loading={query.isFetching} /></>}</Card>
    <Drawer open={drawerOpen} title={editing ? 'Edit employee' : 'Add employee'} description="Keep team details current and assign the roles they need." onClose={() => setDrawerOpen(false)} footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={() => setDrawerOpen(false)}>Cancel</Button><Button type="submit" form="employee-form" loading={save.isPending}>{editing ? 'Save changes' : 'Add employee'}</Button></div>}><form id="employee-form" className="space-y-5" onSubmit={event => { event.preventDefault(); save.mutate(form); }}><div className="grid gap-5 sm:grid-cols-2"><Field label="Full name" htmlFor="employee-name"><Input id="employee-name" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required /></Field><Field label="Email address" htmlFor="employee-email"><Input id="employee-email" type="email" autoComplete="email" value={form.email} onChange={event => setForm({ ...form, email: event.target.value })} required /></Field><Field label="Phone number" htmlFor="employee-phone"><Input id="employee-phone" value={form.phone} onChange={event => setForm({ ...form, phone: event.target.value })} /></Field><Field label="Hire date" htmlFor="employee-hire-date"><Input id="employee-hire-date" type="date" value={form.hireDate} onChange={event => setForm({ ...form, hireDate: event.target.value })} required /></Field><Field label="Notes" htmlFor="employee-notes" className="sm:col-span-2"><Input id="employee-notes" value={form.notes} onChange={event => setForm({ ...form, notes: event.target.value })} /></Field><Field label="Employee types" htmlFor="employee-types" hint="Hold Ctrl or Command to select multiple roles." className="sm:col-span-2"><Select id="employee-types" multiple className="min-h-28" value={form.employeeTypeIds} onChange={event => setForm({ ...form, employeeTypeIds: Array.from(event.target.selectedOptions, option => option.value) })}>{types.data?.items.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</Select></Field>{!editing && <Field label="Login password" htmlFor="employee-password" hint="Leave blank if this employee does not need app access."><Input id="employee-password" type="password" autoComplete="new-password" value={form.password} onChange={event => setForm({ ...form, password: event.target.value })} /></Field>}</div><CheckboxField label="Employee is active" checked={form.isActive} onChange={isActive => setForm({ ...form, isActive })} /></form>{save.error && <p className="mt-4 text-sm font-medium text-red-600" role="alert">{errorMessage(save.error)}</p>}</Drawer>
    <DeleteDialog recordName={deleting?.name ?? 'employee'} open={Boolean(deleting)} loading={remove.isPending} onCancel={() => setDeleting(null)} onConfirm={() => deleting && remove.mutate(deleting.id)} />
  </>;
}

type RoomTypeForm = { name: string; description: string; maximumOccupancy: number; bedConfiguration: string; dailyRate: number; isActive: boolean };
const emptyRoomType: RoomTypeForm = { name: '', description: '', maximumOccupancy: 1, bedConfiguration: '', dailyRate: 0, isActive: true };

export function RoomTypesPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<RoomType | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [form, setForm] = useState<RoomTypeForm>(emptyRoomType);
  const [deleting, setDeleting] = useState<RoomType | null>(null);
  const query = useQuery({ queryKey: ['room-types', search, page], queryFn: () => listRoomTypes(search, page) });
  const save = useMutation({ mutationFn: (input: RoomTypeForm) => editing ? updateRoomType(editing.id, input) : createRoomType({ name: input.name, description: input.description, maximumOccupancy: input.maximumOccupancy, bedConfiguration: input.bedConfiguration, dailyRate: input.dailyRate }), onSuccess: () => { setDrawerOpen(false); setEditing(null); void client.invalidateQueries({ queryKey: ['room-types'] }); toast.success(editing ? 'Room type updated.' : 'Room type added.'); }, onError: error => toast.error(errorMessage(error)) });
  const remove = useMutation({ mutationFn: deleteRoomType, onSuccess: () => { setDeleting(null); void client.invalidateQueries({ queryKey: ['room-types'] }); toast.success('Room type deleted.'); }, onError: error => toast.error(errorMessage(error)) });
  function openCreate() { setEditing(null); setForm(emptyRoomType); setDrawerOpen(true); }
  function openEdit(item: RoomType) { setEditing(item); setForm({ name: item.name, description: item.description ?? '', maximumOccupancy: item.maximumOccupancy, bedConfiguration: item.bedConfiguration ?? '', dailyRate: item.dailyRate, isActive: item.isActive }); setDrawerOpen(true); }
  const columns: DataGridColumn<RoomType>[] = [
    { id: 'type', header: 'Room type', render: item => <><p className="font-bold text-slate-900">{item.name}</p><p className="mt-1 text-xs text-slate-400">{item.description ?? 'No description'}</p></> },
    { id: 'occupancy', header: 'Occupancy', render: item => `Up to ${item.maximumOccupancy}` },
    { id: 'beds', header: 'Bed configuration', render: item => item.bedConfiguration ?? 'Not specified' },
    { id: 'rate', header: 'Daily rate', className: 'font-semibold text-slate-700', render: item => `${item.dailyRate.toFixed(2)} / night` },
    { id: 'status', header: 'Status', render: item => <StatusBadge active={item.isActive} /> },
  ];
  return <>
    <PageHeader title="Room types" description="Configure occupancy and bed layouts used across the room inventory." meta={query.data && <Badge tone="info">{query.data.totalCount} total</Badge>} action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add type</Button>} />
    <Toolbar><SearchField value={search} onChange={next => { setSearch(next); setPage(1); }} placeholder="Search room types" /></Toolbar>
    <Card className="overflow-hidden p-0">{query.isLoading ? <div className="p-5"><div className="space-y-3"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div></div> : query.error ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : query.data?.items.length === 0 ? <TableEmpty title="No room types found" description="Create a room type to describe occupancy, bed configuration, and pricing for your inventory." action={<Button onClick={openCreate}><Plus className="h-4 w-4" /> Add type</Button>} /> : <><DataGrid caption="Room types" containerClassName="hidden md:block" rows={query.data?.items ?? []} columns={columns} getRowKey={item => item.id} actions={{ mode: 'buttons', getActions: () => getRecordActions(openEdit, setDeleting) }} /><div className="divide-y divide-slate-100 md:hidden">{query.data?.items.map(item => <div key={item.id} className="space-y-3 p-5"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{item.name}</p><p className="mt-1 text-sm text-slate-500">Up to {item.maximumOccupancy} guests · {item.bedConfiguration ?? 'Beds not specified'}</p><p className="mt-1 text-sm font-semibold text-brand-700">{item.dailyRate.toFixed(2)} per night</p></div><StatusBadge active={item.isActive} /></div><Actions onEdit={() => openEdit(item)} onDelete={() => setDeleting(item)} /></div>)}</div><Pagination page={page} totalCount={query.data?.totalCount ?? 0} pageSize={query.data?.pageSize ?? 20} onPageChange={setPage} loading={query.isFetching} /></>}</Card>
    <Drawer open={drawerOpen} title={editing ? 'Edit room type' : 'Add room type'} description="Describe the room clearly so front desk and housekeeping share the same context." onClose={() => setDrawerOpen(false)} footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={() => setDrawerOpen(false)}>Cancel</Button><Button type="submit" form="room-type-form" loading={save.isPending}>{editing ? 'Save changes' : 'Add type'}</Button></div>}><form id="room-type-form" className="space-y-5" onSubmit={event => { event.preventDefault(); save.mutate(form); }}><Field label="Type name" htmlFor="room-type-name"><Input id="room-type-name" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required /></Field><div className="grid gap-5 sm:grid-cols-2"><Field label="Maximum occupancy" htmlFor="room-type-occupancy"><Input id="room-type-occupancy" type="number" min="1" value={form.maximumOccupancy} onChange={event => setForm({ ...form, maximumOccupancy: Number(event.target.value) })} required /></Field><Field label="Daily rate" htmlFor="room-type-daily-rate"><Input id="room-type-daily-rate" type="number" min="0" step="0.01" value={form.dailyRate} onChange={event => setForm({ ...form, dailyRate: Number(event.target.value) })} required /></Field></div><Field label="Bed configuration" htmlFor="room-type-bed"><Input id="room-type-bed" placeholder="King bed" value={form.bedConfiguration} onChange={event => setForm({ ...form, bedConfiguration: event.target.value })} /></Field><Field label="Description" htmlFor="room-type-description"><Input id="room-type-description" value={form.description} onChange={event => setForm({ ...form, description: event.target.value })} /></Field><CheckboxField label="Room type is active" checked={form.isActive} onChange={isActive => setForm({ ...form, isActive })} /></form>{save.error && <p className="mt-4 text-sm font-medium text-red-600" role="alert">{errorMessage(save.error)}</p>}</Drawer>
    <DeleteDialog recordName={deleting?.name ?? 'room type'} open={Boolean(deleting)} loading={remove.isPending} onCancel={() => setDeleting(null)} onConfirm={() => deleting && remove.mutate(deleting.id)} />
  </>;
}

type RoomForm = { roomNumber: string; floor: number; roomTypeId: string; housekeepingStatus: HousekeepingStatus; isActive: boolean };
const emptyRoom: RoomForm = { roomNumber: '', floor: 1, roomTypeId: '', housekeepingStatus: 'Available', isActive: true };

function statusTone(status: HousekeepingStatus) {
  if (status === 'Available') return 'success' as const;
  if (status === 'Occupied') return 'info' as const;
  if (status === 'Cleaning') return 'warning' as const;
  return 'danger' as const;
}

function GraphicalRoom({ room, onEdit }: { room: Room; onEdit: () => void }) {
  return <button type="button" onClick={onEdit} className={`min-h-28 rounded-2xl border p-3 text-left transition ${room.isActive ? 'border-slate-200 bg-white hover:-translate-y-0.5 hover:border-brand-300 hover:shadow-md' : 'border-slate-200 bg-slate-100 opacity-60'}`}>
    <div className="flex items-start justify-between gap-2"><span className="text-lg font-extrabold text-slate-950">{room.roomNumber}</span><Badge tone={statusTone(room.housekeepingStatus)}>{room.housekeepingStatus}</Badge></div>
    <p className="mt-4 truncate text-xs font-semibold text-slate-500">{room.roomTypeName || 'Unassigned type'}</p>
  </button>;
}

export function RoomsPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [search, setSearch] = useState('');
  const [typeFilter, setTypeFilter] = useState('');
  const [status, setStatus] = useState<HousekeepingStatus | ''>('');
  const [activeFilter, setActiveFilter] = useState('');
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<Room | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [form, setForm] = useState<RoomForm>(emptyRoom);
  const [deleting, setDeleting] = useState<Room | null>(null);
  const [view, setView] = useState<'table' | 'graphical'>('table');
  const types = useQuery({ queryKey: ['room-types'], queryFn: () => listRoomTypes() });
  const query = useQuery({ queryKey: ['rooms', search, typeFilter, status, activeFilter, page], queryFn: () => listRooms(search, typeFilter || undefined, status || undefined, page, activeFilter === '' ? undefined : activeFilter === 'true') });
  const layout = useQuery({ queryKey: ['floor-layout'], queryFn: getFloorLayout });
  const save = useMutation({ mutationFn: (input: RoomForm) => editing ? updateRoom(editing.id, input) : Promise.reject(new Error('Select a room to edit.')), onSuccess: () => { setDrawerOpen(false); setEditing(null); void client.invalidateQueries({ queryKey: ['rooms'] }); void client.invalidateQueries({ queryKey: ['floor-layout'] }); toast.success('Room updated.'); }, onError: error => toast.error(errorMessage(error)) });
  const remove = useMutation({ mutationFn: deleteRoom, onSuccess: () => { setDeleting(null); void client.invalidateQueries({ queryKey: ['rooms'] }); toast.success('Room deleted.'); }, onError: error => toast.error(errorMessage(error)) });
  function openEdit(room: Room) { setEditing(room); setForm({ roomNumber: room.roomNumber, floor: room.floor, roomTypeId: room.roomTypeId, housekeepingStatus: room.housekeepingStatus, isActive: room.isActive }); setDrawerOpen(true); }
  const columns: DataGridColumn<Room>[] = [
    { id: 'room', header: 'Room', render: room => <p className="font-bold text-slate-900">Room {room.roomNumber}</p> },
    { id: 'type', header: 'Type', render: room => room.roomTypeName },
    { id: 'floor', header: 'Floor', render: room => room.floor },
    { id: 'housekeeping', header: 'Housekeeping', render: room => <Badge tone={statusTone(room.housekeepingStatus)}>{room.housekeepingStatus}</Badge> },
    { id: 'status', header: 'Status', render: room => <StatusBadge active={room.isActive} /> },
  ];
  return <>
    <PageHeader title="Rooms" description="Review every generated room in a table or floor plan, then edit its operational properties." meta={query.data && <Badge tone="info">{query.data.totalCount} total</Badge>} action={<div className="flex gap-2"><Button variant={view === 'table' ? 'primary' : 'secondary'} onClick={() => setView('table')}>Table</Button><Button variant={view === 'graphical' ? 'primary' : 'secondary'} onClick={() => setView('graphical')}>Graphical</Button></div>} />
    <Toolbar><SearchField value={search} onChange={next => { setSearch(next); setPage(1); }} placeholder="Search room number" /><Select className="lg:w-52" value={typeFilter} onChange={event => { setTypeFilter(event.target.value); setPage(1); }}><option value="">All room types</option>{types.data?.items.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</Select><Select className="lg:w-44" value={status} onChange={event => { setStatus(event.target.value as HousekeepingStatus | ''); setPage(1); }}><option value="">All statuses</option>{statuses.map(item => <option key={item}>{item}</option>)}</Select><Select className="lg:w-44" value={activeFilter} onChange={event => { setActiveFilter(event.target.value); setPage(1); }}><option value="">All states</option><option value="true">Active only</option><option value="false">Inactive only</option></Select></Toolbar>
    <Card className="overflow-hidden p-0">{query.isLoading ? <div className="p-5"><div className="space-y-3"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div></div> : query.error ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : query.data?.items.length === 0 ? <TableEmpty title="No rooms found" description={search || typeFilter || status || activeFilter ? 'Try adjusting your filters.' : 'Set up floors and room counts in the Floor setup page to generate rooms.'} /> : view === 'table' ? <><DataGrid caption="Rooms" containerClassName="hidden md:block" rows={query.data?.items ?? []} columns={columns} getRowKey={room => room.id} actions={{ mode: 'buttons', getActions: () => getRecordActions(openEdit, setDeleting) }} /><div className="divide-y divide-slate-100 md:hidden">{query.data?.items.map(room => <div key={room.id} className="space-y-4 p-5"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">Room {room.roomNumber}</p><p className="mt-1 text-sm text-slate-500">{room.roomTypeName} · Floor {room.floor}</p></div><StatusBadge active={room.isActive} /></div><Badge tone={statusTone(room.housekeepingStatus)}>{room.housekeepingStatus}</Badge><Actions onEdit={() => openEdit(room)} onDelete={() => setDeleting(room)} /></div>)}</div><Pagination page={page} totalCount={query.data?.totalCount ?? 0} pageSize={query.data?.pageSize ?? 20} onPageChange={setPage} loading={query.isFetching} /></> : <div className="space-y-6 p-5">{(layout.data ?? []).map((floor: Floor) => { const rooms = floor.rooms.filter(room => (!search || room.roomNumber.toLowerCase().includes(search.toLowerCase())) && (!typeFilter || room.roomTypeId === typeFilter) && (!status || room.housekeepingStatus === status) && (activeFilter === '' || String(room.isActive) === activeFilter)); return <section key={floor.id}><div className="mb-3 flex items-center justify-between"><h2 className="text-lg font-bold text-slate-950">{floor.name}</h2><Badge tone="info">{rooms.length} rooms</Badge></div>{rooms.length ? <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">{rooms.map(room => <GraphicalRoom key={room.id} room={room} onEdit={() => openEdit(room)} />)}</div> : <p className="rounded-xl bg-slate-50 p-4 text-sm text-slate-500">No rooms match the current filters.</p>}</section>; })}</div>}</Card>
    <Drawer open={drawerOpen} title="Edit room" description="Update the room number, type, housekeeping state, or active state." onClose={() => setDrawerOpen(false)} footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={() => setDrawerOpen(false)}>Cancel</Button><Button type="submit" form="room-form" loading={save.isPending}>Save changes</Button></div>}><form id="room-form" className="space-y-5" onSubmit={event => { event.preventDefault(); save.mutate(form); }}><div className="grid gap-5 sm:grid-cols-2"><Field label="Room number" htmlFor="room-number"><Input id="room-number" value={form.roomNumber} onChange={event => setForm({ ...form, roomNumber: event.target.value })} required /></Field><Field label="Floor" htmlFor="room-floor"><Input id="room-floor" type="number" value={form.floor} onChange={event => setForm({ ...form, floor: Number(event.target.value) })} required /></Field></div><Field label="Room type" htmlFor="room-type"><Select id="room-type" value={form.roomTypeId} onChange={event => setForm({ ...form, roomTypeId: event.target.value })} required><option value="">Select a room type</option>{types.data?.items.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</Select></Field><Field label="Housekeeping status" htmlFor="room-status"><Select id="room-status" value={form.housekeepingStatus} onChange={event => setForm({ ...form, housekeepingStatus: event.target.value as HousekeepingStatus })}>{statuses.map(item => <option key={item}>{item}</option>)}</Select></Field><CheckboxField label="Room is active" checked={form.isActive} onChange={isActive => setForm({ ...form, isActive })} /></form>{save.error && <p className="mt-4 text-sm font-medium text-red-600" role="alert">{errorMessage(save.error)}</p>}</Drawer>
    <DeleteDialog recordName={`room ${deleting?.roomNumber ?? ''}`} open={Boolean(deleting)} loading={remove.isPending} onCancel={() => setDeleting(null)} onConfirm={() => deleting && remove.mutate(deleting.id)} />
  </>;
}
