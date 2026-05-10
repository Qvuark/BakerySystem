import { useEffect, useState } from 'react'
import type { OrderResponse, PagedResult } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'
import { StatusBadge } from './StatusBadge'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

const HISTORY_STATUSES = new Set(['Ready', 'Cancelled', 'AutoCancelled'])
const PAGE_SIZE = 15

export function HistoryTab({ showToast }: Props) {
  const [allOrders, setAllOrders] = useState<OrderResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [statusFilter, setStatusFilter] = useState('all')
  const [search, setSearch] = useState('')
  const [page, setPage] = useState(1)
  const [refreshKey, setRefreshKey] = useState(0)

  useEffect(() => {
    setLoading(true)
    fetch('/api/orders?pageSize=200')
      .then(r => r.json())
      .then((data: PagedResult<OrderResponse>) => {
        setAllOrders(data.items.filter(o => HISTORY_STATUSES.has(o.status)))
      })
      .catch(() => showToast('Failed to load order history', 'error'))
      .finally(() => setLoading(false))
  }, [refreshKey])

  const filtered = allOrders
    .filter(o => statusFilter === 'all' || o.status === statusFilter)
    .filter(o => {
      if (!search.trim()) return true
      const q = search.toLowerCase()
      return o.customerName.toLowerCase().includes(q) || o.customerPhone.includes(q)
    })

  const totalPages = Math.ceil(filtered.length / PAGE_SIZE)
  const paginated = filtered.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  function setFilterAndReset(v: string) { setStatusFilter(v); setPage(1) }
  function setSearchAndReset(v: string) { setSearch(v); setPage(1) }

  return (
    <div className="space-y-4">
      <div className="flex gap-3 items-center flex-wrap">
        <input
          value={search}
          onChange={e => setSearchAndReset(e.target.value)}
          placeholder="Search by name or phone…"
          className="flex-1 min-w-48 max-w-xs px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
        />
        <select
          value={statusFilter}
          onChange={e => setFilterAndReset(e.target.value)}
          className="px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm bg-white"
        >
          <option value="all">All statuses</option>
          <option value="Ready">Ready</option>
          <option value="Cancelled">Cancelled</option>
          <option value="AutoCancelled">Auto-Cancelled</option>
        </select>
        <p className="text-sm text-stone-400 ml-auto">{filtered.length} order{filtered.length !== 1 ? 's' : ''}</p>
        <button
          onClick={() => { setPage(1); setRefreshKey(k => k + 1) }}
          className="px-3 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-500 text-sm transition-colors"
        >
          ↻ Refresh
        </button>
      </div>

      {loading ? (
        <div className="space-y-2">
          {[...Array(6)].map((_, i) => <div key={i} className="h-14 bg-stone-100 rounded-xl animate-pulse" />)}
        </div>
      ) : (
        <div className="bg-white rounded-2xl border border-stone-100 overflow-hidden">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-stone-100">
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Time</th>
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Customer</th>
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Items</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Total</th>
                <th className="text-center px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Status</th>
              </tr>
            </thead>
            <tbody>
              {paginated.map((order, idx) => (
                <tr key={order.id} className={`border-b border-stone-50 last:border-0 ${idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
                  <td className="px-4 py-3 text-stone-400 text-xs whitespace-nowrap">
                    {new Date(order.createdAt).toLocaleString([], {
                      month: 'short', day: 'numeric',
                      hour: '2-digit', minute: '2-digit',
                    })}
                  </td>
                  <td className="px-4 py-3">
                    <p className="font-medium text-stone-800">{order.customerName}</p>
                    <p className="text-stone-400 text-xs">{order.customerPhone}</p>
                  </td>
                  <td className="px-4 py-3 text-stone-500 text-xs max-w-xs">
                    <span className="line-clamp-2">
                      {order.items.map(i => `${i.quantity}× ${i.productName}`).join(', ')}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-right font-semibold text-stone-800">
                    ₴{order.finalPrice.toFixed(0)}
                    {order.discountAmount > 0 && (
                      <span className="block text-xs text-green-600 font-normal">−₴{order.discountAmount.toFixed(0)}</span>
                    )}
                  </td>
                  <td className="px-4 py-3 text-center">
                    <StatusBadge status={order.status} />
                  </td>
                </tr>
              ))}
              {paginated.length === 0 && (
                <tr>
                  <td colSpan={5} className="px-4 py-16 text-center text-stone-400">
                    <div className="text-4xl mb-3">📋</div>
                    <p>{search || statusFilter !== 'all' ? 'No orders match the filter' : 'No completed orders yet'}</p>
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}

      {totalPages > 1 && (
        <div className="flex items-center justify-center gap-2">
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
  )
}
