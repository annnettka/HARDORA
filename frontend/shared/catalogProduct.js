import { productPriceFields } from './productPricing.js'

export function catalogProductFields(product, defaultType = '') {
  const p = product ?? {}
  return {
    id: p.id ?? p.Id,
    title: p.title ?? p.Title ?? '',
    ...productPriceFields(p),
    productType: p.productType ?? p.ProductType ?? defaultType,
    partKind: p.partKind ?? p.PartKind ?? '',
    peripheralKind: p.peripheralKind ?? p.PeripheralKind ?? '',
  }
}

// Retain the existing gallery and card secondary-image policies; resolve URLs at the SPA boundary.
export function catalogMedia(product, { allowCsv = false, secondaryMode = 'gallery' } = {}) {
  const p = product ?? {}
  const images = Array.isArray(p.images) ? p.images : Array.isArray(p.Images) ? p.Images
    : allowCsv && typeof p.Images === 'string' ? p.Images.split(',').map(value => value.trim()).filter(Boolean) : []
  const main = p._img1 || p.mainImage || p.MainImage || p.image || p.Image || images[0] || ''
  const second = secondaryMode === 'card'
    ? p._img2 || p.image2 || (images.length > 1 ? images[1] : images[0] || null)
    : p._img2 || images[1] || images[0] || main || ''
  return { images, main, second }
}

export function catalogFilterValues(value) {
  const result = {}
  for (const [key, raw] of Object.entries(value || {})) {
    const values = raw instanceof Set ? Array.from(raw) : Array.isArray(raw) ? raw
      : raw != null && typeof raw !== 'object' ? [raw] : []
    const selected = values.map(item => String(item).trim()).filter(Boolean)
    if (selected.length) result[key] = selected
  }
  return result
}

export function catalogCategory(value) {
  return String(value || '').replace(/[`´ʼ‘’]/g, "'").trim()
}
