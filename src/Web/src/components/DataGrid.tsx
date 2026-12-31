import { LoaderCircle, MoreHorizontal } from 'lucide-react';
import { useEffect, useId, useRef, useState, type KeyboardEvent, type Key, type ReactNode } from 'react';
import { createPortal } from 'react-dom';
import { Button, IconButton } from './Button';
import { cn } from './cn';

export type DataGridColumn<Row> = {
  id: string;
  header: ReactNode;
  render: (row: Row) => ReactNode;
  headerClassName?: string;
  className?: string;
};

export type DataGridAction<Row> = {
  id: string;
  label: string;
  onSelect: (row: Row) => void;
  icon?: ReactNode;
  variant?: 'primary' | 'secondary' | 'ghost' | 'danger';
  className?: string;
  destructive?: boolean;
  disabled?: boolean;
  loading?: boolean;
};

export type DataGridActions<Row> = {
  mode: 'buttons' | 'menu';
  label?: string;
  headerClassName?: string;
  cellClassName?: string;
  getActions: (row: Row) => readonly DataGridAction<Row>[];
};

export type DataGridProps<Row> = {
  rows: readonly Row[];
  columns: readonly DataGridColumn<Row>[];
  getRowKey: (row: Row) => Key;
  caption?: string;
  containerClassName?: string;
  tableClassName?: string;
  headerClassName?: string;
  headerCellClassName?: string;
  cellClassName?: string;
  rowClassName?: (row: Row) => string;
  actions?: DataGridActions<Row>;
};

