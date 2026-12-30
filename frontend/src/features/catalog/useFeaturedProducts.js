import { onBeforeUnmount, ref, watch } from 'vue'
import API from '@/api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'

export function useFeaturedProducts(getMode, getLimit, mapProduct) {
  const items = ref([]), loading = ref(false)
  const gate = createRequestGate()
  async function load() {
    const request = gate.begin()
    loading.value = true
    try {
      const result = await API.searchProducts({
        productType: 'pc', sort: getMode() === 'top' ? 'price_desc' : 'new_desc',
        page: 1, pageSize: getLimit()
      }, { signal: request.signal })
      const rows = Array.isArray(result) ? result : result?.items ?? result?.data ?? []
      if (request.isCurrent()) items.value = rows.slice(0, getLimit()).map(mapProduct)
    } catch {
      if (request.isCurrent()) items.value = []
    } finally { if (request.isCurrent()) loading.value = false }
  }
  watch([getMode, getLimit], load, { immediate: true })
  onBeforeUnmount(() => gate.dispose())
  return { items, loading, load }
}
