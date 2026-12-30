import { onBeforeUnmount, ref, watch } from 'vue'
import API from '@/api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'
import { similarCatalogQuery } from '../catalog/similarQuery.js'

export function useRelatedProducts(getProduct, mapCard) {
  const items = ref([]), loading = ref(false)
  const gate = createRequestGate()
  async function load() {
    const product = getProduct(), id = product?.id ?? product?.Id, request = gate.begin()
    if (!id) { items.value = []; loading.value = false; return }
    loading.value = true
    try {
      let rows
      try { rows = await API.similarProducts(id, { limit: 8, priceDelta: 10000 }, { signal: request.signal }) }
      catch {
        if (!request.isCurrent()) return
        const fallback = await API.searchProducts(similarCatalogQuery(product), { signal: request.signal })
        rows = fallback?.items
      }
      if (request.isCurrent()) items.value = (Array.isArray(rows) ? rows : [])
        .filter(item => String(item.id ?? item.Id) !== String(id)).map(mapCard).slice(0, 8)
    } catch {
      if (request.isCurrent()) items.value = []
    } finally { if (request.isCurrent()) loading.value = false }
  }
  watch(() => getProduct()?.id ?? getProduct()?.Id, load, { immediate: true })
  onBeforeUnmount(() => gate.dispose())
  return { items, loading, load }
}
