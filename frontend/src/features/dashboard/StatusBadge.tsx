const config: Record<string, { label: string; cls: string }> = {
  New: { label: 'New', cls: 'bg-blue-100 text-blue-700' },
  InProgress: { label: 'In Progress', cls: 'bg-amber-100 text-amber-700' },
  Ready: { label: 'Ready ✓', cls: 'bg-green-100 text-green-700' },
  Cancelled: { label: 'Cancelled', cls: 'bg-stone-100 text-stone-500' },
  AutoCancelled: { label: 'Auto-Cancelled', cls: 'bg-red-100 text-red-500' },
}

export function StatusBadge({ status }: { status: string }) {
  const c = config[status] ?? { label: status, cls: 'bg-stone-100 text-stone-600' }
  return (
    <span className={`inline-flex px-2.5 py-0.5 rounded-full text-xs font-semibold ${c.cls}`}>
      {c.label}
    </span>
  )
}
