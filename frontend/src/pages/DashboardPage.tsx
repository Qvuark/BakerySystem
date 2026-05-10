import { useState } from 'react'
import { Link } from 'react-router-dom'
import { OrdersTab } from '../features/dashboard/OrdersTab'
import { ProductsTab } from '../features/dashboard/ProductsTab'
import { IngredientsTab } from '../features/dashboard/IngredientsTab'
import { AuditLogTab } from '../features/dashboard/AuditLogTab'
import { PromoCodesTab } from '../features/dashboard/PromoCodesTab'
import { HistoryTab } from '../features/dashboard/HistoryTab'
import { ToastContainer } from '../components/Toast'
import { useToast } from '../hooks/useToast'

type Tab = 'orders' | 'products' | 'ingredients' | 'audit' | 'promos' | 'history'

const TABS: { id: Tab; label: string; icon: string }[] = [
  { id: 'orders', label: 'Orders', icon: '📋' },
  { id: 'products', label: 'Products', icon: '🥐' },
  { id: 'ingredients', label: 'Ingredients', icon: '🌾' },
  { id: 'audit', label: 'Audit Log', icon: '📊' },
  { id: 'promos', label: 'Promo Codes', icon: '🎫' },
  { id: 'history', label: 'History', icon: '🕓' },
]

export function DashboardPage() {
  const [activeTab, setActiveTab] = useState<Tab>('orders')
  const { toasts, showToast, dismiss } = useToast()

  return (
    <div className="min-h-screen bg-stone-50">
      <header className="bg-white border-b border-stone-100 sticky top-0 z-40">
        <div className="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <span className="text-2xl">🥐</span>
            <div>
              <h1 className="text-xl font-bold text-stone-800 leading-tight">Bakery</h1>
              <p className="text-xs text-stone-500 leading-tight">Staff Dashboard</p>
            </div>
          </div>
          <Link to="/" className="text-stone-500 hover:text-stone-800 text-sm font-medium transition-colors">
            ← Customer View
          </Link>
        </div>

        <div className="max-w-7xl mx-auto px-6 border-t border-stone-100">
          <nav className="flex gap-1 -mb-px overflow-x-auto">
            {TABS.map(tab => (
              <button
                key={tab.id}
                onClick={() => setActiveTab(tab.id)}
                className={`flex items-center gap-1.5 px-4 py-3 text-sm font-medium border-b-2 whitespace-nowrap transition-colors ${
                  activeTab === tab.id
                    ? 'border-amber-500 text-amber-600'
                    : 'border-transparent text-stone-500 hover:text-stone-800 hover:border-stone-200'
                }`}
              >
                <span>{tab.icon}</span>
                {tab.label}
              </button>
            ))}
          </nav>
        </div>
      </header>

      <main className="max-w-7xl mx-auto px-6 py-8">
        {activeTab === 'orders' && <OrdersTab showToast={showToast} />}
        {activeTab === 'products' && <ProductsTab showToast={showToast} />}
        {activeTab === 'ingredients' && <IngredientsTab showToast={showToast} />}
        {activeTab === 'audit' && <AuditLogTab showToast={showToast} />}
        {activeTab === 'promos' && <PromoCodesTab showToast={showToast} />}
        {activeTab === 'history' && <HistoryTab showToast={showToast} />}
      </main>

      <ToastContainer toasts={toasts} onDismiss={dismiss} />
    </div>
  )
}
