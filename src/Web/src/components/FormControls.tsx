import { Check, ChevronDown } from 'lucide-react';
import type { InputHTMLAttributes, ReactNode, SelectHTMLAttributes, TextareaHTMLAttributes } from 'react';
import { cn } from './cn';

export function Input({ className, ...props }: InputHTMLAttributes<HTMLInputElement>) {
  return <input className={cn('field-control', className)} {...props} />;
}

export function Textarea({ className, ...props }: TextareaHTMLAttributes<HTMLTextAreaElement>) {
  return <textarea className={cn('field-control', 'field-control-textarea', className)} {...props} />;
}

export function Select({ className, children, multiple, ...props }: SelectHTMLAttributes<HTMLSelectElement>) {
  const selectClassName = cn('field-control', multiple ? 'field-control-multiple' : 'field-control-select', className);

  if (multiple) {
    return <select className={selectClassName} multiple={multiple} {...props}>{children}</select>;
  }

  return <div className={cn('relative', className)}>
    <select className={selectClassName} {...props}>{children}</select>
    <ChevronDown aria-hidden="true" className="pointer-events-none absolute right-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
  </div>;
}

export function Field({ label, htmlFor, hint, error, children, className }: { label: string; htmlFor?: string; hint?: string; error?: string; children: ReactNode; className?: string }) {
  return <label className={cn('block space-y-1.5', className)} htmlFor={htmlFor}>
    <span className="block text-sm font-bold tracking-tight text-slate-700">{label}</span>
    {children}
    {hint && !error && <span className="block text-xs leading-5 text-slate-500">{hint}</span>}
    {error && <span className="block text-xs font-semibold leading-5 text-red-600">{error}</span>}
  </label>;
}

export function CheckboxField({ label, checked, onChange, name, disabled }: { label: string; checked: boolean; onChange: (checked: boolean) => void; name?: string; disabled?: boolean }) {
  return <label className={cn(
    'group flex min-h-12 cursor-pointer items-center gap-3 rounded-2xl border border-slate-200 bg-white px-3.5 text-sm font-semibold text-slate-700 shadow-sm transition',
    'hover:border-brand-300 hover:bg-brand-50/40',
    'has-[:checked]:border-brand-300 has-[:checked]:bg-brand-50/70',
    'has-[:disabled]:cursor-not-allowed has-[:disabled]:opacity-60',
  )}>
    <span className="relative flex h-5 w-5 shrink-0 items-center justify-center">
      <input
        className="peer sr-only"
        type="checkbox"
        name={name}
        checked={checked}
        disabled={disabled}
        onChange={event => onChange(event.target.checked)}
      />
      <span aria-hidden="true" className="flex h-5 w-5 items-center justify-center rounded-md border border-slate-300 bg-white text-transparent transition peer-checked:border-brand-600 peer-checked:bg-brand-600 peer-checked:text-white peer-focus-visible:ring-4 peer-focus-visible:ring-brand-500/20">
        <Check className="h-3.5 w-3.5" strokeWidth={3} />
      </span>
    </span>
    <span>{label}</span>
  </label>;
}
