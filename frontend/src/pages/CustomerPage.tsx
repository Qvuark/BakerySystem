import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import type { CartItem, OrderResponse, ProductResponse, PromoValidationResult } from '../types/api'
import { ProductGrid } from '../features/customer/ProductGrid'
import { Cart } from '../features/customer/Cart'
import { PromoCodeInput } from '../features/customer/PromoCodeInput'
import { OrderConfirmModal } from '../features/customer/OrderConfirmModal'
import { Spinner } from '../components/Spinner'
import { ToastContainer } from '../components/Toast'
import { useToast } from '../hooks/useToast'

const HERO_URL =
  'https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=1400&h=420&fit=crop&auto=format&q=80'

export function CustomerPage() {
  const [products, setProducts] = useState<ProductResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [cart, setCart] = useState<CartItem[]>([])
  const [promo, setPromo] = useState<PromoValidationResult | null>(null)
  const [promoCode, setPromoCode] = useState('')
  const [customerName, setCustomerName] = useState('')
  const [customerPhone, setCustomerPhone] = useState('')
  const [placing, setPlacing] = useState(false)
  const [confirmedOrder, setConfirmedOrder] = useState<OrderResponse | null>(null)
  const { toasts, showToast, dismiss } = useToast()

  useEffect(() => {
    fetch('/api/products?isAvailable=true')
      .then(r => r.json())
      .then(setProducts)
      .catch(() => showToast('Помилка завантаження меню', 'error'))
      .finally(() => setLoading(false))
  }, [])

  function addToCart(product: ProductResponse) {
    setCart(prev => {
      const existing = prev.find(i => i.product.id === product.id)
      if (existing) return prev.map(i => i.product.id === product.id ? { ...i, quantity: i.quantity + 1 } : i)
      return [...prev, { product, quantity: 1 }]
    })
  }

  function addById(productId: string) {
    const product = products.find(p => p.id === productId)
    if (product) addToCart(product)
  }

  function removeFromCart(productId: string) {
    setCart(prev => {
      const existing = prev.find(i => i.product.id === productId)
      if (!existing) return prev
      if (existing.quantity === 1) return prev.filter(i => i.product.id !== productId)
      return prev.map(i => i.product.id === productId ? { ...i, quantity: i.quantity - 1 } : i)
    })
  }

  async function placeOrder() {
    if (cart.length === 0 || !customerName.trim() || !customerPhone.trim()) return
    setPlacing(true)
    try {
      const res = await fetch('/api/orders', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          customerName: customerName.trim(),
          customerPhone: customerPhone.trim(),
          promoCode: promo?.isValid ? promoCode : undefined,
          items: cart.map(i => ({ productId: i.product.id, quantity: i.quantity })),
        }),
      })
      if (res.ok) {
        setConfirmedOrder(await res.json() as OrderResponse)
      } else {
        const err = await res.json()
        showToast(err.message ?? 'Помилка при оформленні замовлення', 'error')
      }
    } catch {
      showToast('Помилка мережі', 'error')
    } finally {
      setPlacing(false)
    }
  }

  function resetAfterOrder() {
    setCart([])
    setPromo(null)
    setPromoCode('')
    setCustomerName('')
    setCustomerPhone('')
    setConfirmedOrder(null)
  }

  return (
    <div className="min-h-screen bg-stone-50">
      {/* Header */}
      <header className="bg-white border-b border-stone-100 sticky top-0 z-40">
        <div className="max-w-7xl mx-auto px-6 py-3 flex items-center justify-between">
          <div className="flex items-center gap-2.5">
            <span className="text-2xl">🥐</span>
            <div>
              <p className="font-bold text-stone-800 leading-tight">Bakery</p>
              <p className="text-stone-400 text-xs">Пекарня · Свіжа випічка щодня</p>
            </div>
          </div>
          <div className="flex items-center gap-6">
            <span className="text-stone-500 text-sm">08:00 – 21:00</span>
            <Link
              to="/dashboard"
              className="text-stone-500 hover:text-stone-800 text-sm font-medium transition-colors"
            >
              Для персоналу →
            </Link>
          </div>
        </div>
      </header>

      {/* Hero banner */}
      <div className="w-full h-52 overflow-hidden relative">
        <img
          src={HERO_URL}
          alt="Bakery"
          className="w-full h-full object-cover"
        />
        <div className="absolute inset-0 bg-gradient-to-b from-transparent to-stone-50/60" />
      </div>

      {/* 3-column layout */}
      <div className="max-w-7xl mx-auto px-6 py-6 flex gap-8 items-start">

        {/* Left sidebar: nav */}
        <aside className="w-44 shrink-0 sticky top-24">
          <p className="text-stone-400 text-xs font-semibold uppercase tracking-wider mb-3">Меню</p>
          <nav className="space-y-1">
            <button className="w-full text-left px-3 py-2 rounded-xl bg-amber-50 text-amber-700 font-bold text-sm">
              Усі страви
            </button>
          </nav>
          <div className="mt-6 space-y-2 text-stone-400 text-xs">
            <div className="flex items-center gap-2">
              <span>🕐</span>
              <span>08:00 – 21:00</span>
            </div>
            <div className="flex items-center gap-2">
              <span>📍</span>
              <span>вул. Хлібна, 1</span>
            </div>
          </div>
        </aside>

        {/* Center: product list */}
        <main className="flex-1 min-w-0 bg-white rounded-2xl shadow-sm border border-stone-100 px-6 py-2">
          <div className="py-4 border-b border-stone-100 mb-2">
            <h2 className="text-xl font-bold text-stone-800">Випічка</h2>
            <p className="text-stone-400 text-sm mt-0.5">Свіжоспечені щодня з натуральних інгредієнтів</p>
          </div>

          {loading ? (
            <div className="flex justify-center py-16">
              <Spinner size="lg" />
            </div>
          ) : products.length === 0 ? (
            <div className="text-center py-16 text-stone-400">
              <div className="text-5xl mb-3">🥐</div>
              <p>Наразі немає доступних страв</p>
            </div>
          ) : (
            <ProductGrid
              products={products}
              cart={cart}
              onAdd={addToCart}
              onRemove={removeFromCart}
            />
          )}
        </main>

        {/* Right: cart (always visible) */}
        <Cart
          cart={cart}
          promo={promo}
          customerName={customerName}
          customerPhone={customerPhone}
          onNameChange={setCustomerName}
          onPhoneChange={setCustomerPhone}
          onAdd={addById}
          onRemove={removeFromCart}
          onClear={() => setCart([])}
          onPlaceOrder={placeOrder}
          placing={placing}
        >
          <PromoCodeInput
            applied={promo}
            appliedCode={promoCode}
            onApplied={(result, code) => { setPromo(result); setPromoCode(code) }}
            onRemove={() => { setPromo(null); setPromoCode('') }}
          />
        </Cart>
      </div>

      <OrderConfirmModal order={confirmedOrder} onClose={resetAfterOrder} />
      <ToastContainer toasts={toasts} onDismiss={dismiss} />
    </div>
  )
}
