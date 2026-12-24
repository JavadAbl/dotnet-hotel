import type { ReactNode } from 'react';
import { Card } from './Card';

export function PageHeader({ eyebrow = 'Operations', title, description, action, meta }: { eyebrow?: string; title: string; description: string; action?: ReactNode; meta?: ReactNode }) {
  return <div className="mb-7 flex flex-col gap-5 sm:flex-row sm:items-end sm:justify-between">
    <div>
      <p className="mb-2 text-xs font-bold uppercase tracking-[0.18em] text-brand-700">{eyebrow}</p>
      <h1 className="text-3xl font-bold tracking-tight text-slate-950 sm:text-4xl">{title}</h1>
      <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-500">{description}</p>
    </div>
    <div className="flex items-center gap-3">{meta}{action}</div>
  </div>;
}

export function Toolbar({ children }: { children: ReactNode }) {
  return <Card className="mb-5 p-3 sm:p-4"><div className="flex flex-col gap-3 lg:flex-row lg:items-center">{children}</div></Card>;
}
