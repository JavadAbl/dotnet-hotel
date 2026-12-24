import { Button } from './Button';

export function Pagination({ page, totalCount, pageSize, onPageChange, loading = false }: { page: number; totalCount: number; pageSize: number; onPageChange: (page: number) => void; loading?: boolean }) {
  const pageCount = Math.max(1, Math.ceil(totalCount / pageSize));
  return <div className="flex flex-col gap-3 border-t border-slate-100 px-4 py-4 text-sm text-slate-500 sm:flex-row sm:items-center sm:justify-between">
    <span>{totalCount} {totalCount === 1 ? 'record' : 'records'}</span>
    <div className="flex items-center gap-2">
      <Button variant="secondary" buttonSize="sm" disabled={loading || page <= 1} onClick={() => onPageChange(page - 1)}>Previous</Button>
      <span className="px-2 text-xs font-semibold text-slate-600">Page {page} of {pageCount}</span>
      <Button variant="secondary" buttonSize="sm" disabled={loading || page >= pageCount} onClick={() => onPageChange(page + 1)}>Next</Button>
    </div>
  </div>;
}
