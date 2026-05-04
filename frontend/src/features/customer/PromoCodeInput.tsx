import { useState } from 'react'
import type { PromoValidationResult } from '../../types/api'

interface Props {
  applied: PromoValidationResult | null
  appliedCode: string
  onApplied: (result: PromoValidationResult, code: string) => void
  onRemove: () => void
}

export function PromoCodeInput({ applied, appliedCode, onApplied, onRemove }: Props) {
  const [code, setCode] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function handleApply() {
    const trimmed = code.trim()
    if (!trimmed) return
    setLoading(true)
    setError(null)
    try {
      const res = await fetch('/api/promo-codes/validate', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ code: trimmed }),
      })
      const data: PromoValidationResult = await res.json()
      if (data.isValid) {
        onApplied(data, trimmed)
        setCode('')
      } else {
        setError(data.errorMessage ?? data.errorCode ?? 'Invalid promo code')
      }
    } catch {
      setError('Failed to validate promo code')
    } finally {
      setLoading(false)
    }
  }

  if (applied?.isValid) {
    return (
      <div className="flex items-center gap-2 bg-green-50 border border-green-200 rounded-xl px-3 py-2">
        <span className="text-green-700 text-sm font-medium flex-1">
          🎫 {appliedCode} — {applied.discountPercent}% off
        </span>
        <button
          onClick={onRemove}
          className="text-stone-400 hover:text-stone-600 text-sm transition-colors"
        >
          ✕
        </button>
      </div>
    )
  }

  return (
    <div>
      <div className="flex gap-2">
        <input
          value={code}
          onChange={e => setCode(e.target.value.toUpperCase())}
          onKeyDown={e => e.key === 'Enter' && handleApply()}
          placeholder="Promo code"
          className="flex-1 px-3 py-2 rounded-xl border border-stone-200 focus:outline-none focus:border-amber-400 text-sm transition-colors"
        />
        <button
          onClick={handleApply}
          disabled={loading || !code.trim()}
          className="bg-stone-800 hover:bg-stone-900 disabled:opacity-50 disabled:cursor-not-allowed text-white px-4 py-2 rounded-xl text-sm font-semibold transition-colors"
        >
          {loading ? '...' : 'Apply'}
        </button>
      </div>
      {error && <p className="text-red-500 text-xs mt-1.5">{error}</p>}
    </div>
  )
}
