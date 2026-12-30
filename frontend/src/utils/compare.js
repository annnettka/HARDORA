import { comparisonSnapshot } from '@/features/savedProducts/comparisonProduct.js'
import { useToast } from '@/composables/useToast'

import { COMPARE_KEY, readCompare, writeSavedList, toggleSavedProduct, MAX_COMPARE } from '@/features/savedProducts/storage.js'



export function isInCompare(productId) {
  return readCompare().some(x => String(x.id) === String(productId))
}

export function getCompareItems() {
  return readCompare()
}

export function clearCompare() {
  writeSavedList(COMPARE_KEY, [])
}

export function toggleCompare(product) {
  const toast = useToast()
  const result = toggleSavedProduct(COMPARE_KEY, product, comparisonSnapshot)
  if (result.removed) {
    toast.info('Товар прибрано з порівняння', product?.title || '')
  } else if (result.limited) {
    toast.warning(`Ліміт порівняння: ${MAX_COMPARE} товарів`, 'Приберіть один товар із порівняння, щоб додати новий.')
  } else {
    toast.success('Товар додано до порівняння', `Зараз у порівнянні: ${result.count} із ${MAX_COMPARE}`)
  }
  return result
}
