import { AlertCircle, Info } from 'lucide-react';
import type { ReactNode } from 'react';
import { Button } from './Button';

export function LoadingState({ rows = 5 }: { rows?: number }) {
  return <div className="space-y-3 p-5" role="status" aria-label="Loading">
    {Array.from({ length: rows }, (_, index) => <div key={index} className="h-12 animate-pulse rounded-xl bg-slate-100" />)}
  </div>;
}

export function EmptyState({ title, description, action }: { title: string; description: string; action?: ReactNode }) {
  return <div className="flex min-h-64 flex-col items-center justify-center px-6 py-12 text-center">
    <div className="mb-4 flex h-12 w-12 items-center justify-center rounded-2xl bg-brand-50 text-brand-700"><Info className="h-5 w-5" /></div>
    <h3 className="text-base font-bold text-slate-900">{title}</h3>
    <p className="mt-1 max-w-sm text-sm leading-6 text-slate-500">{description}</p>
    {action && <div className="mt-5">{action}</div>}
  </div>;
}

export function ErrorState({ error, onRetry }: { error: unknown; onRetry?: () => void }) {
  const message = error instanceof Error ? error.message : 'Something went wrong while loading this data.';
  return <div className="flex min-h-48 flex-col items-center justify-center px-6 py-10 text-center" role="alert">
    <div className="mb-3 flex h-11 w-11 items-center justify-center rounded-2xl bg-red-50 text-red-600"><AlertCircle className="h-5 w-5" /></div>
    <h3 className="text-sm font-bold text-slate-900">Unable to load this view</h3>
    <p className="mt-1 max-w-md text-sm text-slate-500">{message}</p>
    {onRetry && <Button className="mt-4" variant="secondary" buttonSize="sm" onClick={onRetry}>Try again</Button>}
  </div>;
}
