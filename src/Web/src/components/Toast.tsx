import { AlertCircle, Check, X } from 'lucide-react';
import { useState, type ReactNode } from 'react';
import { cn } from './cn';
import { ToastContext } from './ToastContext';

type Toast = { id: number; message: string; tone: 'success' | 'error' };
export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([]);
  function push(message: string, tone: Toast['tone']) {
    const id = Date.now() + Math.random();
    setToasts(current => [...current, { id, message, tone }]);
    window.setTimeout(() => setToasts(current => current.filter(item => item.id !== id)), 4200);
  }
  return <ToastContext.Provider value={{ success: message => push(message, 'success'), error: message => push(message, 'error') }}>
    {children}
    <div className="fixed right-4 top-4 z-[70] flex w-[min(24rem,calc(100vw-2rem))] flex-col gap-3" aria-live="polite">
      {toasts.map(toast => <div key={toast.id} className={cn('flex items-start gap-3 rounded-2xl border bg-white p-4 shadow-xl', toast.tone === 'success' ? 'border-emerald-100' : 'border-red-100')}>
        <div className={cn('mt-0.5 flex h-6 w-6 shrink-0 items-center justify-center rounded-full', toast.tone === 'success' ? 'bg-emerald-50 text-emerald-600' : 'bg-red-50 text-red-600')}>
          {toast.tone === 'success' ? <Check className="h-4 w-4" /> : <AlertCircle className="h-4 w-4" />}
        </div>
        <p className="flex-1 text-sm font-medium leading-6 text-slate-700">{toast.message}</p>
        <button className="text-slate-400 hover:text-slate-600" aria-label="Dismiss notification" onClick={() => setToasts(current => current.filter(item => item.id !== toast.id))}><X className="h-4 w-4" /></button>
      </div>)}
    </div>
  </ToastContext.Provider>;
}
