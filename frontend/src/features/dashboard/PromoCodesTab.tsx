import { useEffect, useState } from 'react'
import type { PromoCodeResponse } from '../../types/api'
import type { ToastType } from '../../hooks/useToast'

interface Props {
  showToast: (msg: string, type: ToastType) => void
}

export function PromoCodesTab({ showToast }: Props) {
  const [promos, setPromos] = useState<PromoCodeResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [showCreate, setShowCreate] = useState(false)
  const [saving, setSaving] = useState(false)
  const [form, setForm] = useState({
    code: '',
    discountPercent: '',
    validFrom: '',
    validTo: '',
    maxUses: '',
  })

  useEffect(() => { loadPromos() }, [])

  async function loadPromos() {
    setLoading(true)
    try {
      const res = await fetch('/api/promo-codes')
      setPromos(await res.json())
    } catch {
      showToast('Failed to load promo codes', 'error')
    } finally {
      setLoading(false)
    }
  }

  async function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const res = await fetch('/api/promo-codes', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          code: form.code.trim().toUpperCase(),
          discountPercent: parseFloat(form.discountPercent),
          validFrom: form.validFrom,
          validTo: form.validTo,
          maxUses: parseInt(form.maxUses),
        }),
      })
      if (!res.ok) {
        const err = await res.json()
        showToast(err.message ?? 'Failed to create promo', 'error')
        return
      }
      showToast('Promo code created', 'success')
      setShowCreate(false)
      setForm({ code: '', discountPercent: '', validFrom: '', validTo: '', maxUses: '' })
      await loadPromos()
    } catch {
      showToast('Network error', 'error')
    } finally {
      setSaving(false)
    }
  }

  async function handleDelete(id: string, code: string) {
    if (!confirm(`Delete promo code "${code}"?`)) return
    const res = await fetch(`/api/promo-codes/${id}`, { method: 'DELETE' })
    if (res.ok) {
      showToast('Promo code deleted', 'info')
      await loadPromos()
    } else {
      const err = await res.json()
      showToast(err.message ?? 'Cannot delete (in use)', 'error')
    }
  }

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <h3 className="font-semibold text-stone-700">{promos.length} promo code{promos.length !== 1 ? 's' : ''}</h3>
        {!showCreate && (
          <button
            onClick={() => setShowCreate(true)}
            className="bg-amber-500 hover:bg-amber-600 text-white px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
          >
            + New Promo
          </button>
        )}
      </div>

      {showCreate && (
        <form onSubmit={handleCreate} className="bg-white rounded-2xl border border-stone-100 p-5 space-y-4">
          <h4 className="font-semibold text-stone-800">New Promo Code</h4>
          <div className="grid grid-cols-2 gap-3">
            <div className="col-span-2">
              <label className="text-xs text-stone-500 font-medium mb-1 block">Code *</label>
              <input
                required value={form.code}
                onChange={e => setForm(f => ({ ...f, code: e.target.value.toUpperCase() }))}
                placeholder="SAVE10"
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm font-mono uppercase"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Discount % *</label>
              <input
                required type="number" min="1" max="100" step="0.01"
                value={form.discountPercent}
                onChange={e => setForm(f => ({ ...f, discountPercent: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Max uses *</label>
              <input
                required type="number" min="1"
                value={form.maxUses}
                onChange={e => setForm(f => ({ ...f, maxUses: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Valid from *</label>
              <input
                required type="date"
                value={form.validFrom}
                onChange={e => setForm(f => ({ ...f, validFrom: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
            </div>
            <div>
              <label className="text-xs text-stone-500 font-medium mb-1 block">Valid to *</label>
              <input
                required type="date"
                value={form.validTo}
                onChange={e => setForm(f => ({ ...f, validTo: e.target.value }))}
                className="w-full px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm"
              />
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
          {[...Array(3)].map((_, i) => <div key={i} className="h-14 bg-stone-100 rounded-xl animate-pulse" />)}
        </div>
      ) : (
        <div className="bg-white rounded-2xl border border-stone-100 overflow-hidden">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-stone-100">
                <th className="text-left px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Code</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Discount</th>
                <th className="text-center px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Valid</th>
                <th className="text-right px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Uses</th>
                <th className="text-center px-4 py-3 text-xs font-semibold text-stone-500 uppercase tracking-wide">Status</th>
                <th className="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody>
              {promos.map((promo, idx) => (
                <tr key={promo.id} className={`border-b border-stone-50 last:border-0 ${idx % 2 === 0 ? 'bg-white' : 'bg-stone-50/50'}`}>
                  <td className="px-4 py-3 font-mono font-bold text-stone-800">{promo.code}</td>
                  <td className="px-4 py-3 text-right font-semibold text-amber-600">{promo.discountPercent}%</td>
                  <td className="px-4 py-3 text-center text-stone-500 text-xs">
                    {promo.validFrom} → {promo.validTo}
                  </td>
                  <td className="px-4 py-3 text-right text-stone-600">
                    {promo.currentUses} / {promo.maxUses}
                  </td>
                  <td className="px-4 py-3 text-center">
                    <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-semibold ${promo.isActive ? 'bg-green-100 text-green-700' : 'bg-stone-100 text-stone-500'}`}>
                      {promo.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-right">
                    <button
                      onClick={() => handleDelete(promo.id, promo.code)}
                      className="text-xs text-red-500 hover:text-red-700 font-medium transition-colors"
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
              {promos.length === 0 && (
                <tr>
                  <td colSpan={6} className="px-4 py-12 text-center text-stone-400">No promo codes yet</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
