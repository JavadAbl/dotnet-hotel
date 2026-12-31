import { AlertCircle, X } from 'lucide-react';
import { useEffect, useId, useRef, type ReactNode } from 'react';
import { Button, IconButton } from './Button';

export type ModalProps = {
  open: boolean;
  title: string;
  description?: string;
  onClose: () => void;
  children?: ReactNode;
  footer?: ReactNode;
  size?: 'sm' | 'md' | 'lg' | 'xl';
  role?: 'dialog' | 'alertdialog';
  headerIcon?: ReactNode;
  closeDisabled?: boolean;
  showCloseButton?: boolean;
  layer?: 'base' | 'raised';
};

export function Modal({ open, title, description, onClose, children, footer, size = 'md', role = 'dialog', headerIcon, closeDisabled = false, showCloseButton = true, layer = 'base' }: ModalProps) {
  const titleId = useId();
  const descriptionId = useId();
  const panelRef = useRef<HTMLElement>(null);
  const closeRef = useRef(onClose);
  const closeDisabledRef = useRef(closeDisabled);
  closeRef.current = onClose;
  closeDisabledRef.current = closeDisabled;

  useEffect(() => {
    if (!open) return undefined;
    const previousOverflow = document.body.style.overflow;
    const previouslyFocused = document.activeElement instanceof HTMLElement ? document.activeElement : null;
    document.body.style.overflow = 'hidden';
    panelRef.current?.focus();

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        if (!closeDisabledRef.current) closeRef.current();
        return;
      }
      if (event.key !== 'Tab') return;

      const focusable = panelRef.current?.querySelectorAll<HTMLElement>(
        'a[href], button:not(:disabled), input:not(:disabled), select:not(:disabled), textarea:not(:disabled), [tabindex]:not([tabindex="-1"])',
      );
      if (!focusable?.length) {
        event.preventDefault();
        panelRef.current?.focus();
        return;
      }

      const first = focusable[0];
      const last = focusable[focusable.length - 1];
      if (event.shiftKey && document.activeElement === first) {
        event.preventDefault();
        last.focus();
      } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault();
        first.focus();
      }
    };

    window.addEventListener('keydown', handleKeyDown);
    return () => {
      document.body.style.overflow = previousOverflow;
      window.removeEventListener('keydown', handleKeyDown);
      if (previouslyFocused?.isConnected) previouslyFocused.focus();
    };
  }, [open]);

  if (!open) return null;

  const sizeClass = {
    sm: 'max-w-md',
    md: 'max-w-lg',
    lg: 'max-w-2xl',
    xl: 'max-w-4xl',
  }[size];
  const layerClass = layer === 'raised' ? 'z-[60]' : 'z-50';

  return <div className={`fixed inset-0 ${layerClass} flex items-center justify-center p-4`} role={role} aria-modal="true" aria-labelledby={titleId} aria-describedby={description ? descriptionId : undefined}>
    <button type="button" className="absolute inset-0 h-full w-full bg-slate-950/40 backdrop-blur-[2px]" aria-label="Close dialog" onClick={onClose} disabled={closeDisabled} />
    <section ref={panelRef} tabIndex={-1} className={`relative flex max-h-[calc(100vh-2rem)] w-full ${sizeClass} flex-col overflow-hidden rounded-3xl bg-white shadow-2xl outline-none`} style={{ maxHeight: 'calc(100dvh - 2rem)' }}>
      <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-6 py-5">
        <div className="flex min-w-0 items-start gap-4">
          {headerIcon}
          <div className="min-w-0"><h2 id={titleId} className="text-xl font-bold text-slate-950">{title}</h2>{description && <p id={descriptionId} className="mt-1 text-sm leading-6 text-slate-500">{description}</p>}</div>
        </div>
        {showCloseButton && <IconButton label="Close" disabled={closeDisabled} onClick={onClose}><X className="h-5 w-5" /></IconButton>}
      </div>
      {children != null && <div className="min-h-0 flex-1 overflow-y-auto px-6 py-5">{children}</div>}
      {footer && <div className="border-t border-slate-100 bg-slate-50/80 px-6 py-4">{footer}</div>}
    </section>
  </div>;
}

export type ConfirmationModalProps = {
  open: boolean;
  title: string;
  description: string;
  confirmLabel?: string;
  cancelLabel?: string;
  loading?: boolean;
  confirmVariant?: 'primary' | 'danger';
  onCancel: () => void;
  onConfirm: () => void;
};

export function ConfirmationModal({ open, title, description, confirmLabel = 'Confirm', cancelLabel = 'Cancel', loading = false, confirmVariant = 'primary', onCancel, onConfirm }: ConfirmationModalProps) {
  return <Modal
    open={open}
    title={title}
    description={description}
    onClose={onCancel}
    closeDisabled={loading}
    role="alertdialog"
    size="sm"
    layer="raised"
    headerIcon={<div className={`flex h-11 w-11 shrink-0 items-center justify-center rounded-2xl ${confirmVariant === 'danger' ? 'bg-red-50 text-red-600' : 'bg-brand-50 text-brand-700'}`}><AlertCircle className="h-5 w-5" /></div>}
    footer={<div className="flex justify-end gap-3"><Button variant="secondary" onClick={onCancel} disabled={loading}>{cancelLabel}</Button><Button variant={confirmVariant} loading={loading} onClick={onConfirm}>{confirmLabel}</Button></div>}
  />;
}

export function Drawer({ open, title, description, onClose, children, footer }: { open: boolean; title: string; description?: string; onClose: () => void; children: ReactNode; footer?: ReactNode }) {
  useEffect(() => {
    if (!open) return undefined;
    const previous = document.body.style.overflow;
    document.body.style.overflow = 'hidden';
    return () => { document.body.style.overflow = previous; };
  }, [open]);
  if (!open) return null;
  return <div className="fixed inset-0 z-50" role="dialog" aria-modal="true" aria-label={title}>
    <button className="absolute inset-0 h-full w-full cursor-default bg-slate-950/35 backdrop-blur-[2px]" aria-label="Close dialog" onClick={onClose} />
    <aside className="absolute inset-y-0 right-0 flex w-full max-w-xl flex-col bg-white shadow-2xl">
      <div className="flex items-start justify-between border-b border-slate-100 px-6 py-5">
        <div><h2 className="text-xl font-bold text-slate-950">{title}</h2>{description && <p className="mt-1 text-sm leading-6 text-slate-500">{description}</p>}</div>
        <IconButton label="Close" onClick={onClose}><X className="h-5 w-5" /></IconButton>
      </div>
      <div className="min-h-0 flex-1 overflow-y-auto px-6 py-6">{children}</div>
      {footer && <div className="border-t border-slate-100 bg-slate-50/80 px-6 py-4">{footer}</div>}
    </aside>
  </div>;
}
