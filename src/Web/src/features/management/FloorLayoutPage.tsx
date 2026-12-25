import { useEffect, useRef, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Badge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { Field, Input } from '../../components/FormControls';
import { PageHeader } from '../../components/PageHeader';
import { useToast } from '../../components/ToastContext';
import { generateFloorLayout, getFloorLayout } from './managementApi';

type FloorConfig = { number: number; roomCount: number };

export function FloorLayoutPage() {
  const client = useQueryClient();
  const toast = useToast();
  const layout = useQuery({ queryKey: ['floor-layout'], queryFn: getFloorLayout });
  const initialized = useRef(false);
  const [floorConfigs, setFloorConfigs] = useState<FloorConfig[]>([{ number: 1, roomCount: 4 }]);
  const generate = useMutation({
    mutationFn: () => {
      const numbers = floorConfigs.map(item => item.number);
      if (numbers.some(number => number < 1) || new Set(numbers).size !== numbers.length) throw new Error('Floor numbers must be positive and unique.');
      return generateFloorLayout({ floors: floorConfigs.map(item => ({ number: item.number, roomCount: item.roomCount })) });
    },
    onSuccess: data => { client.setQueryData(['floor-layout'], data); toast.success('Floor layout updated. Rooms were generated automatically.'); },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not generate layout.'),
  });

  useEffect(() => {
    if (!initialized.current && layout.data && layout.data.length > 0) {
      setFloorConfigs(layout.data.map(floor => ({ number: floor.number, roomCount: floor.rooms.length })));
      initialized.current = true;
    }
  }, [layout.data]);

  function changeFloorCount(value: number) {
    const count = Math.max(1, Math.min(50, value || 1));
    setFloorConfigs(current => Array.from({ length: count }, (_, index) => current[index] ?? { number: index + 1, roomCount: 0 }));
  }

  return <>
    <PageHeader title="Floor setup" description="Set the floors and the number of rooms on each floor. Room records are created here and maintained from the Rooms workspace." action={<Button onClick={() => generate.mutate()} loading={generate.isPending}>Generate rooms</Button>} />
    <div className="grid gap-6 xl:grid-cols-[minmax(0,1fr)_360px]">
      <Card className="p-5">
        <Field label="Number of floors" htmlFor="floor-count"><Input id="floor-count" type="number" min="1" max="50" value={floorConfigs.length} onChange={event => changeFloorCount(Number(event.target.value))} /></Field>
        <p className="mt-3 text-sm text-slate-500">Room numbers follow the floor prefix, for example floor 1 creates 101, 102, and floor 2 creates 201, 202.</p>
        <div className="mt-6 space-y-3">{floorConfigs.map((floor, index) => <div key={index} className="grid gap-3 rounded-2xl border border-slate-200 bg-slate-50 p-4 sm:grid-cols-[1fr_1fr_auto] sm:items-end">
          <Field label="Floor number" htmlFor={`floor-number-${index}`}><Input id={`floor-number-${index}`} type="number" min="1" value={floor.number} onChange={event => setFloorConfigs(current => current.map((item, itemIndex) => itemIndex === index ? { ...item, number: Number(event.target.value) } : item))} /></Field>
          <Field label="Rooms on this floor" htmlFor={`room-count-${index}`}><Input id={`room-count-${index}`} type="number" min="0" value={floor.roomCount} onChange={event => setFloorConfigs(current => current.map((item, itemIndex) => itemIndex === index ? { ...item, roomCount: Math.max(0, Number(event.target.value)) } : item))} /></Field>
          <Badge tone="info">{layout.data?.find(item => item.number === floor.number)?.rooms.length ?? 0} created</Badge>
        </div>)}</div>
      </Card>
      <Card className="h-fit p-5"><h2 className="text-lg font-bold text-slate-950">How it works</h2><div className="mt-4 space-y-4 text-sm leading-6 text-slate-600"><p>Generating the layout creates any missing rooms and keeps existing room records intact.</p><p>Room type, housekeeping status, active state, and manual room number edits belong in the Rooms page.</p><p>Use the graphical view there to see every floor and open a room for editing.</p></div></Card>
    </div>
    {layout.data && layout.data.length > 0 && <Card className="mt-6 p-5"><div className="flex items-center justify-between"><div><h2 className="text-lg font-bold text-slate-950">Current layout</h2><p className="mt-1 text-sm text-slate-500">{layout.data.reduce((total, floor) => total + floor.rooms.length, 0)} rooms across {layout.data.length} floors.</p></div><Badge tone="success">Ready</Badge></div><div className="mt-4 flex flex-wrap gap-2">{layout.data.map(floor => <span key={floor.id} className="rounded-xl bg-slate-100 px-3 py-2 text-sm font-bold text-slate-700">Floor {floor.number}: {floor.rooms.length} rooms</span>)}</div></Card>}
  </>;
}
