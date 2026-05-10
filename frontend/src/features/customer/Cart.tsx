import { useState } from 'react'
import { AnimatePresence, motion } from 'framer-motion'
import type { CartItem, PromoValidationResult } from '../../types/api'

interface Props {
  cart: CartItem[]
  promo: PromoValidationResult | null
  customerName: string
  customerPhone: string
  onNameChange: (v: string) => void
  onPhoneChange: (v: string) => void
  onAdd: (productId: string) => void
  onRemove: (productId: string) => void
  onClear: () => void
  onPlaceOrder: () => void
  placing: boolean
  children?: React.ReactNode
}

function isValidPhone(v: string): boolean {
  const digits = v.replace(/\D/g, '')
  return digits.length >= 7 && digits.length <= 15
}

export function Cart({
  cart, promo, customerName, customerPhone,
  onNameChange, onPhoneChange, onAdd, onRemove, onClear, onPlaceOrder, placing, children
}: Props) {
  const [phoneTouched, setPhoneTouched] = useState(false)

  const subtotal = cart.reduce((s, i) => s + i.product.price * i.quantity, 0)
  const discount = promo?.isValid && promo.discountPercent ? (subtotal * promo.discountPercent) / 100 : 0
  const total = subtotal - discount
  const isEmpty = cart.length === 0
  const phoneError = phoneTouched && customerPhone.trim().length > 0 && !isValidPhone(customerPhone)
  const canOrder = !placing && !isEmpty && customerName.trim().length > 0 && customerPhone.trim().length > 0 && isValidPhone(customerPhone)

  return (
    <div className="w-72 shrink-0 bg-white rounded-2xl shadow-sm border border-stone-100 p-5 self-start sticky top-24 flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h2 className="font-bold text-stone-800 text-lg">Ваше замовлення</h2>
        {!isEmpty && (
          <button onClick={onClear} className="text-stone-400 hover:text-stone-600 text-xs transition-colors">
            Очистити
          </button>
        )}
      </div>

      {/* Items */}
      <AnimatePresence>
        {isEmpty ? (
          <motion.div
            key="empty"
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="text-center py-6"
          >
            <div className="text-3xl mb-2">🧺</div>
            <p className="text-stone-400 text-sm">Додайте страви з меню</p>
          </motion.div>
        ) : (
          <motion.div key="items" className="space-y-3">
            <AnimatePresence>
              {cart.map(item => (
                <motion.div
                  key={item.product.id}
                  layout
                  initial={{ opacity: 0, height: 0 }}
                  animate={{ opacity: 1, height: 'auto' }}
                  exit={{ opacity: 0, height: 0 }}
                  className="flex items-center gap-3"
                >
                  <div className="w-10 h-10 rounded-xl bg-amber-50 shrink-0 overflow-hidden flex items-center justify-center text-xl">
                    {item.product.imageUrl
                      ? <img src={item.product.imageUrl} alt="" className="w-full h-full object-cover" />
                      : '🥐'}
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium text-stone-800 truncate">{item.product.name}</p>
                    <p className="text-xs text-stone-500">₴{item.product.price.toFixed(0)} × {item.quantity}</p>
                  </div>
                  <div className="flex items-center gap-1.5 shrink-0">
                    <button
                      onClick={() => onRemove(item.product.id)}
                      className="w-6 h-6 rounded-full bg-stone-100 hover:bg-stone-200 text-stone-700 text-sm flex items-center justify-center transition-colors"
                    >
                      −
                    </button>
                    <span className="w-5 text-center text-sm font-semibold text-stone-800">{item.quantity}</span>
                    <button
                      onClick={() => onAdd(item.product.id)}
                      className="w-6 h-6 rounded-full bg-amber-500 hover:bg-amber-600 text-white text-sm flex items-center justify-center transition-colors"
                    >
                      +
                    </button>
                  </div>
                </motion.div>
              ))}
            </AnimatePresence>
          </motion.div>
        )}
      </AnimatePresence>

      {/* Promo slot */}
      {children}

      {/* Totals */}
      {!isEmpty && (
        <div className="border-t border-stone-100 pt-3 space-y-1.5">
          <div className="flex justify-between text-sm text-stone-500">
            <span>Сума</span>
            <span>₴{subtotal.toFixed(0)}</span>
          </div>
          {discount > 0 && (
            <div className="flex justify-between text-sm text-green-600 font-medium">
              <span>Знижка ({promo!.discountPercent}%)</span>
              <span>−₴{discount.toFixed(0)}</span>
            </div>
          )}
          <div className="flex justify-between font-bold text-stone-800 text-base pt-1">
            <span>До сплати</span>
            <span>₴{total.toFixed(0)}</span>
          </div>
        </div>
      )}

      {/* Customer form */}
      <div className="space-y-2">
        <div className="relative">
          <input
            value={customerName}
            onChange={e => onNameChange(e.target.value)}
            placeholder="Ваше ім'я"
            maxLength={50}
            className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm transition-colors pr-12"
          />
          {customerName.length > 0 && (
            <span className="absolute right-3 top-1/2 -translate-y-1/2 text-xs text-stone-300 pointer-events-none">
              {customerName.length}/50
            </span>
          )}
        </div>

        <div>
          <input
            value={customerPhone}
            onChange={e => { onPhoneChange(e.target.value); setPhoneTouched(true) }}
            onBlur={() => setPhoneTouched(true)}
            placeholder="Номер телефону"
            type="tel"
            className={`w-full px-3 py-2 rounded-xl border text-sm transition-colors focus:outline-none ${
              phoneError
                ? 'border-red-400 focus:border-red-400 bg-red-50'
                : 'border-stone-200 focus:border-amber-400'
            }`}
          />
          {phoneError && (
            <p className="text-red-500 text-xs mt-1 pl-1">Введіть коректний номер телефону</p>
          )}
        </div>
      </div>

      <motion.button
        whileTap={{ scale: canOrder ? 0.97 : 1 }}
        onClick={onPlaceOrder}
        disabled={!canOrder}
        className="w-full bg-amber-500 hover:bg-amber-600 disabled:opacity-40 disabled:cursor-not-allowed text-white font-semibold py-3 rounded-xl transition-colors"
      >
        {placing
          ? 'Оформлення...'
          : isEmpty
            ? 'Додайте страви'
            : !customerName.trim() || !customerPhone.trim()
              ? 'Заповніть дані'
              : phoneError
                ? 'Перевірте телефон'
                : `Замовити · ₴${total.toFixed(0)}`}
      </motion.button>
    </div>
  )
}
