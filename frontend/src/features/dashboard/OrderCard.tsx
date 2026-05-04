import { useState } from 'react'
import { motion } from 'framer-motion'
import { StatusBadge } from './StatusBadge'
import type { OrderResponse } from '../../types/api'

interface Props {
  order: OrderResponse
  onStatusChange: (id: string, newStatus: string) => Promise<void>
  onCancel: (id: string) => Promise<void>
}

export function OrderCard({ order, onStatusChange, onCancel }: Props) {
  const [busy, setBusy] = useState(false)
  const eta = new Date(order.estimatedReadyAt)
  const overdue = eta < new Date() && order.status !== 'Ready'

  async function doAction(fn: () => Promise<void>) {
    setBusy(true)
    try { await fn() } finally { setBusy(false) }
  }

  return (
    <motion.div
      layout
      initial={{ opacity: 0, y: -16 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0, scale: 0.95 }}
      className="bg-white rounded-2xl border border-stone-100 p-5 shadow-sm"
    >
      <div className="flex items-start justify-between mb-3">
        <div>
          <p className="font-semibold text-stone-800">{order.customerName}</p>
          <p className="text-stone-500 text-sm">{order.customerPhone}</p>
        </div>
        <StatusBadge status={order.status} />
      </div>

      <div className="space-y-1 mb-4">
        {order.items.map(item => (
          <div key={item.productId} className="flex justify-between text-sm">
            <span className="text-stone-700">{item.quantity}× {item.productName}</span>
            <span className="text-stone-500">₴{(item.priceAtOrder * item.quantity).toFixed(0)}</span>
          </div>
        ))}
      </div>

      <div className="flex items-center justify-between border-t border-stone-100 pt-3 mb-4">
        <span className={`text-xs ${overdue ? 'text-red-500 font-semibold' : 'text-stone-400'}`}>
          ETA: {eta.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
          {overdue && ' ⚠'}
        </span>
        <span className="font-bold text-stone-800">₴{order.finalPrice.toFixed(0)}</span>
      </div>

      <div className="flex gap-2">
        {order.status === 'New' && (
          <button
            disabled={busy}
            onClick={() => doAction(() => onStatusChange(order.id, 'InProgress'))}
            className="flex-1 bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white text-sm font-semibold py-2 rounded-xl transition-colors"
          >
            {busy ? '...' : 'Start Preparing'}
          </button>
        )}
        {order.status === 'InProgress' && (
          <button
            disabled={busy}
            onClick={() => doAction(() => onStatusChange(order.id, 'Ready'))}
            className="flex-1 bg-green-500 hover:bg-green-600 disabled:opacity-50 text-white text-sm font-semibold py-2 rounded-xl transition-colors"
          >
            {busy ? '...' : 'Mark Ready ✓'}
          </button>
        )}
        {(order.status === 'New' || order.status === 'InProgress') && (
          <button
            disabled={busy}
            onClick={() => doAction(() => onCancel(order.id))}
            className="px-3 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors"
          >
            Cancel
          </button>
        )}
      </div>
    </motion.div>
  )
}
