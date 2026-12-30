import { computed, ref, watch, onScopeDispose } from 'vue'
import API from '@/api.js'
import { checkoutItems } from './form.js'
export { checkoutItems } from './form.js'

export function useCheckoutQuote(items, subtotal) {
  const promoCode = ref('')
  const promoMessage = ref('')
  const quote = ref(null)
  const quoting = ref(false)
  const promoApplied = computed(() => quote.value?.promoApplied === true)
  const discount = computed(() => quote.value?.discount ?? 0)
  const total = computed(() => quote.value?.total ?? subtotal.value)
  let inFlight
  let appliedCode = ''
  onScopeDispose(reset)

  function reset() {
    inFlight?.abort()
    inFlight = undefined
    appliedCode = ''
    quote.value = null
    quoting.value = false
    promoMessage.value = ''
  }

  watch(promoCode, reset, { flush: 'sync' })
  watch(() => JSON.stringify([checkoutItems(items.value), subtotal.value]), () => {
    if (appliedCode) void applyPromo()
  })

  async function applyPromo() {
    const code = promoCode.value.trim()
    inFlight?.abort()
    if (!code || !items.value.length) {
      reset()
      promoMessage.value = code ? 'Кошик порожній' : 'Введіть промокод'
      return
    }

    appliedCode = code
    const request = new AbortController()
    inFlight = request
    quoting.value = true
    try {
      const result = await API.orders.quote({ items: checkoutItems(items.value), promoCode: code }, { signal: request.signal })
      if (inFlight !== request) return
      quote.value = result
      promoMessage.value = result?.promoApplied ? `Знижку застосовано (−${result.discountPercent}%)` : 'Невірний промокод'
    } catch (error) {
      if (inFlight !== request) return
      quote.value = null
      promoMessage.value = error.data?.message || 'Не вдалося перевірити промокод'
    } finally {
      if (inFlight === request) {
        inFlight = undefined
        quoting.value = false
      }
    }
  }

  return { promoCode, promoMessage, promoApplied, discount, total, quoting, applyPromo }
}
