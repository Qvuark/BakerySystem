import { AnimatePresence, motion } from 'framer-motion'
import type { OrderResponse } from '../../types/api'

interface Props {
  order: OrderResponse | null
  onClose: () => void
}

export function OrderConfirmModal({ order, onClose }: Props) {
  const eta = order ? new Date(order.estimatedReadyAt) : null

  return (
    <AnimatePresence>
      {order && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          className="fixed inset-0 bg-stone-900/60 backdrop-blur-sm flex items-center justify-center z-50 p-4"
          onClick={onClose}
        >
          <motion.div
            initial={{ scale: 0.85, opacity: 0, y: 20 }}
            animate={{ scale: 1, opacity: 1, y: 0 }}
            exit={{ scale: 0.85, opacity: 0, y: 20 }}
            transition={{ type: 'spring', damping: 22, stiffness: 260 }}
            onClick={e => e.stopPropagation()}
            className="bg-white rounded-3xl p-8 max-w-sm w-full text-center shadow-2xl"
          >
            <motion.div
              initial={{ scale: 0 }}
              animate={{ scale: 1 }}
              transition={{ delay: 0.15, type: 'spring', damping: 12 }}
              className="text-6xl mb-5"
            >
              🎉
            </motion.div>
            <h2 className="text-2xl font-bold text-stone-800 mb-2">Order Placed!</h2>
            <p className="text-stone-500 text-sm mb-6">
              Your order is confirmed and being prepared.
            </p>

            <div className="bg-amber-50 rounded-2xl p-4 mb-6 text-left space-y-2.5">
              {order.items.map(item => (
                <div key={item.productId} className="flex justify-between text-sm">
                  <span className="text-stone-700">{item.quantity}× {item.productName}</span>
                  <span className="text-stone-500">₴{item.subtotal.toFixed(0)}</span>
                </div>
              ))}
              <div className="border-t border-amber-200 pt-2 flex justify-between text-sm font-bold text-stone-800">
                <span>Total</span>
                <span>₴{order.finalPrice.toFixed(0)}</span>
              </div>
              {eta && (
                <div className="flex justify-between text-sm">
                  <span className="text-stone-500">Ready at ~</span>
                  <span className="font-semibold text-amber-600">
                    {eta.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
                  </span>
                </div>
              )}
            </div>

            <p className="text-stone-400 text-xs mb-5 font-mono"># {order.id.slice(0, 8).toUpperCase()}</p>

            <button
              onClick={onClose}
              className="w-full bg-amber-500 hover:bg-amber-600 text-white font-semibold py-3 rounded-xl transition-colors"
            >
              New Order
            </button>
          </motion.div>
        </motion.div>
      )}
    </AnimatePresence>
  )
}
