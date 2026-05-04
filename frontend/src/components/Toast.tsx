import { AnimatePresence, motion } from 'framer-motion'
import type { Toast as ToastItem, ToastType } from '../hooks/useToast'

const typeClasses: Record<ToastType, string> = {
  success: 'bg-green-600 text-white',
  error: 'bg-red-600 text-white',
  info: 'bg-stone-800 text-white',
}

interface Props {
  toasts: ToastItem[]
  onDismiss: (id: string) => void
}

export function ToastContainer({ toasts, onDismiss }: Props) {
  return (
    <div className="fixed bottom-6 right-6 z-50 flex flex-col gap-2 items-end">
      <AnimatePresence>
        {toasts.map(toast => (
          <motion.div
            key={toast.id}
            initial={{ opacity: 0, x: 60, scale: 0.9 }}
            animate={{ opacity: 1, x: 0, scale: 1 }}
            exit={{ opacity: 0, x: 60, scale: 0.9 }}
            transition={{ type: 'spring', damping: 20, stiffness: 200 }}
            className={`${typeClasses[toast.type]} flex items-center gap-3 px-4 py-3 rounded-xl shadow-lg max-w-sm text-sm font-medium cursor-pointer`}
            onClick={() => onDismiss(toast.id)}
          >
            <span className="flex-1">{toast.message}</span>
            <span className="opacity-70 text-xs">✕</span>
          </motion.div>
        ))}
      </AnimatePresence>
    </div>
  )
}
