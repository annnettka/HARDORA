import { reactive, onScopeDispose } from 'vue'
import API from '@/api.js'
import { mapPartProduct, isConfiguratorProduct } from './partProduct.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'

export function useConfiguratorCatalog(groups) {
  const catalog = reactive(Object.fromEntries(groups.map(group => [group.key, []])))
  const loadingByGroup = reactive({}), errorByGroup = reactive({})
  const gates = Object.fromEntries(groups.map(group => [group.key, createRequestGate()]))
  const restoreGate = createRequestGate()
  const loaded = new Set()
  const pending = new Map()
  onScopeDispose(() => { Object.values(gates).forEach(gate => gate.dispose()); restoreGate.dispose() })
  function cancelGroup(slot) {
    if (!gates[slot]) return
    gates[slot].cancel()
    pending.delete(slot)
    loadingByGroup[slot] = false
  }
  function ensureGroup(slot) {
    if (loaded.has(slot)) return Promise.resolve()
    if (pending.has(slot)) return pending.get(slot)
    const group = groups.find(row => row.key === slot)
    if (!group) return Promise.resolve()
    const ticket = gates[slot].begin()
    loadingByGroup[slot] = true
    errorByGroup[slot] = ''
    const task = (async () => {
      try {
        const query = { productType: 'part', category: group.partKind, pageSize: 60, sort: 'recommended' }
        const first = await API.searchProducts({ ...query, page: 1 }, { signal: ticket.signal })
        const rows = [...(first?.items ?? [])]
        for (let page = 2; ticket.isCurrent() && page <= first?.pages; page++) {
          const next = await API.searchProducts({ ...query, page }, { signal: ticket.signal })
          if (next?.page !== page) break
          rows.push(...(next.items ?? []))
        }
        if (!ticket.isCurrent()) return
        catalog[slot] = rows.map(row => mapPartProduct(row, slot, API.resolveImageUrl))
        loaded.add(slot)
      } catch {
        if (ticket.isCurrent()) errorByGroup[slot] = 'Не вдалося завантажити комплектуючі'
      } finally {
        if (ticket.isCurrent()) { loadingByGroup[slot] = false; pending.delete(slot) }
      }
    })()
    pending.set(slot, task)
    return task
  }
  async function restoreProducts(ids) {
    const ticket = restoreGate.begin()
    const rows = await Promise.all(groups.map(async group => {
      if (!ids[group.key]) return [group.key, []]
      try {
        const raw = await API.get(ids[group.key], { signal: ticket.signal })
        if (!isConfiguratorProduct(raw, group)) return [group.key, []]
        return [group.key, [mapPartProduct(raw, group.key, API.resolveImageUrl)]]
      } catch { return [group.key, []] }
    }))
    return ticket.isCurrent() ? Object.fromEntries(rows) : null
  }
  return { catalog, loadingByGroup, errorByGroup, ensureGroup, cancelGroup, restoreProducts }
}
