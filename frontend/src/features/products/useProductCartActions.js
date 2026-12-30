import { useRouter } from 'vue-router'
import { useCart } from '@/stores/cart'
import { onBeforeUnmount } from 'vue'
import { createRequestGate } from '../../../shared/async/requestGate.js'

export function useProductCartActions(product) {
  const cart = useCart(), router = useRouter()
  const gate = createRequestGate()
  onBeforeUnmount(() => gate.dispose())
  async function buy(credit) {
    const selected = product.value, request = gate.capture()
    if (!selected || !await cart.add(selected, 1) || !request.isCurrent()) return
    return router.push(credit ? { path: '/checkout', query: { credit: '1', productId: String(selected.id ?? '') } } : '/checkout')
  }
  return { addToCart: () => buy(false), buyInCredit: () => buy(true) }
}
