import { AnimatePresence } from 'framer-motion'
import { useCallback, useEffect, useState } from 'react'
import { useOrderHub } from '../../hooks/useOrderHub'
import type { OrderCreatedEvent } from '../../hooks/useOrderHub'
import type { OrderResponse, PagedResult } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'
import { OrderCard } from './OrderCard'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

const ACTIVE_STATUSES = new Set(['New', 'InProgress'])

export function OrdersTab({ showToast }: Props) {
  const [orders, setOrders] = useState<OrderResponse[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    fetch('/api/orders?pageSize=100')
      .then(r => r.json())
      .then((data: PagedResult<OrderResponse>) => {
        setOrders(data.items.filter(o => ACTIVE_STATUSES.has(o.status)))
      })
      .catch(() => showToast('Failed to load orders', 'error'))
      .finally(() => setLoading(false))
  }, [])

  // The event has no status and calls the id `orderId`, so it cannot be used as an order: load the order by its id.
  const onOrderCreated = useCallback(async ({ orderId }: OrderCreatedEvent) => {
    try {
      const res = await fetch(`/api/orders/${orderId}`)
      if (!res.ok) throw new Error(`HTTP ${res.status}`)
      const order: OrderResponse = await res.json()
      if (ACTIVE_STATUSES.has(order.status))
        setOrders(prev => [order, ...prev.filter(o => o.id !== order.id)])
    } catch {
      showToast('Failed to load the new order', 'error')
    }
  }, [showToast])

  const onStatusChanged = useCallback(({ orderId, newStatus }: { orderId: string; newStatus: string; oldStatus: string; updatedAt: string }) => {
    setOrders(prev =>
      ACTIVE_STATUSES.has(newStatus)
        ? prev.map(o => o.id === orderId ? { ...o, status: newStatus } : o)
        : prev.filter(o => o.id !== orderId)
    )
  }, [])

  useOrderHub(onOrderCreated, onStatusChanged)

  async function handleStatusChange(id: string, newStatus: string): Promise<void> {
    const res = await fetch(`/api/orders/${id}/status`, {
      method: 'PATCH',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ newStatus }),
    })
    if (!res.ok) {
      const err = await res.json()
      showToast(err.message ?? 'Failed to update status', 'error')
    }
  }

  async function handleCancel(id: string): Promise<void> {
    const res = await fetch(`/api/orders/${id}/cancel`, { method: 'POST' })
    if (!res.ok) {
      const err = await res.json()
      showToast(err.message ?? 'Failed to cancel order', 'error')
    }
  }

  if (loading) {
    return (
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {[...Array(3)].map((_, i) => (
          <div key={i} className="bg-white rounded-2xl border border-stone-100 h-52 animate-pulse" />
        ))}
      </div>
    )
  }

  if (orders.length === 0) {
    return (
      <div className="text-center py-20 text-stone-400">
        <div className="text-5xl mb-3">☕</div>
        <p className="text-lg font-medium">No active orders</p>
        <p className="text-sm mt-1">Waiting for new orders…</p>
      </div>
    )
  }

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      <AnimatePresence>
        {orders.map(order => (
          <OrderCard
            key={order.id}
            order={order}
            onStatusChange={handleStatusChange}
            onCancel={handleCancel}
          />
        ))}
      </AnimatePresence>
    </div>
  )
}
