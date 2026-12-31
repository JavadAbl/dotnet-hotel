import { useEffect, useState, type FormEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import Select, { type StylesConfig } from 'react-select';
import { Badge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { Field, Input } from '../../components/FormControls';
import { Modal } from '../../components/Overlay';
import { PageHeader } from '../../components/PageHeader';
import { useToast } from '../../components/ToastContext';
import { createReservation, getAvailability, listGuests, listReservations, setReservationStatus, type AvailabilityRoom, type ReservationStatus } from './managementApi';

const today = new Date().toISOString().slice(0, 10);
const tomorrow = new Date(Date.now() + 86400000).toISOString().slice(0, 10);
const statusTone = (status: string) => status === 'Confirmed' || status === 'Paid' ? 'success' : status === 'CheckedIn' ? 'info' : status === 'Cancelled' ? 'danger' : 'warning';
const stayNights = (checkInDate: string, checkOutDate: string) => {
  const checkIn = Date.parse(`${checkInDate}T00:00:00`);
  const checkOut = Date.parse(`${checkOutDate}T00:00:00`);
  return Number.isFinite(checkIn) && Number.isFinite(checkOut) ? Math.max(0, Math.round((checkOut - checkIn) / 86400000)) : 0;
};

type ReservationInput = { room: AvailabilityRoom; guestId: string; checkInDate: string; checkOutDate: string; notes: string };
type GuestOption = { value: string; label: string; email: string; identityDocumentType: string | null; identityDocumentNumber: string | null };

const guestSelectStyles: StylesConfig<GuestOption, false> = {
  control: (base, state) => ({
    ...base,
    minHeight: 48,
    borderColor: state.isFocused ? '#6366f1' : '#cbd5e1',
    borderRadius: 14,
    boxShadow: state.isFocused ? '0 0 0 3px rgb(99 102 241 / 0.15)' : 'none',
    '&:hover': { borderColor: state.isFocused ? '#6366f1' : '#94a3b8' },
  }),
  menu: base => ({ ...base, zIndex: 70, overflow: 'hidden', borderRadius: 14 }),
  menuPortal: base => ({ ...base, zIndex: 70 }),
  option: (base, state) => ({
    ...base,
    backgroundColor: state.isSelected ? '#eef2ff' : state.isFocused ? '#f8fafc' : '#ffffff',
    color: '#0f172a',
    cursor: 'pointer',
  }),
};

export function ReservationsPage() {
  const client = useQueryClient();
  const toast = useToast();
  const [checkInDate, setCheckInDate] = useState(today);
  const [checkOutDate, setCheckOutDate] = useState(tomorrow);
  const [selectedRoom, setSelectedRoom] = useState<AvailabilityRoom | null>(null);
  const [selectedGuest, setSelectedGuest] = useState<GuestOption | null>(null);
  const [guestSearch, setGuestSearch] = useState('');
  const [debouncedGuestSearch, setDebouncedGuestSearch] = useState('');
  const [notes, setNotes] = useState('');
  const datesAreValid = Boolean(checkInDate && checkOutDate && checkOutDate > checkInDate);
  const guests = useQuery({ queryKey: ['reservation-guests', debouncedGuestSearch], queryFn: ({ signal }) => listGuests(debouncedGuestSearch, 1, true, 100, signal), enabled: Boolean(selectedRoom) });
  const availability = useQuery({ queryKey: ['availability', checkInDate, checkOutDate], queryFn: () => getAvailability(checkInDate, checkOutDate), enabled: datesAreValid });
  const reservations = useQuery({ queryKey: ['reservations'], queryFn: listReservations });
  const save = useMutation({
    mutationFn: ({ room, guestId: selectedGuestId, checkInDate: start, checkOutDate: end, notes: reservationNotes }: ReservationInput) => createReservation({
      guestId: selectedGuestId,
      checkInDate: start,
      checkOutDate: end,
      roomIds: [room.id],
      paymentAmount: 0,
      paymentStatus: 'Pending',
      status: 'Confirmed',
      notes: reservationNotes,
    }),
    onSuccess: () => {
      setSelectedRoom(null);
      setSelectedGuest(null);
      setGuestSearch('');
      setDebouncedGuestSearch('');
      setNotes('');
      void client.invalidateQueries({ queryKey: ['reservations'] });
      void client.invalidateQueries({ queryKey: ['availability'] });
      toast.success('Reservation confirmed.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not create reservation.'),
  });
  const status = useMutation({
    mutationFn: ({ id, next }: { id: string; next: ReservationStatus }) => setReservationStatus(id, next),
    onSuccess: () => {
      void client.invalidateQueries({ queryKey: ['reservations'] });
      void client.invalidateQueries({ queryKey: ['availability'] });
    },
  });
  const guestOptions = (guests.data?.items ?? []).slice(0, 6).map(guest => ({
    value: guest.id,
    label: guest.name,
    email: guest.email,
    identityDocumentType: guest.identityDocumentType,
    identityDocumentNumber: guest.identityDocumentNumber,
  }));
  const guestSearchIsPending = guestSearch !== debouncedGuestSearch;
  const nights = stayNights(checkInDate, checkOutDate);
  const finalPrice = (selectedRoom?.dailyRate ?? 0) * nights;
  const roomForSelectedDates = availability.data?.flatMap(floor => floor.rooms).find(room => room.id === selectedRoom?.id);
  const selectedRoomIsAvailable = Boolean(roomForSelectedDates?.isAvailable && !availability.isFetching && !availability.error);
  const selectedRoomRequiresCleaning = Boolean(roomForSelectedDates?.requiresCleaning);

  useEffect(() => {
    const timeoutId = window.setTimeout(() => setDebouncedGuestSearch(guestSearch), 300);
    return () => window.clearTimeout(timeoutId);
  }, [guestSearch]);

  useEffect(() => {
    if (!selectedRoom) return undefined;
    return () => {
      void client.cancelQueries({ queryKey: ['reservation-guests'] });
    };
  }, [client, selectedRoom]);

  function openReservation(room: AvailabilityRoom) {
    if (room.housekeepingStatus !== 'Available') return;
    setSelectedRoom(room);
    setSelectedGuest(null);
    setGuestSearch('');
    setDebouncedGuestSearch('');
    setNotes('');
  }

  function closeReservation() {
    if (save.isPending) return;
    setSelectedRoom(null);
    setSelectedGuest(null);
    setGuestSearch('');
    setDebouncedGuestSearch('');
    setNotes('');
  }

  function submitReservation(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!selectedRoom || !selectedGuest || !datesAreValid || !selectedRoomIsAvailable) return;
    save.mutate({ room: selectedRoom, guestId: selectedGuest.value, checkInDate, checkOutDate, notes });
  }

  return <>
    <PageHeader title="Reservations" description="Select an available room, set your stay dates, then choose a guest to confirm the reservation." />
    <div className="grid gap-6 xl:grid-cols-[minmax(0,1fr)_380px]">
      <div className="space-y-6">
        {availability.isLoading && <Card className="p-5"><p className="text-sm text-slate-500">Loading room availability…</p></Card>}
        {availability.error && <Card className="p-5"><p className="text-sm font-medium text-red-600" role="alert">Could not load room availability. Please try again.</p><Button className="mt-3" variant="secondary" buttonSize="sm" onClick={() => void availability.refetch()}>Retry</Button></Card>}
        {availability.data?.length === 0 && <Card className="p-5"><p className="text-sm text-slate-500">No floors are available for the selected dates.</p></Card>}
        {availability.data?.map(floor => <Card key={floor.number} className="p-5">
          <div className="mb-4 flex items-center justify-between">
            <div><h2 className="text-lg font-bold text-slate-950">{floor.name}</h2><p className="text-sm text-slate-500">Select an available room to start a reservation.</p></div>
            <Badge tone="info">{floor.rooms.filter(room => room.isAvailable).length} available</Badge>
          </div>
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
            {floor.rooms.map(room => <button
              type="button"
              key={room.id}
              disabled={room.housekeepingStatus !== 'Available'}
              onClick={() => openReservation(room)}
              aria-label={room.isAvailable ? `Reserve room ${room.roomNumber}` : room.housekeepingStatus === 'Available' ? `Change dates for room ${room.roomNumber}` : `Room ${room.roomNumber} unavailable`}
              className={`rounded-2xl border p-3 text-left transition ${room.isAvailable ? 'border-emerald-200 bg-emerald-50/50 hover:border-emerald-400 hover:shadow-sm' : room.housekeepingStatus === 'Available' ? 'border-amber-200 bg-amber-50/50 hover:border-amber-400 hover:shadow-sm' : 'border-slate-200 bg-slate-100 opacity-60'}`}
            >
              <div className="flex items-center justify-between"><span className="text-lg font-extrabold text-slate-950">{room.roomNumber}</span><span className={`h-2.5 w-2.5 rounded-full ${room.isAvailable ? 'bg-emerald-500' : room.housekeepingStatus === 'Available' ? 'bg-amber-500' : 'bg-slate-400'}`} /></div>
              <p className="mt-3 truncate text-xs font-semibold text-slate-500">{room.roomTypeName}</p>
              <p className="mt-1 text-xs font-bold text-brand-700">{room.dailyRate.toFixed(2)} / night</p>
              <p className="mt-1 text-[11px] text-slate-400">{room.isAvailable ? room.requiresCleaning ? 'Available · cleaning task pending' : 'Available · Select to reserve' : room.housekeepingStatus === 'Available' ? 'Booked for these dates · Select to change dates' : room.housekeepingStatus}</p>
            </button>)}
          </div>
        </Card>)}
      </div>
      <Card className="h-fit p-5">
        <h2 className="text-lg font-bold text-slate-950">Recent reservations</h2>
        {reservations.isLoading && <p className="mt-4 text-sm text-slate-500">Loading reservations…</p>}
        {!reservations.isLoading && reservations.data?.length === 0 && <p className="mt-4 text-sm text-slate-500">No reservations yet.</p>}
        <div className="mt-4 space-y-3">{reservations.data?.slice(0, 6).map(reservation => <div key={reservation.id} className="rounded-2xl border border-slate-200 p-3"><div className="flex items-start justify-between gap-3"><div><p className="font-bold text-slate-900">{reservation.guestName}</p><p className="text-xs text-slate-500">{reservation.checkInDate} → {reservation.checkOutDate} · {reservation.rooms.map(room => room.roomNumber).join(', ')}</p><p className="mt-1 text-xs font-semibold text-slate-700">Total {reservation.totalAmount.toFixed(2)}</p></div><Badge tone={statusTone(reservation.status)}>{reservation.status}</Badge></div>{reservation.status === 'Confirmed' && <Button variant="ghost" buttonSize="sm" className="mt-2" onClick={() => status.mutate({ id: reservation.id, next: 'CheckedIn' })}>Check in</Button>}{reservation.status === 'CheckedIn' && <Button variant="ghost" buttonSize="sm" className="mt-2" onClick={() => status.mutate({ id: reservation.id, next: 'CheckedOut' })}>Check out</Button>}</div>)}</div>
      </Card>
    </div>

    <Modal
      open={Boolean(selectedRoom)}
      title={selectedRoom ? `Reserve room ${selectedRoom.roomNumber}` : 'Reserve room'}
      description={selectedRoom ? `Choose a guest for ${selectedRoom.roomTypeName} on floor ${selectedRoom.floor}.` : undefined}
      onClose={closeReservation}
      closeDisabled={save.isPending}
      size="lg"
      footer={<div className="flex justify-end gap-3"><Button type="button" variant="secondary" onClick={closeReservation} disabled={save.isPending}>Cancel</Button><Button type="submit" form="reservation-form" loading={save.isPending} disabled={!selectedGuest || !datesAreValid || !selectedRoomIsAvailable}>Confirm reservation</Button></div>}
    >
      {selectedRoom && <form id="reservation-form" className="space-y-5" onSubmit={submitReservation}>
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Check-in" htmlFor="reservation-check-in"><Input id="reservation-check-in" type="date" value={checkInDate} onChange={event => setCheckInDate(event.target.value)} /></Field>
              <Field label="Check-out" htmlFor="reservation-check-out"><Input id="reservation-check-out" type="date" value={checkOutDate} onChange={event => setCheckOutDate(event.target.value)} /></Field>
            </div>
            {!datesAreValid && <p className="text-sm font-medium text-red-600" role="alert">Check-out must be after check-in.</p>}
            {datesAreValid && availability.isFetching && <p className="text-sm text-slate-500" role="status">Checking room availability…</p>}
            {datesAreValid && !availability.isFetching && availability.error && <p className="text-sm font-medium text-red-600" role="alert">Could not verify room availability. Try changing the dates or close the dialog and select the room again.</p>}
            {datesAreValid && !availability.isFetching && !availability.error && availability.data && !selectedRoomIsAvailable && <p className="text-sm font-medium text-red-600" role="alert">Room {selectedRoom.roomNumber} is unavailable for these dates. Choose different dates or close the dialog to select another room.</p>}
            {selectedRoomIsAvailable && selectedRoomRequiresCleaning && <p className="rounded-xl border border-amber-200 bg-amber-50 px-3 py-2 text-sm font-medium text-amber-900" role="status">Cleaning is still pending for this room. Confirming the reservation will mark the task urgent and alert the housekeeping team.</p>}
            <div className="rounded-2xl bg-slate-50 p-4">
              <p className="text-xs font-semibold text-slate-500">Stay total</p>
              <p className="mt-1 text-sm font-bold text-brand-700">{finalPrice.toFixed(2)} · {nights} {nights === 1 ? 'night' : 'nights'}</p>
            </div>

            <Field label="Guest" htmlFor="reservation-guest" hint="Search by guest name or passport number, then press Enter to select.">
              <Select<GuestOption, false>
                inputId="reservation-guest"
                inputValue={guestSearch}
                value={selectedGuest}
                options={guestSearchIsPending ? [] : guestOptions}
                isLoading={guestSearchIsPending || guests.isFetching}
                isClearable
                menuPlacement="auto"
                menuPosition="fixed"
                menuPortalTarget={typeof document === 'undefined' ? undefined : document.body}
                maxMenuHeight={264}
                filterOption={() => true}
                styles={guestSelectStyles}
                placeholder="Type a name or passport number…"
                noOptionsMessage={() => guests.error ? 'Guest search failed. Try again.' : 'No matching active guests.'}
                loadingMessage={() => 'Searching guests…'}
                getOptionLabel={option => `${option.label} ${option.identityDocumentType ?? ''} ${option.identityDocumentNumber ?? ''} ${option.email}`}
                getOptionValue={option => option.value}
                formatOptionLabel={option => <div className="min-w-0"><span className="block truncate text-sm font-bold text-slate-900">{option.label}</span><span className="block truncate text-xs text-slate-500">{option.identityDocumentNumber ? `${option.identityDocumentType ?? 'ID'} ${option.identityDocumentNumber} · ` : ''}{option.email}</span></div>}
                onInputChange={(value, action) => {
                  if (action.action === 'input-change') {
                    setGuestSearch(value);
                    setSelectedGuest(null);
                  }
                  return value;
                }}
                onChange={option => {
                  setSelectedGuest(option);
                  setGuestSearch('');
                }}
              />
            </Field>

            <Field label="Reservation notes" htmlFor="reservation-notes"><Input id="reservation-notes" value={notes} onChange={event => setNotes(event.target.value)} placeholder="Arrival notes, preferences…" /></Field>
            {selectedGuest && <p className="rounded-xl bg-brand-50 px-3 py-2 text-sm text-brand-900">Guest selected: <span className="font-bold">{selectedGuest.label}</span></p>}
      </form>}
    </Modal>
  </>;
}
