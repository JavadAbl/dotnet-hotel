import { useEffect, useState, type FormEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Bell, BellOff, ClipboardCheck, Plus, RotateCcw, Sparkles } from 'lucide-react';
import { Badge } from '../../components/Badge';
import { Button } from '../../components/Button';
import { Card } from '../../components/Card';
import { Field, Select, Textarea } from '../../components/FormControls';
import { Modal } from '../../components/Overlay';
import { PageHeader } from '../../components/PageHeader';
import { useToast } from '../../components/ToastContext';
import { listRooms } from '../management/managementApi';
import { useAuth } from '../auth/AuthContext';
import {
  assignHousekeepingTask,
  createHousekeepingTask,
  getPushPublicKey,
  listHousekeepingCleaners,
  listHousekeepingTasks,
  reopenHousekeepingTask,
  setHousekeepingTaskStatus,
  type HousekeepingTask,
  type HousekeepingTaskStatus,
} from './housekeepingApi';
import { disablePushNotifications, enablePushNotifications, hasPushSubscription } from './pushNotifications';

type PushState = 'checking' | 'enabled' | 'disabled' | 'unconfigured' | 'unsupported' | 'error';

const statusLabels: Record<HousekeepingTaskStatus, string> = {
  Pending: 'Pending',
  InProgress: 'In progress',
  Done: 'Done',
};

function statusTone(status: HousekeepingTaskStatus) {
  if (status === 'Done') return 'success' as const;
  if (status === 'InProgress') return 'info' as const;
  return 'warning' as const;
}

