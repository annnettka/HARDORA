import { onBeforeUnmount } from 'vue'
import API from '@/api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'

export function useCatalogSearch(loading, error) {
  const gate = createRequestGate()
  onBeforeUnmount(() => gate.dispose())

  return async function search(body, onResult, onFailure) {
    const request = gate.begin()
    loading.value = true
    error.value = ''
    try {
      const result = await API.searchProducts(body, { signal: request.signal })
      if (request.isCurrent()) onResult(result)
    } catch (failure) {
      if (request.isCurrent()) onFailure(failure)
    } finally {
      if (request.isCurrent()) loading.value = false
    }
  }
}
