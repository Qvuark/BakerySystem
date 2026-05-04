import { useEffect, useRef, useState } from 'react'
import type { ProductResponse } from '../../types/api'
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

  useEffect(() => {
    loadProducts()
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

  async function handleSubmit(e: React.FormEvent) {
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
      showToast(editingId ? 'Product updated' : 'Product created', 'success')
      setShowCreate(false)
      setEditingId(null)
      setForm(emptyForm)
      await loadProducts()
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
      showToast('Failed to delete', 'error')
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
                <p className="text-amber-600 font-bold text-sm">₴{product.price.toFixed(0)}</p>
                <div className="flex gap-1 mt-2 flex-wrap">
                  <button
                    onClick={() => startEdit(product)}
                    className="text-xs px-2 py-1 bg-stone-100 hover:bg-stone-200 rounded-lg text-stone-700 transition-colors"
                  >
                    Edit
                  </button>
                  <button
                    disabled={uploadingId === product.id}
                    onClick={() => triggerUpload(product.id)}
                    className="text-xs px-2 py-1 bg-amber-50 hover:bg-amber-100 rounded-lg text-amber-700 transition-colors disabled:opacity-50"
                  >
                    {uploadingId === product.id ? 'Uploading...' : '📷 Image'}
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
    </div>
  )
}
