import { readStoredValue } from '../../../shared/browserStorage.js'
export const FAVORITES_KEY = 'hardora:favorites'
export const COMPARE_KEY = 'hardora:compare'
export const MAX_COMPARE = 6
const fallback = new Map()

export function readList(key) {
  if (fallback.has(key)) return fallback.get(key)
  try {
    const parsed = JSON.parse(readStoredValue(localStorage, key) || '[]')
    return Array.isArray(parsed) ? parsed.filter(item => item?.id != null) : []
  } catch {
    return []
  }
}

export function writeSavedList(key, items) {
  try { localStorage.setItem(key, JSON.stringify(items)); fallback.delete(key) }
  catch { fallback.set(key, items) } // Same-tab functionality remains available; no persistence promise.
  window.dispatchEvent(new CustomEvent(key === COMPARE_KEY ? 'compare-changed' : 'favorites-changed'))
}

export function toggleSavedProduct(key, product, normalize = item => item) {
  const items = readList(key)
  const id = String(product.id)
  const removed = items.some(item => String(item.id) === id)
  const limited = !removed && key === COMPARE_KEY && items.length >= MAX_COMPARE
  if (limited) return { added: false, removed, limited, items, count: items.length }
  const next = removed ? items.filter(item => String(item.id) !== id) : [normalize(product), ...items]
  writeSavedList(key, next)
  return { added: !removed, removed, limited, items: next, count: next.length }
}

export const readFavorites = () => readList(FAVORITES_KEY)
export const readCompare = () => readList(COMPARE_KEY)
