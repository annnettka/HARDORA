function norm(s) {
  return String(s || '')
    .toLowerCase()
    .replace(/\s+/g, '')
    .replace(/[._-]+/g, '')
}

function isPrimitiveValue(v) {
  return (
    typeof v === 'string' ||
    typeof v === 'number' ||
    typeof v === 'boolean'
  )
}

function normalizeDisplayValue(v) {
  if (v == null) return ''
  if (Array.isArray(v)) return v.filter(Boolean).join(', ')
  if (isPrimitiveValue(v)) return String(v)
  return ''
}

function pickFromObject(obj, patterns) {
  if (!obj || typeof obj !== 'object' || Array.isArray(obj)) return ''

  const keys = Object.keys(obj)
  for (const k of keys) {
    const nk = norm(k)
    if (!patterns.some(p => nk.includes(p))) continue

    const raw = obj[k]
    const value = normalizeDisplayValue(raw)
    if (value) return value
  }

  return ''
}

function pickFromSpecs(specs, patterns) {
  if (!specs) return ''

  if (Array.isArray(specs)) {
    for (const it of specs) {
      const label = norm(it?.key ?? it?.name ?? it?.title ?? it?.label ?? '')
      const raw = it?.value ?? it?.val ?? it?.v ?? ''
      if (!patterns.some(p => label.includes(p))) continue

      const value = normalizeDisplayValue(raw)
      if (value) return value
    }
    return ''
  }

  return pickFromObject(specs, patterns)
}

function pickValue(p, patterns) {
  const direct = pickFromObject(p, patterns)
  if (direct) return direct

  return (
    pickFromSpecs(p.specs, patterns) ||
    pickFromSpecs(p.features, patterns) ||
    pickFromSpecs(p.attributes, patterns) ||
    ''
  )
}

export function manufacturerText(p, peripheral = false) {
  p = p || {}
  const patterns = peripheral
    ? ['manufacturer', 'manufacturername', 'brand', 'brandname', 'vendor', 'vendorname', 'producer', 'trademark', 'tm', 'марка', 'торговамарка', 'вироб', 'виробник', 'бренд']
    : ['manufacturer', 'brand', 'vendor', 'вироб', 'бренд']
  return pickValue(p, patterns) ||
    (Array.isArray(p.brands) && p.brands.length ? String(p.brands[0]) : '') ||
    (Array.isArray(p.Brands) && p.Brands.length ? String(p.Brands[0]) : '') ||
    (typeof p.brand === 'string' ? p.brand : '') || (typeof p.Brand === 'string' ? p.Brand : '') ||
    (typeof p.manufacturer === 'string' ? p.manufacturer : '') || (typeof p.Manufacturer === 'string' ? p.Manufacturer : '') || '—'
}
