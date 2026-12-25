import { useState, type FormEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Badge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { Field, Input } from '../../components/FormControls';
import { PageHeader } from '../../components/PageHeader';
import { useToast } from '../../components/ToastContext';
import { createGuest, createReservation, getAvailability, listGuests, listReservations, setReservationStatus, type AvailabilityRoom, type ReservationStatus } from './managementApi';

const today = new Date().toISOString().slice(0, 10);
const tomorrow = new Date(Date.now() + 86400000).toISOString().slice(0, 10);
const statusTone = (status: string) => status === 'Confirmed' || status === 'Paid' ? 'success' : status === 'CheckedIn' ? 'info' : status === 'Cancelled' ? 'danger' : 'warning';
const stayNights = (checkInDate: string, checkOutDate: string) => {
  const checkIn = Date.parse(`${checkInDate}T00:00:00`);
  const checkOut = Date.parse(`${checkOutDate}T00:00:00`);
  return Number.isFinite(checkIn) && Number.isFinite(checkOut) ? Math.max(0, Math.round((checkOut - checkIn) / 86400000)) : 0;
};

export function ReservationsPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [checkInDate, setCheckInDate] = useState(today);
  const [checkOutDate, setCheckOutDate] = useState(tomorrow);
  const [guestId, setGuestId] = useState('');
  const [guestSearch, setGuestSearch] = useState('');
  const [roomIds, setRoomIds] = useState<string[]>([]);
  const [notes, setNotes] = useState('');
  const [quickGuest, setQuickGuest] = useState({ name: '', email: '', phone: '' });
  const [showQuickGuest, setShowQuickGuest] = useState(false);
  const guests = useQuery({ queryKey: ['reservation-guests', guestSearch], queryFn: () => listGuests(guestSearch, 1, true) });
  const availability = useQuery({ queryKey: ['availability', checkInDate, checkOutDate], queryFn: () => getAvailability(checkInDate, checkOutDate), enabled: Boolean(checkInDate && checkOutDate && checkOutDate > checkInDate) });
  const reservations = useQuery({ queryKey: ['reservations'], queryFn: listReservations });
  const saveGuest = useMutation({ mutationFn: () => createGuest({ name: quickGuest.name, email: quickGuest.email, phone: quickGuest.phone || null, nationality: null, dateOfBirth: null, address: null, identityDocumentType: null, identityDocumentNumber: null, notes: null }), onSuccess: guest => { setGuestId(guest.id); setGuestSearch(guest.name); setShowQuickGuest(false); void client.invalidateQueries({ queryKey: ['reservation-guests'] }); toast.success('Guest added.'); }, onError: error => toast.error(error instanceof Error ? error.message : 'Could not add guest.') });
  const save = useMutation({ mutationFn: () => createReservation({ guestId, checkInDate, checkOutDate, roomIds, paymentAmount: 0, paymentStatus: 'Pending', status: 'Confirmed', notes }), onSuccess: () => { setRoomIds([]); setNotes(''); void client.invalidateQueries({ queryKey: ['reservations'] }); void client.invalidateQueries({ queryKey: ['availability'] }); toast.success('Reservation confirmed.'); }, onError: error => toast.error(error instanceof Error ? error.message : 'Could not create reservation.') });
  const status = useMutation({ mutationFn: ({ id, next }: { id: string; next: ReservationStatus }) => setReservationStatus(id, next), onSuccess: () => { void client.invalidateQueries({ queryKey: ['reservations'] }); void client.invalidateQueries({ queryKey: ['availability'] }); } });
  const selectedRooms = availability.data?.flatMap(floor => floor.rooms).filter(room => roomIds.includes(room.id)) ?? [];
  const nights = stayNights(checkInDate, checkOutDate);
  const nightlyTotal = selectedRooms.reduce((total, room) => total + (room.dailyRate ?? 0), 0);
  const finalPrice = nightlyTotal * nights;

  function toggleRoom(room: AvailabilityRoom) {
    if (!room.isAvailable) return;
    setRoomIds(current => current.includes(room.id) ? current.filter(id => id !== room.id) : [...current, room.id]);
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!guestId || roomIds.length === 0) {
      toast.error('Choose a guest and at least one room.');
      return;
    }

    save.mutate();
  }

  return <>
    <PageHeader title="Reservations" description="Pick dates, see every floor at a glance, and reserve multiple rooms in one flow." />
    <div className="grid gap-6 xl:grid-cols-[minmax(0,1fr)_380px]">
      <div className="space-y-6">
        <Card className="p-5">
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Check-in" htmlFor="reservation-check-in"><Input id="reservation-check-in" type="date" value={checkInDate} onChange={event => setCheckInDate(event.target.value)} /></Field>
            <Field label="Check-out" htmlFor="reservation-check-out"><Input id="reservation-check-out" type="date" value={checkOutDate} onChange={event => setCheckOutDate(event.target.value)} /></Field>
          </div>
        </Card>
        {availability.data?.map(floor => <Card key={floor.number} className="p-5">
          <div className="mb-4 flex items-center justify-between">
            <div><h2 className="text-lg font-bold text-slate-950">{floor.name}</h2><p className="text-sm text-slate-500">Green rooms can be reserved for these dates.</p></div>
            <Badge tone="info">{floor.rooms.filter(room => room.isAvailable).length} available</Badge>
          </div>
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
            {floor.rooms.map(room => <button type="button" key={room.id} disabled={!room.isAvailable} onClick={() => toggleRoom(room)} className={`rounded-2xl border p-3 text-left transition ${roomIds.includes(room.id) ? 'border-brand-500 bg-brand-50 ring-2 ring-brand-200' : room.isAvailable ? 'border-emerald-200 bg-emerald-50/50 hover:border-emerald-400' : 'border-slate-200 bg-slate-100 opacity-60'}`}>
              <div className="flex items-center justify-between"><span className="text-lg font-extrabold text-slate-950">{room.roomNumber}</span><span className={`h-2.5 w-2.5 rounded-full ${room.isAvailable ? 'bg-emerald-500' : 'bg-slate-400'}`} /></div>
              <p className="mt-3 truncate text-xs font-semibold text-slate-500">{room.roomTypeName}</p>
              <p className="mt-1 text-xs font-bold text-brand-700">{(room.dailyRate ?? 0).toFixed(2)} / night</p>
              <p className="mt-1 text-[11px] text-slate-400">{room.isAvailable ? 'Available' : room.housekeepingStatus}</p>
            </button>)}
          </div>
        </Card>)}
      </div>
      <div className="space-y-6">
        <Card className="p-5">
          <h2 className="text-lg font-bold text-slate-950">New reservation</h2>
          <form className="mt-5 space-y-4" onSubmit={submit}>
            <Field label="Guest" htmlFor="reservation-guest">
              <Input id="reservation-guest" placeholder="Search guest name" value={guestSearch} onChange={event => { setGuestSearch(event.target.value); setGuestId(''); }} />
              {guestSearch && guests.data?.items.length ? <div className="mt-2 max-h-36 overflow-auto rounded-xl border border-slate-200 bg-white">{guests.data.items.map(guest => <button type="button" key={guest.id} onClick={() => { setGuestId(guest.id); setGuestSearch(guest.name); }} className={`block w-full px-3 py-2 text-left text-sm hover:bg-slate-50 ${guestId === guest.id ? 'bg-brand-50 font-bold' : ''}`}>{guest.name}<span className="ml-2 text-xs text-slate-400">{guest.email}</span></button>)}</div> : null}
            </Field>
            <button type="button" className="text-left text-sm font-bold text-brand-700" onClick={() => setShowQuickGuest(current => !current)}>+ Add a new guest</button>
            {showQuickGuest && <div className="space-y-3 rounded-2xl bg-slate-50 p-3"><Input placeholder="Guest name" value={quickGuest.name} onChange={event => setQuickGuest({ ...quickGuest, name: event.target.value })} /><Input type="email" placeholder="Email" value={quickGuest.email} onChange={event => setQuickGuest({ ...quickGuest, email: event.target.value })} /><Input placeholder="Phone (optional)" value={quickGuest.phone} onChange={event => setQuickGuest({ ...quickGuest, phone: event.target.value })} /><Button type="button" variant="secondary" onClick={() => saveGuest.mutate()} loading={saveGuest.isPending}>Create guest</Button></div>}
            <Field label="Notes" htmlFor="reservation-notes"><Input id="reservation-notes" value={notes} onChange={event => setNotes(event.target.value)} placeholder="Arrival notes, preferences…" /></Field>
            <div className="rounded-2xl bg-slate-950 p-4 text-white">
              <div className="flex justify-between text-sm"><span>{selectedRooms.length} rooms selected</span><span>{nights} nights</span></div>
              <div className="mt-3 flex justify-between text-sm text-slate-300"><span>Room rates per night</span><span>{nightlyTotal.toFixed(2)}</span></div>
              <div className="mt-3 border-t border-white/10 pt-3"><span className="text-xs font-semibold uppercase tracking-[0.12em] text-slate-400">Final price</span><p className="mt-1 text-2xl font-extrabold">{finalPrice.toFixed(2)}</p></div>
            </div>
            <Button type="submit" className="w-full" loading={save.isPending}>Confirm reservation</Button>
          </form>
        </Card>
        <Card className="p-5">
          <h2 className="text-lg font-bold text-slate-950">Recent reservations</h2>
          <div className="mt-4 space-y-3">{reservations.data?.slice(0, 6).map(reservation => <div key={reservation.id} className="rounded-2xl border border-slate-200 p-3"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{reservation.guestName}</p><p className="text-xs text-slate-500">{reservation.checkInDate} → {reservation.checkOutDate} · {reservation.rooms.map(room => room.roomNumber).join(', ')}</p><p className="mt-1 text-xs font-semibold text-slate-700">Total {reservation.totalAmount.toFixed(2)}</p></div><Badge tone={statusTone(reservation.status)}>{reservation.status}</Badge></div>{reservation.status === 'Confirmed' && <Button variant="ghost" buttonSize="sm" className="mt-2" onClick={() => status.mutate({ id: reservation.id, next: 'CheckedIn' })}>Check in</Button>}{reservation.status === 'CheckedIn' && <Button variant="ghost" buttonSize="sm" className="mt-2" onClick={() => status.mutate({ id: reservation.id, next: 'CheckedOut' })}>Check out</Button>}</div>)}</div>
        </Card>
      </div>
    </div>
  </>;
}
