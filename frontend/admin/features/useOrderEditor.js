import { computed, ref, watch, onScopeDispose } from 'vue'
import API from '../api.js'
import { createRequestGate } from '../../shared/async/requestGate.js'
import { formatDate, mapStatus, nextOrderAction } from './orders/orderPresentation.js'

export function useOrderEditor(getId, onSaved, client = API) {
  const loading = ref(false), saving = ref(false), loadError = ref(''), order = ref(null)
  const gate = createRequestGate()
  onScopeDispose(() => gate.dispose())
  const nextAction = computed(() => nextOrderAction(order.value?.status))
  async function loadOrder() {
    const ticket = gate.begin(), id = getId()
    loading.value = !!id
    saving.value = false
    loadError.value = ''
    order.value = null
    if (!id) return
    try {
      const result = await client.orders.get(id, { signal: ticket.signal })
      if (ticket.isCurrent()) order.value = result
    } catch (error) {
      if (ticket.isCurrent()) loadError.value = error?.data?.message || 'Не вдалося завантажити замовлення'
    } finally { if (ticket.isCurrent()) loading.value = false }
  }
  async function saveStatus(status) {
    if (!order.value || saving.value || loading.value) return
    const ticket = gate.capture(), id = order.value.id, version = order.value.version
    saving.value = true
    try {
      if (!version) throw Error('Оновіть замовлення перед збереженням')
      const result = await client.orders.update(id, { status, version })
      if (!ticket.isCurrent()) return
      // The endpoint returns the committed order and its next version; no second racing read.
      order.value = result
      onSaved()
    } catch (error) {
      if (ticket.isCurrent()) alert(error?.data?.message || 'Не вдалося оновити статус замовлення')
    } finally { if (ticket.isCurrent()) saving.value = false }
  }
  watch(getId, loadOrder, { immediate: true })
  return { loading, saving, loadError, order, nextAction, formatDate, mapStatus, saveStatus, loadOrder }
}
