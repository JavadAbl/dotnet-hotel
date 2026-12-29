import { Building2, Eye, EyeOff, LoaderCircle, LockKeyhole, Mail, ShieldCheck } from 'lucide-react';
import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from './AuthContext';
import { Button } from '../../components/Button';
import { Input } from '../../components/FormControls';

export function LoginPage() {
  const navigate = useNavigate();
  const { signIn } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const signedInUser = await signIn(email, password);
      navigate(signedInUser.employeeTypes.includes('Reception') ? '/reception' : '/guests');
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : 'Unable to sign in. Check your details and try again.');
    } finally {
      setSubmitting(false);
    }
  }

  return <main className="min-h-screen bg-slate-950 lg:grid lg:grid-cols-[1.05fr_0.95fr]">
    <section className="relative hidden overflow-hidden px-10 py-12 text-white lg:flex lg:flex-col lg:justify-between xl:px-16">
      <div className="absolute -left-32 -top-32 h-96 w-96 rounded-full bg-brand-500/20 blur-3xl" />
      <div className="absolute -bottom-48 right-0 h-[32rem] w-[32rem] rounded-full bg-cyan-500/10 blur-3xl" />
      <div className="relative flex items-center gap-3"><div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-brand-400 text-brand-950"><Building2 className="h-6 w-6" /></div><div><p className="text-base font-extrabold">Dotnet Hotel</p><p className="text-xs text-slate-400">Operations console</p></div></div>
      <div className="relative max-w-xl"><p className="mb-5 text-xs font-bold uppercase tracking-[0.22em] text-brand-300">A calmer way to run the floor</p><h1 className="text-5xl font-bold leading-[1.08] tracking-tight xl:text-6xl">Every stay starts with a well-run hotel.</h1><p className="mt-6 max-w-lg text-base leading-7 text-slate-400">Keep guests, team members, rooms, and housekeeping details in one clear workspace built for the people who keep the day moving.</p><div className="mt-10 grid max-w-lg grid-cols-3 gap-3"><div className="rounded-2xl border border-white/10 bg-white/5 p-4"><ShieldCheck className="h-5 w-5 text-brand-300" /><p className="mt-5 text-xs font-semibold text-slate-300">Secure access</p></div><div className="rounded-2xl border border-white/10 bg-white/5 p-4"><Building2 className="h-5 w-5 text-brand-300" /><p className="mt-5 text-xs font-semibold text-slate-300">One workspace</p></div><div className="rounded-2xl border border-white/10 bg-white/5 p-4"><LockKeyhole className="h-5 w-5 text-brand-300" /><p className="mt-5 text-xs font-semibold text-slate-300">Protected data</p></div></div></div>
      <p className="relative text-xs text-slate-500">© {new Date().getFullYear()} Dotnet Hotel</p>
    </section>
    <section className="flex min-h-screen items-center justify-center bg-slate-100 px-5 py-10 sm:px-8">
      <div className="w-full max-w-md">
        <div className="mb-8 lg:hidden"><div className="mb-6 flex h-12 w-12 items-center justify-center rounded-2xl bg-brand-700 text-white"><Building2 className="h-6 w-6" /></div><p className="text-sm font-extrabold text-slate-950">Dotnet Hotel</p><p className="mt-1 text-xs text-slate-500">Operations console</p></div>
        <div className="rounded-3xl border border-slate-200 bg-white p-6 shadow-card sm:p-9"><div className="mb-8"><p className="mb-2 text-xs font-bold uppercase tracking-[0.18em] text-brand-700">Welcome back</p><h2 className="text-3xl font-bold tracking-tight text-slate-950">Sign in to your workspace</h2><p className="mt-2 text-sm leading-6 text-slate-500">Use your staff account to access hotel operations.</p></div>
          <form className="space-y-5" onSubmit={submit}>
            <label className="block"><span className="mb-2 block text-sm font-semibold text-slate-700">Email address</span><div className="relative"><Mail className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" /><Input className="pl-10" type="email" placeholder="you@hotel.com" autoComplete="username" value={email} onChange={event => setEmail(event.target.value)} required /></div></label>
            <label className="block"><span className="mb-2 block text-sm font-semibold text-slate-700">Password</span><div className="relative"><LockKeyhole className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" /><Input className="pl-10 pr-11" type={showPassword ? 'text' : 'password'} placeholder="Enter your password" autoComplete="current-password" value={password} onChange={event => setPassword(event.target.value)} required /><button type="button" className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-700" aria-label={showPassword ? 'Hide password' : 'Show password'} onClick={() => setShowPassword(value => !value)}>{showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}</button></div></label>
            {error && <div className="rounded-xl border border-red-100 bg-red-50 px-4 py-3 text-sm font-medium leading-6 text-red-700" role="alert">{error}</div>}
            <Button className="w-full" buttonSize="lg" type="submit" disabled={submitting}>{submitting ? 'Signing in…' : 'Sign in'}{submitting && <LoaderCircle className="h-4 w-4 animate-spin" />}</Button>
          </form>
        </div>
        <p className="mt-6 text-center text-xs text-slate-500">Need access? Contact your hotel administrator.</p>
      </div>
    </section>
  </main>;
}
