import { useEffect, useState } from 'react'
import type { AuditLogResponse } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

const opStyle: Record<string, string> = {
  Supply: 'bg-green-100 text-green-700',
  Deduct: 'bg-orange-100 text-orange-700',
  Return: 'bg-blue-100 text-blue-700',
}

export function AuditLogTab({ showToast }: Props) {
  const [entries, setEntries] = useState<AuditLogResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [page, setPage] = useState(1)
  const pageSize = 20

  useEffect(() => {
    setLoading(true)
    fetch('/api/inventory/audit-log')
      .then(r => r.json())
      .then((data: AuditLogResponse[]) => setEntries(data))
      .catch(() => showToast('Failed to load audit log', 'error'))
      .finally(() => setLoading(false))
  }, [])

  const total = entries.length
  const totalPages = Math.ceil(total / pageSize)

  if (loading) {
    return (
      <div className="space-y-2">
        {[...Array(8)].map((_, i) => <div key={i} className="h-12 bg-stone-100 rounded-xl animate-pulse" />)}
      </div>
    )
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <p className="text-sm text-stone-500">{total} total entries</p>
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

      <div className="bg-white rounded-2xl border border-stone-100 overflow-hidden">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-stone-100">
              <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Time</th>
              <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Ingredient</th>
              <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Operation</th>
              <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Change</th>
              <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">After</th>
            </tr>
          </thead>
          <tbody>
            {entries.slice((page - 1) * pageSize, page * pageSize).map((entry, idx) => (
              <tr key={entry.id} className={`border-b border-stone-50 last:border-0 ${idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
                <td className="px-4 py-3 text-stone-500 text-xs whitespace-nowrap">
                  {new Date(entry.createdAt).toLocaleString([], {
                    month: 'short', day: 'numeric',
                    hour: '2-digit', minute: '2-digit'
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
              </tr>
            ))}
            {entries.length === 0 && (
              <tr>
                <td colSpan={5} className="px-4 py-12 text-center text-stone-400">No audit log entries yet</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}
