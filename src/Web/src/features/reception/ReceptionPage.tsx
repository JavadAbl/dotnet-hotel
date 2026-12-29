import { useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { CalendarDays, Check, CircleDollarSign, Clock3, DoorOpen, RefreshCw, Search, Users } from 'lucide-react';
import { Badge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { ErrorState } from '../../components/Feedback';
import { Input } from '../../components/FormControls';
import { PageHeader } from '../../components/PageHeader';
import { useToast } from '../../components/ToastContext';
import { listReceptionSituations, setReservationStatus, type ReservationStatus } from '../management/managementApi';

type View = 'Today' | 'Arrivals' | 'In-house' | 'Departures' | 'All';

const localDate = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
const today = localDate(new Date());
const dateLabel = (value: string) => new Date(`${value}T00:00:00`).toLocaleDateString(undefined, { month: 'short', day: 'numeric' });
const statusTone = (status: string) => status === 'Confirmed' || status === 'Paid' || status === 'Available' ? 'success' : status === 'CheckedIn' || status === 'Occupied' ? 'info' : status === 'Cancelled' || status === 'NoShow' || status === 'Maintenance' ? 'danger' : 'warning';
const money = (amount: number) => new Intl.NumberFormat(undefined, { maximumFractionDigits: 2 }).format(amount);

export function ReceptionPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [view, setView] = useState<View>('Today');
  const [search, setSearch] = useState('');
  const situations = useQuery({ queryKey: ['reception-situations'], queryFn: listReceptionSituations });
  const status = useMutation({
    mutationFn: ({ id, next }: { id: string; next: ReservationStatus }) => setReservationStatus(id, next),
    onSuccess: (_, variables) => {
      void client.invalidateQueries({ queryKey: ['reception-situations'] });
      void client.invalidateQueries({ queryKey: ['reservations'] });
      void client.invalidateQueries({ queryKey: ['availability'] });
      toast.success(variables.next === 'CheckedIn' ? 'Guest checked in.' : 'Guest checked out.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not update reservation status.'),
  });

  const all = useMemo(() => situations.data ?? [], [situations.data]);
  const arrivals = all.filter(item => item.checkInDate === today && (item.status === 'Draft' || item.status === 'Confirmed'));
  const inHouse = all.filter(item => item.status === 'CheckedIn');
  const departures = all.filter(item => item.checkOutDate === today && (item.status === 'CheckedIn' || item.status === 'CheckedOut'));
  const duePayments = all.filter(item => item.status !== 'Cancelled' && item.status !== 'NoShow' && (item.paymentStatus === 'Pending' || item.paymentStatus === 'PartiallyPaid'));
  const filtered = useMemo(() => {
    const term = search.trim().toLocaleLowerCase();
    return all.filter(item => {
      const matchesView = view === 'All'
        || view === 'Arrivals' && item.checkInDate === today && (item.status === 'Draft' || item.status === 'Confirmed')
        || view === 'In-house' && item.status === 'CheckedIn'
        || view === 'Departures' && (item.status === 'CheckedIn' || item.status === 'CheckedOut') && item.checkOutDate === today
        || view === 'Today' && item.status !== 'Cancelled' && item.status !== 'NoShow' && (item.checkInDate === today || item.checkOutDate === today || item.status === 'CheckedIn');
      const matchesSearch = !term || [item.guestName, item.guestEmail, item.guestPhone ?? '', ...item.rooms.map(room => room.roomNumber)].some(value => value.toLocaleLowerCase().includes(term));
      return matchesView && matchesSearch;
    }).sort((left, right) => left.checkInDate.localeCompare(right.checkInDate) || left.guestName.localeCompare(right.guestName));
  }, [all, search, view]);

  return <>
    <PageHeader eyebrow="Front desk" title="Reception" description={`Today’s guest arrivals, in-house stays, departures, and room assignments · ${new Date(`${today}T00:00:00`).toLocaleDateString(undefined, { weekday: 'long', month: 'long', day: 'numeric' })}`} action={<Button variant="secondary" onClick={() => void situations.refetch()} loading={situations.isFetching}><RefreshCw className="h-4 w-4" /> Refresh</Button>} />

    <div className="mb-6 grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
      <Summary icon={CalendarDays} label="Arrivals today" value={arrivals.length} detail="Scheduled check-ins" tone="brand" />
      <Summary icon={Users} label="Currently in-house" value={inHouse.length} detail="Active stays" tone="blue" />
      <Summary icon={DoorOpen} label="Departures today" value={departures.length} detail="Expected check-outs" tone="amber" />
      <Summary icon={CircleDollarSign} label="Payment follow-up" value={duePayments.length} detail="Pending or partial" tone="rose" />
    </div>

    <Card className="overflow-hidden p-0">
      <div className="border-b border-slate-200 p-4 sm:p-5">
        <div className="flex flex-col gap-4 xl:flex-row xl:items-center xl:justify-between">
          <div>
            <h2 className="text-lg font-bold text-slate-950">Guest and room status</h2>
            <p className="mt-1 text-sm text-slate-500">Review stay details and update check-in or check-out status.</p>
          </div>
          <label className="relative block w-full xl:max-w-xs">
            <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
            <Input aria-label="Search guests or rooms" className="pl-9" placeholder="Search guest, phone, or room" value={search} onChange={event => setSearch(event.target.value)} />
          </label>
        </div>
        <div className="mt-4 flex gap-2 overflow-x-auto pb-1" role="tablist" aria-label="Reception guest views">
          {(['Today', 'Arrivals', 'In-house', 'Departures', 'All'] as const).map(item => <button key={item} type="button" role="tab" aria-selected={view === item} onClick={() => setView(item)} className={`whitespace-nowrap rounded-xl px-3 py-2 text-sm font-semibold transition ${view === item ? 'bg-slate-950 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200'}`}>{item}</button>)}
        </div>
      </div>

      {situations.isLoading ? <div className="space-y-3 p-5"><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /><div className="h-12 animate-pulse rounded-xl bg-slate-100" /></div>
        : situations.error ? <ErrorState error={situations.error} onRetry={() => void situations.refetch()} />
          : filtered.length === 0 ? <div className="px-5 py-14 text-center"><div className="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-slate-100 text-slate-500"><Clock3 className="h-5 w-5" /></div><h3 className="mt-4 text-base font-bold text-slate-900">No guest stays found</h3><p className="mt-1 text-sm text-slate-500">{search ? 'Try a different guest name or room number.' : `There are no ${view.toLowerCase()} stays to show.`}</p></div>
            : <div className="overflow-x-auto">
              <table className="w-full min-w-[1040px] text-left">
                <thead className="bg-slate-50 text-[11px] font-bold uppercase tracking-[0.12em] text-slate-500"><tr><th className="px-5 py-3">Guest</th><th className="px-5 py-3">Rooms</th><th className="px-5 py-3">Stay</th><th className="px-5 py-3">Reservation</th><th className="px-5 py-3">Payment</th><th className="px-5 py-3 text-right">Balance</th><th className="px-5 py-3 text-right">Action</th></tr></thead>
                <tbody className="divide-y divide-slate-100">{filtered.map(item => <tr key={item.reservationId} className="align-top transition hover:bg-slate-50/70">
                  <td className="px-5 py-4"><p className="font-bold text-slate-900">{item.guestName}</p><p className="mt-1 text-xs text-slate-500">{item.guestPhone ?? item.guestEmail}</p>{item.guestPhone && <p className="mt-0.5 text-xs text-slate-400">{item.guestEmail}</p>}</td>
                  <td className="px-5 py-4"><div className="space-y-2">{item.rooms.map(room => <div key={room.roomId} className="min-w-48 rounded-xl border border-slate-200 bg-white px-3 py-2"><div className="flex items-center justify-between gap-3"><span className="font-bold text-slate-900">Room {room.roomNumber}</span><Badge tone={statusTone(room.housekeepingStatus)}>{room.housekeepingStatus}</Badge></div><p className="mt-1 text-xs text-slate-500">Floor {room.floor} · {room.roomTypeName}</p></div>)}</div></td>
                  <td className="whitespace-nowrap px-5 py-4"><p className="text-sm font-semibold text-slate-800">{dateLabel(item.checkInDate)} – {dateLabel(item.checkOutDate)}</p><p className="mt-1 text-xs text-slate-400">{item.checkInDate === today ? 'Arriving today' : item.checkOutDate === today ? 'Departing today' : 'Guest stay'}</p></td>
                  <td className="px-5 py-4"><Badge tone={statusTone(item.status)}>{item.status}</Badge></td>
                  <td className="px-5 py-4"><Badge tone={statusTone(item.paymentStatus)}>{item.paymentStatus}</Badge><p className="mt-1 text-xs text-slate-400">Paid {money(item.paymentAmount)}</p></td>
                  <td className="whitespace-nowrap px-5 py-4 text-right"><p className="font-bold text-slate-900">{money(Math.max(0, item.totalAmount - item.paymentAmount))}</p><p className="mt-1 text-xs text-slate-400">of {money(item.totalAmount)}</p></td>
                  <td className="px-5 py-4 text-right">{item.status === 'Confirmed' ? <Button buttonSize="sm" loading={status.isPending} onClick={() => status.mutate({ id: item.reservationId, next: 'CheckedIn' })}><Check className="h-4 w-4" /> Check in</Button> : item.status === 'CheckedIn' ? <Button variant="secondary" buttonSize="sm" loading={status.isPending} onClick={() => status.mutate({ id: item.reservationId, next: 'CheckedOut' })}>Check out</Button> : <span className="text-xs text-slate-400">—</span>}</td>
                </tr>)}</tbody>
              </table>
              <div className="border-t border-slate-100 px-5 py-3 text-xs font-medium text-slate-500">Showing {filtered.length} {filtered.length === 1 ? 'reservation' : 'reservations'}</div>
            </div>}
    </Card>
  </>;
}

function Summary({ icon: Icon, label, value, detail, tone }: { icon: typeof CalendarDays; label: string; value: number; detail: string; tone: 'brand' | 'blue' | 'amber' | 'rose' }) {
  const iconTone = { brand: 'bg-brand-50 text-brand-700', blue: 'bg-blue-50 text-blue-700', amber: 'bg-amber-50 text-amber-700', rose: 'bg-rose-50 text-rose-700' };
  return <Card className="p-4"><div className="flex items-start justify-between gap-3"><div><p className="text-sm font-semibold text-slate-500">{label}</p><p className="mt-2 text-3xl font-extrabold tracking-tight text-slate-950">{value}</p><p className="mt-1 text-xs text-slate-400">{detail}</p></div><span className={`flex h-10 w-10 items-center justify-center rounded-xl ${iconTone[tone]}`}><Icon className="h-5 w-5" /></span></div></Card>;
}
