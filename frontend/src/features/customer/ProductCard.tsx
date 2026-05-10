import { useState } from 'react'
import { motion, AnimatePresence } from 'framer-motion'
import type { CartItem, ProductResponse, RecipeItemResponse } from '../../types/api'

interface Props {
  product: ProductResponse
  cartItem: CartItem | undefined
  onAdd: (product: ProductResponse) => void
  onRemove: (productId: string) => void
}

export function ProductCard({ product, cartItem, onAdd, onRemove }: Props) {
  const qty = cartItem?.quantity ?? 0
  const [showIngredients, setShowIngredients] = useState(false)
  const [ingredients, setIngredients] = useState<RecipeItemResponse[] | null>(null)
  const [loadingIng, setLoadingIng] = useState(false)

  async function toggleIngredients() {
    const next = !showIngredients
    setShowIngredients(next)
    if (next && ingredients === null) {
      setLoadingIng(true)
      try {
        const res = await fetch(`/api/products/${product.id}/ingredients`)
        setIngredients(await res.json())
      } catch {
        setIngredients([])
      } finally {
        setLoadingIng(false)
      }
    }
  }

  return (
    <motion.div
      layout
      initial={{ opacity: 0, y: 16 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.25 }}
      className="flex items-start gap-5 py-5 border-b border-stone-100 last:border-0"
    >
      {/* Text side */}
      <div className="flex-1 min-w-0">
        <h3 className="font-bold text-stone-800 text-base leading-snug">{product.name}</h3>
        <p className="text-amber-600 font-semibold mt-0.5">₴{product.price.toFixed(0)}</p>

        {product.description && (
          <p className="text-stone-500 text-sm mt-1 leading-relaxed line-clamp-2">{product.description}</p>
        )}

        <div className="flex items-center gap-3 mt-1.5">
          <p className="text-stone-400 text-xs">⏱ {product.prepTimeMinutes} хв</p>
          <button
            onClick={toggleIngredients}
            className="text-stone-400 hover:text-amber-600 text-xs transition-colors underline underline-offset-2"
          >
            {showIngredients ? 'Сховати склад' : 'Склад'}
          </button>
        </div>

        <AnimatePresence>
          {showIngredients && (
            <motion.div
              initial={{ opacity: 0, height: 0 }}
              animate={{ opacity: 1, height: 'auto' }}
              exit={{ opacity: 0, height: 0 }}
              className="overflow-hidden"
            >
              <div className="mt-2 text-xs text-stone-400">
                {loadingIng ? (
                  <span>Завантаження…</span>
                ) : ingredients && ingredients.length > 0 ? (
                  <span>{ingredients.map(i => i.ingredientName).join(', ')}</span>
                ) : (
                  <span className="italic">Склад не вказано</span>
                )}
              </div>
            </motion.div>
          )}
        </AnimatePresence>

        {/* Qty controls */}
        <div className="mt-3">
          <AnimatePresence mode="wait">
            {qty === 0 ? (
              <motion.button
                key="add"
                initial={{ opacity: 0, scale: 0.9 }}
                animate={{ opacity: 1, scale: 1 }}
                exit={{ opacity: 0, scale: 0.9 }}
                transition={{ duration: 0.15 }}
                whileTap={{ scale: 0.94 }}
                disabled={!product.isAvailable}
                onClick={() => onAdd(product)}
                className="px-4 py-1.5 rounded-xl bg-amber-500 hover:bg-amber-600 disabled:opacity-40 disabled:cursor-not-allowed text-white text-sm font-semibold transition-colors"
              >
                {product.isAvailable ? 'Додати' : 'Немає в наявності'}
              </motion.button>
            ) : (
              <motion.div
                key="controls"
                initial={{ opacity: 0, scale: 0.9 }}
                animate={{ opacity: 1, scale: 1 }}
                exit={{ opacity: 0, scale: 0.9 }}
                transition={{ duration: 0.15 }}
                className="inline-flex items-center gap-2"
              >
                <button
                  onClick={() => onRemove(product.id)}
                  className="w-7 h-7 rounded-full bg-stone-100 hover:bg-stone-200 flex items-center justify-center font-bold text-stone-700 transition-colors"
                >
                  −
                </button>
                <span className="font-semibold text-stone-800 w-5 text-center">{qty}</span>
                <button
                  onClick={() => onAdd(product)}
                  className="w-7 h-7 rounded-full bg-amber-500 hover:bg-amber-600 flex items-center justify-center font-bold text-white transition-colors"
                >
                  +
                </button>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </div>

      {/* Photo */}
      <div className="w-28 h-28 shrink-0 rounded-2xl overflow-hidden bg-gradient-to-br from-amber-100 to-orange-200 relative">
        {product.imageUrl ? (
          <img src={product.imageUrl} alt={product.name} className="w-full h-full object-cover" />
        ) : (
          <div className="w-full h-full flex items-center justify-center text-4xl select-none">🥐</div>
        )}
        {!product.isAvailable && (
          <div className="absolute inset-0 bg-stone-900/50 flex items-center justify-center">
            <span className="text-white text-xs font-semibold">Немає</span>
          </div>
        )}
      </div>
    </motion.div>
  )
}
