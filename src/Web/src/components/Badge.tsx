import type { ReactNode } from 'react';
import { cn } from './cn';

export function Badge({ children, tone = 'neutral' }: { children: ReactNode; tone?: 'success' | 'warning' | 'danger' | 'info' | 'neutral' }) {
  const tones = {
    success: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20',
    warning: 'bg-amber-50 text-amber-700 ring-amber-600/20',
    danger: 'bg-red-50 text-red-700 ring-red-600/20',
    info: 'bg-blue-50 text-blue-700 ring-blue-600/20',
    neutral: 'bg-slate-100 text-slate-600 ring-slate-500/10',
  };
  return <span className={cn('inline-flex items-center rounded-full px-2.5 py-1 text-xs font-bold ring-1 ring-inset', tones[tone])}>{children}</span>;
}

export function StatusBadge({ active, label = active ? 'Active' : 'Inactive' }: { active: boolean; label?: string }) {
  return <Badge tone={active ? 'success' : 'neutral'}><span className={cn('mr-1.5 h-1.5 w-1.5 rounded-full', active ? 'bg-emerald-500' : 'bg-slate-400')} />{label}</Badge>;
}
