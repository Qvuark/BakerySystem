import { useEffect, useState } from 'react'
import type { AuditLogResponse, IngredientResponse, PagedResult } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

const opStyle: Record<string, string> = {
  Supply: 'bg-green-100 text-green-700',
  WriteOff: 'bg-orange-100 text-orange-700',
  Return: 'bg-blue-100 text-blue-700',
}

const PAGE_SIZE = 20

export function AuditLogTab({ showToast }: Props) {
  const [data, setData] = useState<PagedResult<AuditLogResponse> | null>(null)
  const [ingredients, setIngredients] = useState<IngredientResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [page, setPage] = useState(1)
  const [ingredientFilter, setIngredientFilter] = useState('')
  const [operationFilter, setOperationFilter] = useState('')

  useEffect(() => {
    fetch('/api/ingredients')
      .then(r => r.json())
      .then(setIngredients)
      .catch(() => {})
  }, [])

  useEffect(() => {
    setLoading(true)
    const params = new URLSearchParams({ page: String(page), pageSize: String(PAGE_SIZE) })
    if (ingredientFilter) params.set('ingredientId', ingredientFilter)
    if (operationFilter) params.set('operation', operationFilter)
    fetch(`/api/inventory/audit-log?${params}`)
      .then(r => r.json())
      .then((d: PagedResult<AuditLogResponse>) => setData(d))
      .catch(() => showToast('Failed to load audit log', 'error'))
      .finally(() => setLoading(false))
  }, [page, ingredientFilter, operationFilter])

  function setIngredientAndReset(v: string) { setIngredientFilter(v); setPage(1) }
  function setOperationAndReset(v: string) { setOperationFilter(v); setPage(1) }

  const totalPages = data ? Math.ceil(data.total / PAGE_SIZE) : 0

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap gap-3 items-center">
        <select
          value={ingredientFilter}
          onChange={e => setIngredientAndReset(e.target.value)}
          className="px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm bg-white"
        >
          <option value="">All ingredients</option>
          {ingredients.map(i => (
            <option key={i.id} value={i.id}>{i.name}</option>
          ))}
        </select>
        <select
          value={operationFilter}
          onChange={e => setOperationAndReset(e.target.value)}
          className="px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm bg-white"
        >
          <option value="">All operations</option>
          <option value="Supply">Supply</option>
          <option value="WriteOff">Write-off</option>
          <option value="Return">Return</option>
        </select>
        <p className="text-sm text-stone-500 ml-auto">{data?.total ?? 0} entries</p>
        {totalPages > 1 && (
          <div className="flex items-center gap-2">
            <button
              disabled={page === 1}
              onClick={() => setPage(p => p - 1)}
              className="px-3 py-1.5 rounded-lg border border-stone-200 text-sm disabled:opacity-40 hover:bg-stone-50 transition-colors"
            >
              ← Prev
            </button>
            <span className="text-sm text-stone-500">{page} / {totalPages}</span>
            <button
              disabled={page === totalPages}
              onClick={() => setPage(p => p + 1)}
              className="px-3 py-1.5 rounded-lg border border-stone-200 text-sm disabled:opacity-40 hover:bg-stone-50 transition-colors"
            >
              Next →
            </button>
          </div>
        )}
      </div>

      {loading ? (
        <div className="space-y-2">
          {[...Array(8)].map((_, i) => <div key={i} className="h-12 bg-stone-100 rounded-xl animate-pulse" />)}
        </div>
      ) : (
        <div className="bg-white rounded-2xl border border-stone-100 overflow-hidden">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-stone-100">
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Time</th>
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Ingredient</th>
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Operation</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Change</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">After</th>
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Note</th>
              </tr>
            </thead>
            <tbody>
              {(data?.items ?? []).map((entry, idx) => (
                <tr key={entry.id} className={`border-b border-stone-50 last:border-0 ${idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
                  <td className="px-4 py-3 text-stone-500 text-xs whitespace-nowrap">
                    {new Date(entry.createdAt).toLocaleString([], {
                      month: 'short', day: 'numeric',
                      hour: '2-digit', minute: '2-digit',
                    })}
                  </td>
                  <td className="px-4 py-3 font-medium text-stone-800">{entry.ingredientName}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-semibold ${opStyle[entry.operation] ?? 'bg-stone-100 text-stone-600'}`}>
                      {entry.operation}
                    </span>
                  </td>
                  <td className={`px-4 py-3 text-right font-semibold ${entry.quantityDelta > 0 ? 'text-green-600' : 'text-red-600'}`}>
                    {entry.quantityDelta > 0 ? '+' : ''}{entry.quantityDelta.toLocaleString()}
                  </td>
                  <td className="px-4 py-3 text-right text-stone-600">{entry.stockAfter.toLocaleString()}</td>
                  <td className="px-4 py-3 text-stone-400 text-xs">{entry.note ?? '—'}</td>
                </tr>
              ))}
              {(data?.items ?? []).length === 0 && (
                <tr>
                  <td colSpan={6} className="px-4 py-12 text-center text-stone-400">No audit log entries found</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
