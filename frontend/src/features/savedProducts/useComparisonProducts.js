import { onBeforeUnmount, ref, watch } from 'vue'
import API from '@/api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'
import { COMPARE_KEY, MAX_COMPARE, writeSavedList } from './storage.js'
import { useSavedProductState } from './useSavedProductState.js'
import { comparisonDetails } from './comparisonProduct.js'

export function useComparisonProducts() {
  const saved = useSavedProductState(), items = ref([]), loading = ref(false)
  const gate = createRequestGate()
  async function reload() {
    const request = gate.begin(), snapshots = saved.comparison.value.slice(0, MAX_COMPARE)
    if (!snapshots.length) { items.value = []; loading.value = false; return }
    loading.value = true
    try {
      const result = await Promise.all(snapshots.map(async snapshot => {
        try { return comparisonDetails(await API.get(snapshot.id, { signal: request.signal }), snapshot, API.resolveImageUrl) }
        catch { return comparisonDetails({}, snapshot, API.resolveImageUrl) }
      }))
      if (request.isCurrent()) items.value = result
    } finally { if (request.isCurrent()) loading.value = false }
  }
  function remove(id) {
    gate.cancel()
    loading.value = false
    items.value = items.value.filter(item => String(item.id) !== String(id))
    writeSavedList(COMPARE_KEY, saved.comparison.value.filter(item => String(item.id) !== String(id)))
  }
  function clear() { gate.cancel(); loading.value = false; items.value = []; writeSavedList(COMPARE_KEY, []) }
  watch(() => JSON.stringify(saved.comparison.value), reload, { immediate: true })
  onBeforeUnmount(() => gate.dispose())
  return { items, loading, reload, remove, clear }
}
