import { useEffect, useState } from 'react'
import type { IngredientResponse, SupplyResponse } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

interface IngredientForm {
  name: string
  unit: string
  stockQuantity: string
  minStock: string
  pricePerUnit: string
}

const emptyForm: IngredientForm = { name: '', unit: 'g', stockQuantity: '', minStock: '', pricePerUnit: '' }

export function IngredientsTab({ showToast }: Props) {
  const [ingredients, setIngredients] = useState<IngredientResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [supplyResult, setSupplyResult] = useState<SupplyResponse | null>(null)
  const [showCreate, setShowCreate] = useState(false)
  const [editingIngredient, setEditingIngredient] = useState<IngredientResponse | null>(null)
  const [showSupply, setShowSupply] = useState(false)
  const [saving, setSaving] = useState(false)
  const [createForm, setCreateForm] = useState<IngredientForm>(emptyForm)
  const [editForm, setEditForm] = useState<IngredientForm>(emptyForm)
  const [supplyItems, setSupplyItems] = useState<{ ingredientId: string; quantity: string; note: string }[]>([
    { ingredientId: '', quantity: '', note: '' },
  ])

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

  async function handleCreate(e: React.FormEvent<HTMLFormElement>) {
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
      setCreateForm(emptyForm)
      await loadIngredients()
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  async function handleUpdate(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (!editingIngredient) return
    setSaving(true)
    try {
      const res = await fetch(`/api/ingredients/${editingIngredient.id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          name: editForm.name,
          unit: editForm.unit,
          stockQuantity: parseFloat(editForm.stockQuantity),
          minStock: parseFloat(editForm.minStock),
          pricePerUnit: parseFloat(editForm.pricePerUnit),
        }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Failed to update', 'error')
        return
      }
      showToast('Ingredient updated', 'success')
      setEditingIngredient(null)
      await loadIngredients()
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  function startEdit(ing: IngredientResponse) {
    setEditingIngredient(ing)
    setEditForm({
      name: ing.name,
      unit: ing.unit,
      stockQuantity: ing.stockQuantity.toString(),
      minStock: ing.minStock.toString(),
      pricePerUnit: ing.pricePerUnit.toString(),
    })
    setShowCreate(false)
    setShowSupply(false)
  }

  async function handleSupply(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault()
    const valid = supplyItems.filter(i => i.ingredientId && parseFloat(i.quantity) > 0)
    if (valid.length === 0) { showToast('Add at least one item', 'error'); return }
    setSaving(true)
    try {
      const res = await fetch('/api/inventory/supply', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          items: valid.map(i => ({
            ingredientId: i.ingredientId,
            quantity: parseFloat(i.quantity),
            ...(i.note.trim() ? { note: i.note.trim() } : {}),
          })),
        }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Supply failed', 'error')
        return
      }
      const result: SupplyResponse = await res.json()
      setSupplyResult(result)
      setShowSupply(false)
      setSupplyItems([{ ingredientId: '', quantity: '', note: '' }])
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
          onClick={() => { setShowSupply(!showSupply); setShowCreate(false); setEditingIngredient(null) }}
          className="bg-amber-500 hover:bg-amber-600 text-white px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
        >
          + Supply Stock
        </button>
        <button
          onClick={() => { setShowCreate(!showCreate); setShowSupply(false); setEditingIngredient(null) }}
          className="bg-white hover:bg-stone-50 border border-stone-200 text-stone-700 px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
        >
          + New Ingredient
        </button>
      </div>

      {/* Supply result */}
      {supplyResult && (
        <div className="bg-green-50 border border-green-200 rounded-2xl p-4">
          <div className="flex items-center justify-between mb-3">
            <p className="font-semibold text-green-700 text-sm">Supply completed</p>
            <button onClick={() => setSupplyResult(null)} className="text-green-400 hover:text-green-600 text-xs transition-colors">✕</button>
          </div>
          <table className="w-full text-xs">
            <thead>
              <tr className="text-green-600 font-semibold">
                <th className="text-left pb-1.5">Ingredient</th>
                <th className="text-right pb-1.5">Before</th>
                <th className="text-right pb-1.5">Added</th>
                <th className="text-right pb-1.5">After</th>
              </tr>
            </thead>
            <tbody>
              {supplyResult.items.map(item => (
                <tr key={item.ingredientId} className="text-green-800">
                  <td className="py-0.5">{item.name}</td>
                  <td className="text-right text-green-600">{item.stockBefore.toLocaleString()}</td>
                  <td className="text-right font-semibold text-green-600">+{(item.stockAfter - item.stockBefore).toLocaleString()}</td>
                  <td className="text-right font-bold">{item.stockAfter.toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Supply form */}
      {showSupply && (
        <form onSubmit={handleSupply} className="bg-white rounded-2xl border border-stone-100 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">Supply Stock</h4>
          {supplyItems.map((item, idx) => (
            <div key={idx} className="grid grid-cols-[1fr_7rem_1fr_auto] gap-3 items-end">
              <div>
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
              <div>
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
              <div>
                <label className="text-xs text-stone-500 mb-1 block">Note (optional)</label>
                <input
                  type="text"
                  value={item.note}
                  placeholder="Delivery #123…"
                  onChange={e => {
                    const copy = [...supplyItems]
                    copy[idx] = { ...copy[idx], note: e.target.value }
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
            onClick={() => setSupplyItems(items => [...items, { ingredientId: '', quantity: '', note: '' }])}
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

      {/* Create form */}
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
              <input required type="number" min="0.01" step="any" value={createForm.stockQuantity}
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
            <button type="button" onClick={() => { setShowCreate(false); setCreateForm(emptyForm) }} className="px-5 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors">
              Cancel
            </button>
          </div>
        </form>
      )}

      {/* Edit form */}
      {editingIngredient && (
        <form onSubmit={handleUpdate} className="bg-white rounded-2xl border border-amber-200 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">Edit: {editingIngredient.name}</h4>
          <div className="grid grid-cols-2 gap-3">
            <div className="col-span-2">
              <label className="text-xs text-stone-500 font-medium mb-1 block">Name *</label>
              <input required value={editForm.name} onChange={e => setEditForm(f => ({ ...f, name: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Unit *</label>
              <input required value={editForm.unit} onChange={e => setEditForm(f => ({ ...f, unit: e.target.value }))}
                placeholder="g, ml, pcs…"
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Stock quantity *</label>
              <input required type="number" min="0.01" step="any" value={editForm.stockQuantity}
                onChange={e => setEditForm(f => ({ ...f, stockQuantity: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Min stock *</label>
              <input required type="number" min="0" step="any" value={editForm.minStock}
                onChange={e => setEditForm(f => ({ ...f, minStock: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Price/unit (₴) *</label>
              <input required type="number" min="0.001" step="any" value={editForm.pricePerUnit}
                onChange={e => setEditForm(f => ({ ...f, pricePerUnit: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm" />
            </div>
          </div>
          <div className="flex gap-2">
            <button type="submit" disabled={saving} className="bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white px-5 py-2 rounded-xl text-sm font-semibold transition-colors">
              {saving ? 'Saving...' : 'Save Changes'}
            </button>
            <button type="button" onClick={() => setEditingIngredient(null)} className="px-5 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors">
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
                <th className="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody>
              {ingredients.map((ing, idx) => {
                const isLow = ing.stockQuantity < ing.minStock
                const isEditing = editingIngredient?.id === ing.id
                return (
                  <tr key={ing.id} className={`border-b border-stone-50 last:border-0 ${isEditing ? 'bg-amber-50' : isLow ? 'bg-red-50' : idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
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
                    <td className="px-4 py-3 text-right">
                      <button
                        onClick={() => isEditing ? setEditingIngredient(null) : startEdit(ing)}
                        className={`text-xs px-2 py-1 rounded-lg transition-colors ${isEditing ? 'bg-amber-100 text-amber-700' : 'bg-stone-100 hover:bg-stone-200 text-stone-700'}`}
                      >
                        {isEditing ? 'Cancel' : 'Edit'}
                      </button>
                    </td>
                  </tr>
                )
              })}
              {ingredients.length === 0 && (
                <tr>
                  <td colSpan={5} className="px-4 py-12 text-center text-stone-400">No ingredients yet</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
