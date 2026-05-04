import { useEffect, useState } from 'react'
import type { IngredientResponse } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

export function IngredientsTab({ showToast }: Props) {
  const [ingredients, setIngredients] = useState<IngredientResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [showCreate, setShowCreate] = useState(false)
  const [showSupply, setShowSupply] = useState(false)
  const [saving, setSaving] = useState(false)

  const [createForm, setCreateForm] = useState({ name: '', unit: 'g', stockQuantity: '', minStock: '', pricePerUnit: '' })
  const [supplyItems, setSupplyItems] = useState<{ ingredientId: string; quantity: string }[]>([{ ingredientId: '', quantity: '' }])

  useEffect(() => { loadIngredients() }, [])

  async function loadIngredients() {
    setLoading(true)
    try {
      const res = await fetch('/api/ingredients')
      setIngredients(await res.json())
    } catch {
      showToast('Failed to load ingredients', 'error')
    } finally {
      setLoading(false)
    }
  }

  async function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const res = await fetch('/api/ingredients', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          name: createForm.name,
          unit: createForm.unit,
          stockQuantity: parseFloat(createForm.stockQuantity),
          minStock: parseFloat(createForm.minStock),
          pricePerUnit: parseFloat(createForm.pricePerUnit),
        }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Failed to create', 'error')
        return
      }
      showToast('Ingredient created', 'success')
      setShowCreate(false)
      setCreateForm({ name: '', unit: 'g', stockQuantity: '', minStock: '', pricePerUnit: '' })
      await loadIngredients()
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  async function handleSupply(e: React.FormEvent) {
    e.preventDefault()
    const valid = supplyItems.filter(i => i.ingredientId && parseFloat(i.quantity) > 0)
    if (valid.length === 0) { showToast('Add at least one item', 'error'); return }
    setSaving(true)
    try {
      const res = await fetch('/api/inventory/supply', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          items: valid.map(i => ({ ingredientId: i.ingredientId, quantity: parseFloat(i.quantity) })),
        }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Supply failed', 'error')
        return
      }
      showToast('Stock supplied successfully', 'success')
      setShowSupply(false)
      setSupplyItems([{ ingredientId: '', quantity: '' }])
      await loadIngredients()
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  const lowStock = ingredients.filter(i => i.stockQuantity < i.minStock)

  return (
    <div className="space-y-5">
      {lowStock.length > 0 && (
        <div className="bg-red-50 border border-red-200 rounded-2xl p-4 flex items-start gap-3">
          <span className="text-2xl">⚠️</span>
          <div>
            <p className="font-semibold text-red-700 text-sm">Low stock alert</p>
            <p className="text-red-600 text-sm mt-0.5">
              {lowStock.map(i => i.name).join(', ')} below minimum levels
            </p>
          </div>
        </div>
      )}

      <div className="flex gap-2">
        <button
          onClick={() => setShowSupply(!showSupply)}
          className="bg-amber-500 hover:bg-amber-600 text-white px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
        >
          + Supply Stock
        </button>
        <button
          onClick={() => setShowCreate(!showCreate)}
          className="bg-white hover:bg-stone-50 border border-stone-200 text-stone-700 px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
        >
          + New Ingredient
        </button>
      </div>

      {showSupply && (
        <form onSubmit={handleSupply} className="bg-white rounded-2xl border border-stone-100 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">Supply Stock</h4>
          {supplyItems.map((item, idx) => (
            <div key={idx} className="flex gap-3 items-end">
              <div className="flex-1">
                <label className="text-xs text-stone-500 mb-1 block">Ingredient</label>
                <select
                  value={item.ingredientId}
                  onChange={e => {
                    const copy = [...supplyItems]
                    copy[idx] = { ...copy[idx], ingredientId: e.target.value }
                    setSupplyItems(copy)
                  }}
                  className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
                >
                  <option value="">Select…</option>
                  {ingredients.map(i => (
                    <option key={i.id} value={i.id}>{i.name} ({i.unit})</option>
                  ))}
                </select>
              </div>
              <div className="w-32">
                <label className="text-xs text-stone-500 mb-1 block">Quantity</label>
                <input
                  type="number" min="0.01" step="any"
                  value={item.quantity}
                  onChange={e => {
                    const copy = [...supplyItems]
                    copy[idx] = { ...copy[idx], quantity: e.target.value }
                    setSupplyItems(copy)
                  }}
                  className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
                />
              </div>
              {supplyItems.length > 1 && (
                <button
                  type="button"
                  onClick={() => setSupplyItems(items => items.filter((_, i) => i !== idx))}
                  className="pb-2 text-stone-400 hover:text-red-500 transition-colors"
                >
                  ✕
                </button>
              )}
            </div>
          ))}
          <button
            type="button"
            onClick={() => setSupplyItems(items => [...items, { ingredientId: '', quantity: '' }])}
            className="text-amber-600 hover:text-amber-700 text-sm font-medium transition-colors"
          >
            + Add another
          </button>
          <div className="flex gap-2 pt-1">
            <button type="submit" disabled={saving} className="bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white px-5 py-2 rounded-xl text-sm font-semibold transition-colors">
              {saving ? 'Supplying...' : 'Confirm Supply'}
            </button>
            <button type="button" onClick={() => setShowSupply(false)} className="px-5 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors">
              Cancel
            </button>
          </div>
        </form>
      )}

      {showCreate && (
        <form onSubmit={handleCreate} className="bg-white rounded-2xl border border-stone-100 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">New Ingredient</h4>
          <div className="grid grid-cols-2 gap-3">
            <div className="col-span-2">
              <label className="text-xs text-stone-500 font-medium mb-1 block">Name *</label>
              <input required value={createForm.name} onChange={e => setCreateForm(f => ({ ...f, name: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Unit *</label>
              <input required value={createForm.unit} onChange={e => setCreateForm(f => ({ ...f, unit: e.target.value }))}
                placeholder="g, ml, pcs…"
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Initial stock *</label>
              <input required type="number" min="0" step="any" value={createForm.stockQuantity}
                onChange={e => setCreateForm(f => ({ ...f, stockQuantity: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Min stock *</label>
              <input required type="number" min="0" step="any" value={createForm.minStock}
                onChange={e => setCreateForm(f => ({ ...f, minStock: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Price/unit (₴) *</label>
              <input required type="number" min="0.001" step="any" value={createForm.pricePerUnit}
                onChange={e => setCreateForm(f => ({ ...f, pricePerUnit: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
          </div>
          <div className="flex gap-2">
            <button type="submit" disabled={saving} className="bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white px-5 py-2 rounded-xl text-sm font-semibold transition-colors">
              {saving ? 'Creating...' : 'Create'}
            </button>
            <button type="button" onClick={() => setShowCreate(false)} className="px-5 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors">
              Cancel
            </button>
          </div>
        </form>
      )}

      {loading ? (
        <div className="space-y-2">
          {[...Array(4)].map((_, i) => <div key={i} className="h-12 bg-stone-100 rounded-xl animate-pulse" />)}
        </div>
      ) : (
        <div className="bg-white rounded-2xl border border-stone-100 overflow-hidden">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-stone-100">
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Name</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Stock</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Min</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Price/unit</th>
              </tr>
            </thead>
            <tbody>
              {ingredients.map((ing, idx) => {
                const isLow = ing.stockQuantity < ing.minStock
                return (
                  <tr key={ing.id} className={`border-b border-stone-50 last:border-0 ${isLow ? 'bg-red-50' : idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
                    <td className="px-4 py-3 font-medium text-stone-800">
                      {ing.name}
                      {isLow && <span className="ml-2 text-red-500 text-xs font-semibold">LOW</span>}
                    </td>
                    <td className={`px-4 py-3 text-right font-semibold ${isLow ? 'text-red-600' : 'text-stone-700'}`}>
                      {ing.stockQuantity.toLocaleString()} {ing.unit}
                    </td>
                    <td className="px-4 py-3 text-right text-stone-500">
                      {ing.minStock.toLocaleString()} {ing.unit}
                    </td>
                    <td className="px-4 py-3 text-right text-stone-500">₴{ing.pricePerUnit}</td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