export function HousekeepingPage() {
  const client = useQueryClient();
  const toast = useToast();
  const { user } = useAuth();
  const isManager = user?.roles.includes('Admin') === true || user?.employeeTypes.includes('Reception') === true;
  const [createOpen, setCreateOpen] = useState(false);
  const [description, setDescription] = useState('');
  const [roomId, setRoomId] = useState('');
  const [assignedEmployeeId, setAssignedEmployeeId] = useState('');
  const [assignTarget, setAssignTarget] = useState<HousekeepingTask | null>(null);
  const [assignEmployeeId, setAssignEmployeeId] = useState('');
  const [pushState, setPushState] = useState<PushState>('checking');

  const tasks = useQuery({ queryKey: ['housekeeping-tasks'], queryFn: ({ signal }) => listHousekeepingTasks(signal) });
  const cleaners = useQuery({ queryKey: ['housekeeping-cleaners'], queryFn: ({ signal }) => listHousekeepingCleaners(signal), enabled: isManager });
  const rooms = useQuery({ queryKey: ['housekeeping-rooms'], queryFn: () => listRooms('', undefined, undefined, 1, true).then(result => result.items), enabled: isManager });

  useEffect(() => {
    let active = true;
    if (!('serviceWorker' in navigator) || !('PushManager' in window) || !('Notification' in window)) {
      setPushState('unsupported');
      return undefined;
    }

    Promise.all([getPushPublicKey(), hasPushSubscription()])
      .then(([config, subscribed]) => {
        if (!active) return;
        setPushState(!config.publicKey ? 'unconfigured' : subscribed ? 'enabled' : 'disabled');
      })
      .catch(() => active && setPushState('error'));
    return () => { active = false; };
  }, []);

  const statusMutation = useMutation({
    mutationFn: ({ taskId, status }: { taskId: string; status: HousekeepingTaskStatus }) => setHousekeepingTaskStatus(taskId, status),
    onSuccess: updated => {
      void client.invalidateQueries({ queryKey: ['housekeeping-tasks'] });
      toast.success(updated.status === 'Done' ? 'Task marked done.' : 'Task moved in progress.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not update the task.'),
  });
  const createMutation = useMutation({
    mutationFn: () => createHousekeepingTask({ description, roomId: roomId || null, assignedEmployeeId: assignedEmployeeId || null }),
    onSuccess: () => {
      setCreateOpen(false);
      setDescription('');
      setRoomId('');
      setAssignedEmployeeId('');
      void client.invalidateQueries({ queryKey: ['housekeeping-tasks'] });
      toast.success('Custom task created.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not create the task.'),
  });
  const assignmentMutation = useMutation({
    mutationFn: () => assignHousekeepingTask(assignTarget!.id, assignEmployeeId),
    onSuccess: () => {
      setAssignTarget(null);
      setAssignEmployeeId('');
      void client.invalidateQueries({ queryKey: ['housekeeping-tasks'] });
      toast.success('Cleaner assigned.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not assign the task.'),
  });
  const reopenMutation = useMutation({
    mutationFn: (taskId: string) => reopenHousekeepingTask(taskId),
    onSuccess: () => {
      void client.invalidateQueries({ queryKey: ['housekeeping-tasks'] });
      toast.success('Task reopened.');
    },
    onError: error => toast.error(error instanceof Error ? error.message : 'Could not reopen the task.'),
  });

  async function togglePush() {
    setPushState('checking');
    try {
      if (pushState === 'enabled') {
        await disablePushNotifications();
        setPushState('disabled');
        toast.success('Push alerts disabled for this device.');
      } else {
        await enablePushNotifications();
        setPushState('enabled');
        toast.success('Urgent task alerts are enabled.');
      }
    } catch (error) {
      setPushState('error');
      toast.error(error instanceof Error ? error.message : 'Could not update push alerts.');
    }
  }

  function submitCustomTask(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (description.trim()) createMutation.mutate();
  }

  function openAssignment(task: HousekeepingTask) {
    setAssignTarget(task);
    setAssignEmployeeId('');
  }

  const cleanerOptions = cleaners.data ?? [];
  const roomOptions = rooms.data ?? [];

  return <>
    <PageHeader
      title="Housekeeping"
      description={isManager ? 'Assign room cleaning and custom work to the housekeeping team.' : 'Your incoming room cleaning and service tasks.'}
      action={isManager ? <Button onClick={() => setCreateOpen(true)}><Plus className="h-4 w-4" /> Add task</Button> : undefined}
    />

    <Card className="mb-5 flex flex-col gap-3 p-4 sm:flex-row sm:items-center sm:justify-between sm:p-5">
      <div className="flex items-start gap-3">
        <span className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-brand-50 text-brand-700"><Bell className="h-5 w-5" /></span>
        <div>
          <p className="text-sm font-bold text-slate-900">Urgent task alerts</p>
          <p className="mt-1 text-xs leading-5 text-slate-500">Receive a device notification when an uncleaned room is reserved.</p>
        </div>
      </div>
      {pushState === 'enabled' && <Button variant="secondary" buttonSize="sm" onClick={() => void togglePush()}><BellOff className="h-4 w-4" /> Disable on this device</Button>}
      {pushState === 'disabled' && <Button variant="secondary" buttonSize="sm" onClick={() => void togglePush()}><Bell className="h-4 w-4" /> Enable alerts</Button>}
      {pushState === 'unconfigured' && <span className="text-xs font-semibold text-slate-500">Push alerts need server configuration.</span>}
      {pushState === 'unsupported' && <span className="text-xs font-semibold text-slate-500">This browser does not support push alerts.</span>}
      {pushState === 'error' && <span className="text-xs font-semibold text-red-600">Could not load alert settings. Refresh to try again.</span>}
      {pushState === 'checking' && <span className="text-xs text-slate-400">Checking alert settings…</span>}
    </Card>

    {tasks.isLoading && <Card className="p-6"><p className="text-sm text-slate-500">Loading tasks…</p></Card>}
    {tasks.error && <Card className="p-6"><p className="text-sm font-medium text-red-600" role="alert">Could not load housekeeping tasks.</p><Button variant="secondary" buttonSize="sm" className="mt-3" onClick={() => void tasks.refetch()}>Retry</Button></Card>}
    {!tasks.isLoading && !tasks.error && tasks.data?.length === 0 && <Card className="flex flex-col items-center px-6 py-12 text-center"><span className="flex h-14 w-14 items-center justify-center rounded-2xl bg-brand-50 text-brand-700"><ClipboardCheck className="h-7 w-7" /></span><h2 className="mt-4 text-lg font-bold text-slate-900">No tasks yet</h2><p className="mt-1 max-w-sm text-sm text-slate-500">Checkout cleaning tasks and custom work will appear here.</p></Card>}

    <div className="grid gap-4 md:grid-cols-2 2xl:grid-cols-3">
      {tasks.data?.map(task => <Card key={task.id} className={`p-4 sm:p-5 ${task.isUrgent ? 'border-red-200 ring-1 ring-red-100' : ''}`}>
        <div className="flex items-start justify-between gap-3">
          <div className="min-w-0">
            <div className="flex flex-wrap items-center gap-2">
              <h2 className="text-lg font-extrabold text-slate-950">{task.roomNumber ? `Room ${task.roomNumber}` : 'General task'}</h2>
              {task.isUrgent && <Badge tone="danger"><Sparkles className="mr-1 h-3 w-3" /> Urgent</Badge>}
            </div>
            <p className="mt-1 text-xs font-semibold text-slate-500">{task.type === 'CheckoutCleaning' ? 'Checkout cleaning' : 'Custom task'}</p>
          </div>
          <Badge tone={statusTone(task.status)}>{statusLabels[task.status]}</Badge>
        </div>
        <p className="mt-4 whitespace-pre-wrap text-sm leading-6 text-slate-700">{task.description}</p>
        <p className="mt-4 text-xs text-slate-500">{task.assignedEmployeeName ? `Assigned to ${task.assignedEmployeeName}` : 'Unassigned · needs a cleaner'}</p>
        <div className="mt-4 flex flex-wrap gap-2">
          {task.status !== 'Done' && <>
            {task.status !== 'InProgress' && <Button variant="secondary" buttonSize="sm" onClick={() => statusMutation.mutate({ taskId: task.id, status: 'InProgress' })} loading={statusMutation.isPending}>Start task</Button>}
            <Button buttonSize="sm" onClick={() => statusMutation.mutate({ taskId: task.id, status: 'Done' })} loading={statusMutation.isPending}>Mark done</Button>
          </>}
          {isManager && !task.assignedEmployeeId && <Button variant="secondary" buttonSize="sm" onClick={() => openAssignment(task)}>Assign cleaner</Button>}
          {isManager && task.status === 'Done' && <Button variant="secondary" buttonSize="sm" onClick={() => reopenMutation.mutate(task.id)} loading={reopenMutation.isPending}><RotateCcw className="h-3.5 w-3.5" /> Reopen</Button>}
        </div>
      </Card>)}
    </div>

    <Modal
      open={createOpen}
      title="Create custom task"
      description="Describe the work. Leave the cleaner blank to use round-robin assignment."
      onClose={() => !createMutation.isPending && setCreateOpen(false)}
      closeDisabled={createMutation.isPending}
      size="md"
      footer={<div className="flex justify-end gap-3"><Button type="button" variant="secondary" onClick={() => setCreateOpen(false)} disabled={createMutation.isPending}>Cancel</Button><Button type="submit" form="housekeeping-task-form" loading={createMutation.isPending} disabled={!description.trim()}>Create task</Button></div>}
    >
      <form id="housekeeping-task-form" className="space-y-4" onSubmit={submitCustomTask}>
        <Field label="Description" htmlFor="housekeeping-task-description"><Textarea id="housekeeping-task-description" rows={4} value={description} onChange={event => setDescription(event.target.value)} placeholder="Describe what needs to be done…" /></Field>
        <Field label="Room" htmlFor="housekeeping-task-room" hint="Optional. Leave empty for general work.">
          <Select id="housekeeping-task-room" value={roomId} onChange={event => setRoomId(event.target.value)}>
            <option value="">General task · no room</option>
            {roomOptions.map(room => <option key={room.id} value={room.id}>Room {room.roomNumber} · floor {room.floor}</option>)}
          </Select>
        </Field>
        <Field label="Cleaner" htmlFor="housekeeping-task-cleaner" hint="Leave empty to assign round-robin; if no cleaner is eligible, the task stays unassigned.">
          <Select id="housekeeping-task-cleaner" value={assignedEmployeeId} onChange={event => setAssignedEmployeeId(event.target.value)}>
            <option value="">Round-robin assignment</option>
            {cleanerOptions.map(cleaner => <option key={cleaner.id} value={cleaner.id}>{cleaner.name}</option>)}
          </Select>
        </Field>
      </form>
    </Modal>

    <Modal
      open={Boolean(assignTarget)}
      title="Assign cleaner"
      description={assignTarget ? `${assignTarget.roomNumber ? `Room ${assignTarget.roomNumber}` : 'General task'} · ${assignTarget.description}` : undefined}
      onClose={() => !assignmentMutation.isPending && setAssignTarget(null)}
      closeDisabled={assignmentMutation.isPending}
      size="sm"
      footer={<div className="flex justify-end gap-3"><Button type="button" variant="secondary" onClick={() => setAssignTarget(null)} disabled={assignmentMutation.isPending}>Cancel</Button><Button type="button" onClick={() => assignmentMutation.mutate()} loading={assignmentMutation.isPending} disabled={!assignEmployeeId}>Assign</Button></div>}
    >
      <Field label="Cleaner" htmlFor="housekeeping-assign-cleaner"><Select id="housekeeping-assign-cleaner" value={assignEmployeeId} onChange={event => setAssignEmployeeId(event.target.value)}>
        <option value="">Choose a cleaner…</option>
        {cleanerOptions.map(cleaner => <option key={cleaner.id} value={cleaner.id}>{cleaner.name}</option>)}
      </Select></Field>
    </Modal>
  </>;
}
