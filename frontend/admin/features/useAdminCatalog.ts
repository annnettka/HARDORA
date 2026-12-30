import { computed, ref, onScopeDispose } from 'vue'
import API from '../api.js'
import { createRequestGate } from '../../shared/async/requestGate.js'

type Page = { items: any[]; total: number; page: number; counts?: Record<string, number> }
const PAGE_SIZE = 60
const emptyCounts = () => ({ all: 0, new: 0, processing: 0, shipped: 0, done: 0, cancelled: 0 })

function asPage(data: any): Page {
  if (Array.isArray(data)) return { items: data, total: data.length, page: 1 }
  if (Array.isArray(data?.items)) return data
  return { items: [], total: 0, page: 1 }
}

export function useAdminCatalog(query: () => string, category: () => string, productType: () => string,
  orderQuery: () => string, orderStatus: () => string) {
  const meta = ref({ categories: { pc: [], parts: [], peripherals: [] }, brands: [], tags: [] })
  const items = ref<any[]>([])
  const orders = ref<any[]>([])
  const orderStats = ref(emptyCounts())
  const page = ref(1)
  const total = ref(0)
  const pages = computed(() => Math.max(1, Math.ceil(total.value / PAGE_SIZE)))
  const loading = ref(false)
  const loadError = ref('')
  const gate = createRequestGate()
  onScopeDispose(() => gate.dispose())

  async function load(isOrders: boolean, requestedPage: number) {
    const ticket = gate.begin()
    const paging = { paged: true, page: requestedPage, pageSize: PAGE_SIZE }
    loading.value = true
    loadError.value = ''
    try {
      if (isOrders) {
        const result = asPage(await API.orders.list({ q: orderQuery(), status: orderStatus(), ...paging }, { signal: ticket.signal }))
        if (!ticket.isCurrent()) return
        orders.value = result.items
        orderStats.value = { ...emptyCounts(), ...result.counts }
        total.value = result.total
        page.value = result.page
      } else {
        const [metadata, response] = await Promise.all([
          API.meta({ signal: ticket.signal }),
          API.list({ q: query(), category: category(), productType: productType(), ...paging }, { signal: ticket.signal }),
        ])
        if (!ticket.isCurrent()) return
        const result = asPage(response)
        meta.value = metadata
        items.value = result.items
        total.value = result.total
        page.value = result.page
      }
    } catch (error: any) {
      if (!ticket.isCurrent()) return
      if (isOrders) {
        orders.value = []
        orderStats.value = emptyCounts()
      } else items.value = []
      total.value = 0
      page.value = 1
      loadError.value = error?.data?.message || 'Не вдалося завантажити дані.'
    } finally {
      if (ticket.isCurrent()) loading.value = false
    }
  }

  function clearWorkspace() {
    gate.cancel()
    meta.value = { categories: { pc: [], parts: [], peripherals: [] }, brands: [], tags: [] }
    items.value = []
    orders.value = []
    orderStats.value = emptyCounts()
    page.value = 1
    total.value = 0
    loading.value = false
    loadError.value = ''
  }

  return { meta, items, orders, orderStats, page, pages, loading, loadError, load, clearWorkspace }
}
