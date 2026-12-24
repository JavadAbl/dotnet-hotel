import { useState, type FormEvent } from 'react';
import { Link, Navigate, Route, Routes, useNavigate } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useAuth } from './features/auth/AuthProvider';
import { createCatalogItem, deleteCatalogItem, listCatalogItems, updateCatalogItem } from './features/catalog/catalogApi';

function App() {
  const { user, loading, signOut } = useAuth();
  if (loading) return <main className="mx-auto max-w-3xl p-8">Loading…</main>;

  return (
    <Routes>
      <Route path="/login" element={user ? <Navigate to="/catalog" /> : <AuthForm mode="login" />} />
      <Route path="/register" element={user ? <Navigate to="/catalog" /> : <AuthForm mode="register" />} />
      <Route path="/catalog" element={user ? <CatalogPage onSignOut={signOut} /> : <Navigate to="/login" />} />
      <Route path="*" element={<Navigate to={user ? '/catalog' : '/login'} />} />
    </Routes>
  );
}

function AuthForm({ mode }: { mode: 'login' | 'register' }) {
  const navigate = useNavigate();
  const { signIn, signUp } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  async function submit(event: FormEvent) {
    event.preventDefault();
    setError('');
    try {
      await (mode === 'login' ? signIn(email, password) : signUp(email, password));
      navigate('/catalog');
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : 'Unable to authenticate.');
    }
  }

  return <main className="mx-auto mt-20 max-w-md rounded-xl bg-white p-8 shadow">
    <h1 className="mb-6 text-2xl font-bold">{mode === 'login' ? 'Sign in' : 'Create account'}</h1>
    <form className="space-y-4" onSubmit={submit}>
      <input className="w-full rounded border p-3" type="email" placeholder="Email" value={email} onChange={event => setEmail(event.target.value)} required />
      <input className="w-full rounded border p-3" type="password" placeholder="Password" value={password} onChange={event => setPassword(event.target.value)} required />
      {error && <p className="text-sm text-red-600">{error}</p>}
      <button className="w-full rounded bg-slate-900 p-3 font-semibold text-white" type="submit">{mode === 'login' ? 'Sign in' : 'Register'}</button>
    </form>
    <Link className="mt-4 block text-sm text-blue-700" to={mode === 'login' ? '/register' : '/login'}>
      {mode === 'login' ? 'Need an account?' : 'Already have an account?'}
    </Link>
  </main>;
}

function CatalogPage({ onSignOut }: { onSignOut: () => Promise<void> }) {
  const queryClient = useQueryClient();
  const query = useQuery({ queryKey: ['catalog'], queryFn: listCatalogItems });
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editName, setEditName] = useState('');
  const [editDescription, setEditDescription] = useState('');
  const addMutation = useMutation({
    mutationFn: ({ name, description }: { name: string; description: string }) => createCatalogItem(name, description),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['catalog'] }),
  });
  const updateMutation = useMutation({
    mutationFn: ({ id, name, description, isActive }: { id: string; name: string; description: string; isActive: boolean }) => updateCatalogItem(id, name, description, isActive),
    onSuccess: () => { setEditingId(null); void queryClient.invalidateQueries({ queryKey: ['catalog'] }); },
  });
  const deleteMutation = useMutation({
    mutationFn: deleteCatalogItem,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['catalog'] }),
  });

  return <main className="mx-auto max-w-4xl p-8">
    <header className="mb-8 flex items-center justify-between">
      <div><p className="text-sm text-slate-500">Dotnet Hotel</p><h1 className="text-3xl font-bold">Catalog</h1></div>
      <button className="rounded border px-3 py-2 text-sm" onClick={() => void onSignOut()}>Sign out</button>
    </header>
    <form className="mb-8 flex gap-3" onSubmit={event => { event.preventDefault(); const form = new FormData(event.currentTarget); addMutation.mutate({ name: String(form.get('name')), description: String(form.get('description')) }); event.currentTarget.reset(); }}>
      <input className="flex-1 rounded border p-3" name="name" placeholder="Item name" required />
      <input className="flex-1 rounded border p-3" name="description" placeholder="Description" />
      <button className="rounded bg-slate-900 px-4 font-semibold text-white" type="submit">Add</button>
    </form>
    {query.isLoading && <p>Loading catalog…</p>}
    {query.error && <p className="text-red-600">{query.error.message}</p>}
    <div className="space-y-3">{query.data?.items.map(item => editingId === item.id ? (
      <article className="rounded bg-white p-4 shadow" key={item.id}>
        <div className="space-y-3">
          <input className="w-full rounded border p-2" value={editName} onChange={event => setEditName(event.target.value)} />
          <input className="w-full rounded border p-2" value={editDescription} onChange={event => setEditDescription(event.target.value)} />
          <div className="flex gap-2"><button className="rounded bg-slate-900 px-3 py-2 text-sm text-white" onClick={() => updateMutation.mutate({ id: item.id, name: editName, description: editDescription, isActive: item.isActive })}>Save</button><button className="rounded border px-3 py-2 text-sm" onClick={() => setEditingId(null)}>Cancel</button></div>
        </div>
      </article>
    ) : (
      <article className="flex items-center justify-between rounded bg-white p-4 shadow" key={item.id}>
        <div><h2 className="font-semibold">{item.name}</h2><p className="text-slate-600">{item.description}</p></div>
        <div className="flex gap-2"><button className="rounded border px-3 py-2 text-sm" onClick={() => { setEditingId(item.id); setEditName(item.name); setEditDescription(item.description ?? ''); }}>Edit</button><button className="rounded border border-red-200 px-3 py-2 text-sm text-red-700" onClick={() => deleteMutation.mutate(item.id)}>Delete</button></div>
      </article>
    ))}</div>
  </main>;
}

export default App;
