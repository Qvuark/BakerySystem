import { useEffect, useRef, useState } from 'react'
import type { IngredientResponse, ProductCostResponse, ProductResponse, RecipeItemResponse } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

interface ProductForm {
  name: string
  description: string
  price: string
  prepTimeMinutes: string
  isAvailable: boolean
}

const emptyForm: ProductForm = { name: '', description: '', price: '', prepTimeMinutes: '15', isAvailable: true }

export function ProductsTab({ showToast }: Props) {
  const [products, setProducts] = useState<ProductResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [showCreate, setShowCreate] = useState(false)
  const [editingId, setEditingId] = useState<string | null>(null)
  const [form, setForm] = useState<ProductForm>(emptyForm)
  const [saving, setSaving] = useState(false)
  const [uploadingId, setUploadingId] = useState<string | null>(null)
  const fileInputRef = useRef<HTMLInputElement>(null)
  const uploadTargetId = useRef<string | null>(null)

  const [availableIngredients, setAvailableIngredients] = useState<IngredientResponse[]>([])
  const [emptyRecipeIds, setEmptyRecipeIds] = useState<Set<string>>(new Set())

  const [recipeModal, setRecipeModal] = useState<{ productId: string; productName: string } | null>(null)
  const [recipe, setRecipe] = useState<RecipeItemResponse[]>([])
  const [recipeLoading, setRecipeLoading] = useState(false)
  const [addIngId, setAddIngId] = useState('')
  const [addQty, setAddQty] = useState('')
  const [addingToRecipe, setAddingToRecipe] = useState(false)

  const [costModal, setCostModal] = useState<ProductCostResponse | null>(null)

  useEffect(() => {
    loadProducts()
    fetch('/api/ingredients').then(r => r.json()).then(setAvailableIngredients).catch(() => {})
  }, [])

  async function loadProducts() {
    setLoading(true)
    try {
      const res = await fetch('/api/products')
      setProducts(await res.json())
    } catch {
      showToast('Failed to load products', 'error')
    } finally {
      setLoading(false)
    }
  }

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setSaving(true)
    const body = {
      name: form.name,
      description: form.description || undefined,
      price: parseFloat(form.price),
      prepTimeMinutes: parseInt(form.prepTimeMinutes),
      isAvailable: form.isAvailable,
    }
    try {
      const url = editingId ? `/api/products/${editingId}` : '/api/products'
      const method = editingId ? 'PUT' : 'POST'
      const res = await fetch(url, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Failed to save', 'error')
        return
      }
      const saved: ProductResponse = await res.json()
      showToast(editingId ? 'Product updated' : 'Product created', 'success')
      const wasCreate = !editingId
      setShowCreate(false)
      setEditingId(null)
      setForm(emptyForm)
      await loadProducts()
      if (wasCreate) openRecipe(saved)
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  async function handleDelete(id: string) {
    if (!confirm('Archive this product?')) return
    const res = await fetch(`/api/products/${id}`, { method: 'DELETE' })
    if (res.ok) {
      showToast('Product archived', 'info')
      await loadProducts()
    } else {
      showToast('Failed to archive', 'error')
    }
  }

  function startEdit(product: ProductResponse) {
    setEditingId(product.id)
    setForm({
      name: product.name,
      description: product.description ?? '',
      price: product.price.toString(),
      prepTimeMinutes: product.prepTimeMinutes.toString(),
      isAvailable: product.isAvailable,
    })
    setShowCreate(true)
  }

  function triggerUpload(productId: string) {
    uploadTargetId.current = productId
    fileInputRef.current?.click()
  }

  async function handleFileChange(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    const id = uploadTargetId.current
    if (!file || !id) return
    e.target.value = ''
    setUploadingId(id)
    const fd = new FormData()
    fd.append('file', file)
    try {
      const res = await fetch(`/api/products/${id}/image`, { method: 'POST', body: fd })
      if (res.ok) {
        showToast('Image uploaded', 'success')
        await loadProducts()
      } else {
        const err = await res.json()
        showToast(err.message ?? 'Upload failed', 'error')
      }
    } catch {
      showToast('Upload failed', 'error')
    } finally {
      setUploadingId(null)
    }
  }

  async function openRecipe(product: ProductResponse) {
    setRecipeModal({ productId: product.id, productName: product.name })
    setRecipeLoading(true)
    setAddIngId('')
    setAddQty('')
    try {
      const res = await fetch(`/api/products/${product.id}/ingredients`)
      const items: RecipeItemResponse[] = await res.json()
      setRecipe(items)
      if (items.length === 0) {
        setEmptyRecipeIds(prev => new Set([...prev, product.id]))
      } else {
        setEmptyRecipeIds(prev => { const s = new Set(prev); s.delete(product.id); return s })
      }
    } catch {
      showToast('Failed to load recipe', 'error')
    } finally {
      setRecipeLoading(false)
    }
  }

  async function handleAddToRecipe(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (!recipeModal || !addIngId || !addQty) return
    setAddingToRecipe(true)
    try {
      const res = await fetch(`/api/products/${recipeModal.productId}/ingredients`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ingredientId: addIngId, quantity: parseFloat(addQty) }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Failed to add ingredient', 'error')
        return
      }
      const updated: RecipeItemResponse[] = await fetch(`/api/products/${recipeModal.productId}/ingredients`).then(r => r.json())
      setRecipe(updated)
      setEmptyRecipeIds(prev => { const s = new Set(prev); s.delete(recipeModal.productId); return s })
      setAddIngId('')
      setAddQty('')
      showToast('Ingredient added to recipe', 'success')
    } catch {
      showToast('Network error', 'error')
    } finally {
      setAddingToRecipe(false)
    }
  }

  async function handleRemoveFromRecipe(ingredientId: string) {
    if (!recipeModal) return
    const res = await fetch(`/api/products/${recipeModal.productId}/ingredients/${ingredientId}`, { method: 'DELETE' })
    if (res.ok) {
      const updated = recipe.filter(r => r.ingredientId !== ingredientId)
      setRecipe(updated)
      if (updated.length === 0 && recipeModal) {
        setEmptyRecipeIds(prev => new Set([...prev, recipeModal.productId]))
      }
      showToast('Ingredient removed', 'info')
    } else {
      showToast('Failed to remove ingredient', 'error')
    }
  }

  async function openCost(product: ProductResponse) {
    try {
      const res = await fetch(`/api/products/${product.id}/cost`)
      if (res.ok) setCostModal(await res.json())
      else showToast('Failed to load cost', 'error')
    } catch {
      showToast('Network error', 'error')
    }
  }

  return (
    <div className="space-y-6">
      <input ref={fileInputRef} type="file" accept="image/*" className="hidden" onChange={handleFileChange} />

      <div className="flex items-center justify-between">
        <h3 className="font-semibold text-stone-700">
          {products.length} product{products.length !== 1 ? 's' : ''}
        </h3>
        {!showCreate && (
          <button
            onClick={() => { setShowCreate(true); setEditingId(null); setForm(emptyForm) }}
            className="bg-amber-500 hover:bg-amber-600 text-white px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
          >
            + New Product
          </button>
        )}
      </div>

      {showCreate && (
        <form onSubmit={handleSubmit} className="bg-white rounded-2xl border border-stone-100 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">{editingId ? 'Edit Product' : 'New Product'}</h4>
          <div className="grid grid-cols-2 gap-4">
            <div className="col-span-2">
              <label className="text-xs text-stone-500 font-medium mb-1 block">Name *</label>
              <input
                required
                value={form.name}
                onChange={e => setForm(f => ({ ...f, name: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div className="col-span-2">
              <label className="text-xs text-stone-500 font-medium mb-1 block">Description</label>
              <input
                value={form.description}
                onChange={e => setForm(f => ({ ...f, description: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Price (₴) *</label>
              <input
                required type="number" min="0.01" step="0.01"
                value={form.price}
                onChange={e => setForm(f => ({ ...f, price: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Prep time (min) *</label>
              <input
                required type="number" min="1" max="180"
                value={form.prepTimeMinutes}
                onChange={e => setForm(f => ({ ...f, prepTimeMinutes: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div className="col-span-2 flex items-center gap-2">
              <input
                type="checkbox"
                id="isAvailable"
                checked={form.isAvailable}
                onChange={e => setForm(f => ({ ...f, isAvailable: e.target.checked }))}
                className="rounded"
              />
              <label htmlFor="isAvailable" className="text-sm text-stone-700">Available for ordering</label>
            </div>
          </div>
          <div className="flex gap-2 pt-1">
            <button
              type="submit"
              disabled={saving}
              className="bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white px-5 py-2 rounded-xl text-sm font-semibold transition-colors"
            >
              {saving ? 'Saving...' : editingId ? 'Save Changes' : 'Create'}
            </button>
            <button
              type="button"
              onClick={() => { setShowCreate(false); setEditingId(null); setForm(emptyForm) }}
              className="px-5 py-2 rounded-xl border border-stone-200 hover:bg-stone-50 text-stone-600 text-sm transition-colors"
            >
              Cancel
            </button>
          </div>
        </form>
      )}

      {loading ? (
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
          {[...Array(6)].map((_, i) => (
            <div key={i} className="bg-white rounded-2xl border border-stone-100 h-60 animate-pulse" />
          ))}
        </div>
      ) : (
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
          {products.map(product => (
            <div key={product.id} className={`bg-white rounded-2xl border overflow-hidden ${product.isArchived ? 'opacity-50 border-stone-100' : 'border-stone-100'}`}>
              <div className="aspect-square bg-gradient-to-br from-amber-50 to-orange-100 relative overflow-hidden">
                {product.imageUrl
                  ? <img src={product.imageUrl} alt={product.name} className="w-full h-full object-cover" />
                  : <div className="w-full h-full flex items-center justify-center text-4xl">🥐</div>}
                {!product.isAvailable && !product.isArchived && (
                  <div className="absolute top-2 left-2 bg-stone-800 text-white text-xs px-2 py-0.5 rounded-full">
                    Unavailable
                  </div>
                )}
                {product.isArchived && (
                  <div className="absolute top-2 left-2 bg-red-600 text-white text-xs px-2 py-0.5 rounded-full">
                    Archived
                  </div>
                )}
              </div>
              <div className="p-3">
                <p className="font-semibold text-stone-800 text-sm truncate">{product.name}</p>
                <div className="flex items-center gap-1.5">
                  <p className="text-amber-600 font-bold text-sm">₴{product.price.toFixed(0)}</p>
                  {emptyRecipeIds.has(product.id) && (
                    <span className="text-xs text-orange-500 font-semibold" title="No recipe defined">⚠ No recipe</span>
                  )}
                </div>
                <div className="flex gap-1 mt-2 flex-wrap">
                  <button
                    onClick={() => startEdit(product)}
                    className="text-xs px-2 py-1 bg-stone-100 hover:bg-stone-200 rounded-lg text-stone-700 transition-colors"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => openRecipe(product)}
                    className="text-xs px-2 py-1 bg-blue-50 hover:bg-blue-100 rounded-lg text-blue-700 transition-colors"
                  >
                    Recipe
                  </button>
                  <button
                    onClick={() => openCost(product)}
                    className="text-xs px-2 py-1 bg-green-50 hover:bg-green-100 rounded-lg text-green-700 transition-colors"
                  >
                    Cost
                  </button>
                  <button
                    disabled={uploadingId === product.id}
                    onClick={() => triggerUpload(product.id)}
                    className="text-xs px-2 py-1 bg-amber-50 hover:bg-amber-100 rounded-lg text-amber-700 transition-colors disabled:opacity-50"
                  >
                    {uploadingId === product.id ? '...' : '📷'}
                  </button>
                  {!product.isArchived && (
                    <button
                      onClick={() => handleDelete(product.id)}
                      className="text-xs px-2 py-1 bg-red-50 hover:bg-red-100 rounded-lg text-red-600 transition-colors"
                    >
                      Archive
                    </button>
                  )}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Recipe modal */}
      {recipeModal && (
        <div
          className="fixed inset-0 bg-stone-900/60 backdrop-blur-sm flex items-center justify-center z-50 p-4"
          onClick={() => setRecipeModal(null)}
        >
          <div
            className="bg-white rounded-3xl p-6 w-full max-w-md shadow-2xl max-h-[80vh] flex flex-col"
            onClick={e => e.stopPropagation()}
          >
            <div className="flex items-center justify-between mb-4">
              <h3 className="font-bold text-stone-800 text-lg">Recipe: {recipeModal.productName}</h3>
              <button onClick={() => setRecipeModal(null)} className="text-stone-400 hover:text-stone-600 text-xl leading-none">✕</button>
            </div>

            <div className="flex-1 overflow-y-auto space-y-2 mb-4">
              {recipeLoading ? (
                [...Array(3)].map((_, i) => <div key={i} className="h-10 bg-stone-100 rounded-xl animate-pulse" />)
              ) : recipe.length === 0 ? (
                <p className="text-stone-400 text-sm text-center py-6">No ingredients yet</p>
              ) : (
                recipe.map(item => (
                  <div key={item.ingredientId} className="flex items-center justify-between bg-stone-50 rounded-xl px-3 py-2.5">
                    <span className="text-sm font-medium text-stone-800">{item.ingredientName}</span>
                    <div className="flex items-center gap-3">
                      <span className="text-sm text-stone-500">{item.quantity} {item.unit}</span>
                      <button
                        onClick={() => handleRemoveFromRecipe(item.ingredientId)}
                        className="text-xs text-red-400 hover:text-red-600 font-medium transition-colors"
                      >
                        Remove
                      </button>
                    </div>
                  </div>
                ))
              )}
            </div>

            <form onSubmit={handleAddToRecipe} className="border-t border-stone-100 pt-4">
              <p className="text-xs font-semibold text-stone-500 uppercase tracking-wide mb-2">Add ingredient</p>
              <div className="flex gap-2">
                <select
                  value={addIngId}
                  onChange={e => setAddIngId(e.target.value)}
                  className="flex-1 px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
                >
                  <option value="">Select…</option>
                  {availableIngredients.map(ing => (
                    <option key={ing.id} value={ing.id}>{ing.name} ({ing.unit})</option>
                  ))}
                </select>
                <input
                  type="number" min="0.001" step="any"
                  placeholder="Qty"
                  value={addQty}
                  onChange={e => setAddQty(e.target.value)}
                  className="w-20 px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
                />
                <button
                  type="submit"
                  disabled={addingToRecipe || !addIngId || !addQty}
                  className="bg-amber-500 hover:bg-amber-600 disabled:opacity-50 text-white px-3 py-2 rounded-xl text-sm font-semibold transition-colors"
                >
                  {addingToRecipe ? '…' : 'Add'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Cost modal */}
      {costModal && (
        <div
          className="fixed inset-0 bg-stone-900/60 backdrop-blur-sm flex items-center justify-center z-50 p-4"
          onClick={() => setCostModal(null)}
        >
          <div
            className="bg-white rounded-3xl p-6 w-full max-w-md shadow-2xl"
            onClick={e => e.stopPropagation()}
          >
            <div className="flex items-center justify-between mb-4">
              <h3 className="font-bold text-stone-800 text-lg">Cost: {costModal.productName}</h3>
              <button onClick={() => setCostModal(null)} className="text-stone-400 hover:text-stone-600 text-xl leading-none">✕</button>
            </div>

            {costModal.items.length === 0 ? (
              <p className="text-stone-400 text-sm text-center py-6">No recipe defined yet</p>
            ) : (
              <div className="space-y-1 mb-4">
                {costModal.items.map(item => (
                  <div key={item.ingredientName} className="flex items-center justify-between text-sm py-2 border-b border-stone-50 last:border-0">
                    <div>
                      <span className="font-medium text-stone-800">{item.ingredientName}</span>
                      <span className="text-stone-400 text-xs ml-2">{item.quantity} {item.unit} × ₴{item.pricePerUnit}</span>
                    </div>
                    <span className="text-stone-600 font-medium">₴{item.totalCost.toFixed(2)}</span>
                  </div>
                ))}
              </div>
            )}

            <div className="flex justify-between items-center font-bold text-stone-800 border-t border-stone-100 pt-3">
              <span>Total cost price</span>
              <span className="text-amber-600">₴{costModal.costPrice.toFixed(2)}</span>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