function ActionMenu<Row>({ row, actions, label }: { row: Row; actions: readonly DataGridAction<Row>[]; label: string }) {
  const menuId = useId();
  const triggerRef = useRef<HTMLButtonElement>(null);
  const menuRef = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [position, setPosition] = useState<{ top: number; left: number } | null>(null);

  useEffect(() => {
    if (!open) return undefined;
    const updatePosition = () => {
      const trigger = triggerRef.current;
      const menu = menuRef.current;
      if (!trigger || !menu) return;
      const triggerRect = trigger.getBoundingClientRect();
      const menuRect = menu.getBoundingClientRect();
      const left = Math.max(8, Math.min(triggerRect.right - menuRect.width, window.innerWidth - menuRect.width - 8));
      const below = triggerRect.bottom + menuRect.height + 8 <= window.innerHeight;
      const top = below ? triggerRect.bottom + 6 : Math.max(8, triggerRect.top - menuRect.height - 6);
      setPosition({ top, left });
    };
    const closeOnOutsidePress = (event: PointerEvent) => {
      const target = event.target;
      if (target instanceof Node && !triggerRef.current?.contains(target) && !menuRef.current?.contains(target)) setOpen(false);
    };
    const closeOnViewportChange = () => setOpen(false);
    updatePosition();
    menuRef.current?.querySelector<HTMLElement>('[role="menuitem"]')?.focus();
    document.addEventListener('pointerdown', closeOnOutsidePress);
    window.addEventListener('resize', closeOnViewportChange);
    window.addEventListener('scroll', closeOnViewportChange, true);
    return () => {
      document.removeEventListener('pointerdown', closeOnOutsidePress);
      window.removeEventListener('resize', closeOnViewportChange);
      window.removeEventListener('scroll', closeOnViewportChange, true);
    };
  }, [open]);

  function handleMenuKeyDown(event: KeyboardEvent<HTMLDivElement>) {
    if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      setOpen(false);
      triggerRef.current?.focus();
      return;
    }
    if (event.key === 'Tab') {
      window.setTimeout(() => setOpen(false), 0);
      return;
    }
    if (!['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(event.key)) return;
    const items = Array.from(menuRef.current?.querySelectorAll<HTMLElement>('[role="menuitem"]') ?? []);
    if (!items.length) return;
    event.preventDefault();
    const currentIndex = items.indexOf(document.activeElement as HTMLElement);
    const nextIndex = event.key === 'Home' ? 0
      : event.key === 'End' ? items.length - 1
        : event.key === 'ArrowDown' ? (currentIndex + 1) % items.length
          : (currentIndex - 1 + items.length) % items.length;
    items[nextIndex].focus();
  }

  if (!actions.length) return <span className="text-xs text-slate-400">—</span>;

  return <>
    <IconButton
      ref={triggerRef}
      type="button"
      label={`${label} menu`}
      aria-haspopup="menu"
      aria-expanded={open}
      aria-controls={menuId}
      onClick={() => {
        setPosition(null);
        setOpen(current => !current);
      }}
    ><MoreHorizontal className="h-5 w-5" /></IconButton>
    {open && createPortal(<div
      id={menuId}
      ref={menuRef}
      role="menu"
      aria-label={label}
      onKeyDown={handleMenuKeyDown}
      className="fixed z-[100] max-h-[calc(100vh-1rem)] min-w-44 overflow-y-auto rounded-xl border border-slate-200 bg-white p-1.5 shadow-xl"
      style={position ? { top: position.top, left: position.left } : { top: 0, left: 0, visibility: 'hidden' }}
    >{actions.map(action => <button
      key={action.id}
      type="button"
      role="menuitem"
      disabled={action.disabled || action.loading}
      onClick={() => {
        setOpen(false);
        action.onSelect(row);
        window.requestAnimationFrame(() => triggerRef.current?.focus());
      }}
      className={cn(
        'flex w-full items-center gap-2 rounded-lg px-3 py-2 text-left text-sm font-semibold transition disabled:cursor-not-allowed disabled:opacity-50',
        action.destructive ? 'text-red-700 hover:bg-red-50' : 'text-slate-700 hover:bg-slate-50',
        action.className,
      )}
    >{action.loading ? <LoaderCircle className="h-4 w-4 shrink-0 animate-spin" aria-hidden="true" /> : action.icon && <span className="flex h-4 w-4 shrink-0 items-center justify-center">{action.icon}</span>}{action.label}</button>)}</div>, document.body)}
  </>;
}

export function DataGrid<Row>({
  rows,
  columns,
  getRowKey,
  caption,
  containerClassName,
  tableClassName,
  headerClassName,
  headerCellClassName,
  cellClassName,
  rowClassName,
  actions,
}: DataGridProps<Row>) {
  return <div className={cn('overflow-x-auto', containerClassName)}>
    <table className={cn('w-full text-left', tableClassName)}>
      {caption && <caption className="sr-only">{caption}</caption>}
      <thead className={cn('bg-slate-50/80 text-[11px] font-bold uppercase tracking-[0.12em] text-slate-500', headerClassName)}>
        <tr>{columns.map(column => <th key={column.id} scope="col" className={cn('px-5 py-4', headerCellClassName, column.headerClassName)}>{column.header}</th>)}{actions && <th scope="col" className={cn('px-5 py-4 text-right', actions.headerClassName)}>{actions.label ?? 'Actions'}</th>}</tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {rows.map(row => <tr key={getRowKey(row)} className={cn('transition hover:bg-slate-50/70', rowClassName?.(row))}>
          {columns.map(column => <td key={column.id} className={cn('px-5 py-4 align-middle text-sm text-slate-600', cellClassName, column.className)}>{column.render(row)}</td>)}
          {actions && <td className={cn('px-5 py-4 align-middle text-right', actions.cellClassName)}>{actions.mode === 'menu' ? <ActionMenu row={row} actions={actions.getActions(row)} label={actions.label ?? 'Actions'} /> : <div className="flex items-center justify-end gap-1">{actions.getActions(row).map(action => <Button key={action.id} type="button" variant={action.variant ?? (action.destructive ? 'danger' : 'ghost')} buttonSize="sm" className={action.className} disabled={action.disabled} loading={action.loading} onClick={() => action.onSelect(row)}>{action.icon}{action.label}</Button>)}</div>}</td>}
        </tr>)}
      </tbody>
    </table>
  </div>;
}
