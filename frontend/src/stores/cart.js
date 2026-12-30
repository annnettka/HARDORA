import { reactive, computed } from 'vue'
import API from '@/api.js'
import { useToast } from '@/composables/useToast'
import { createOrderedQueue } from '../../shared/async/orderedQueue.js'

const toast = useToast()
const state = reactive({ open: false, items: [], loading: false })
const { enqueue, whenIdle } = createOrderedQueue()
let fetching

function mapServerCart(result) {
  state.items = (result?.items ?? []).map(item => ({
    ...item, itemId: item.id, mainImage: item.image,
  }))
}

function fetchCart({ fresh = false } = {}) {
  if (fresh && fetching) return fetching.then(() => fetchCart({ fresh: true }))
  if (!fetching) {
    state.loading = true
    fetching = enqueue(async () => {
      try {
        mapServerCart(await API.cart.get())
        return true
      } catch {
        return false
      } finally {
        fetching = null
        state.loading = false
      }
    })
  }
  return fetching
}

function getProductId(product) {
  const id = Number(product?.id ?? product?.Id ?? product?.productId ?? product?.ProductId)
  return Number.isSafeInteger(id) && id > 0 ? id : null
}

function add(product, qty = 1, { silent = false, openDrawer = true } = {}) {
  return enqueue(async () => {
    const productId = getProductId(product)
    if (!productId) {
      if (!silent) toast.error('Не вдалося додати товар у кошик', 'Невірний ID товару.')
      return false
    }

    try {
      mapServerCart(await API.cart.add({ productId, qty }))
      if (openDrawer) state.open = true
      if (!silent) toast.success('Товар додано у кошик', product?.title || 'Товар успішно додано.')
      return true
    } catch (error) {
      if (!silent) toast.error('Не вдалося додати товар у кошик', error.data?.message || 'Спробуйте ще раз.')
      return false
    }
  })
}

function addConfiguration(products) {
  return enqueue(async () => {
    const items = products.map(product => ({ productId: getProductId(product), qty: 1 }))
    if (!items.length || items.some(item => !item.productId)) return false
    mapServerCart(await API.cart.addConfiguration(items))
    return true
  })
}

function changeQuantity(item, delta) {
  return enqueue(async () => {
    const itemId = Number(item?.itemId ?? item?.id)
    const current = state.items.find(row => row.id === itemId)
    if (!current) return false
    const qty = current.qty + delta
    try {
      if (qty <= 0) {
        mapServerCart(await API.cart.removeItem(itemId))
        toast.info('Товар видалено з кошика')
      } else {
        mapServerCart(await API.cart.setQty({ itemId, qty }))
      }
      return true
    } catch (error) {
      toast.error('Не вдалося змінити кількість товару', error.data?.message || 'Спробуйте ще раз.')
      return false
    }
  })
}

function remove(item) {
  return enqueue(async () => {
    const itemId = Number(item?.itemId ?? item?.id)
    if (!Number.isSafeInteger(itemId) || itemId <= 0) return false
    try {
      mapServerCart(await API.cart.removeItem(itemId))
      toast.info('Товар видалено з кошика')
      return true
    } catch {
      toast.error('Не вдалося видалити товар з кошика', 'Спробуйте ще раз.')
      return false
    }
  })
}

function clear() {
  return enqueue(async () => {
    try {
      await API.cart.clear()
      state.items = []
      toast.info('Кошик очищено')
      return true
    } catch {
      toast.error('Не вдалося очистити кошик', 'Спробуйте ще раз.')
      return false
    }
  })
}

const items = computed(() => state.items)
const subtotal = computed(() => state.items.reduce((sum, item) => sum + item.price * item.qty, 0))
const count = computed(() => state.items.reduce((sum, item) => sum + item.qty, 0))
const loading = computed(() => state.loading)

export function useCart() {
  return {
    state, items, subtotal, count, loading,
    money: n => Number(n || 0).toLocaleString('uk-UA') + ' грн',
    open: () => { state.open = true },
    close: () => { state.open = false },
    toggle: () => { state.open = !state.open },
    fetchCart, add, addConfiguration, whenIdle,
    inc: item => changeQuantity(item, 1),
    dec: item => changeQuantity(item, -1),
    remove, clear,
  }
}
