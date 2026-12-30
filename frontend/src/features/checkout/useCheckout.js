import { ref, computed, watch, onMounted, onScopeDispose } from 'vue'
import API from '@/api.js'
import * as fields from './form.js'
import { useCheckoutQuote } from './useCheckoutQuote.js'
import { getCheckoutIdempotencyKey, resetCheckoutIdempotencyKey, markCheckoutConfirmed, isCheckoutConfirmed } from './idempotency.js'

export function useCheckout(cart, route) {
  const form = ref(fields.createCheckoutForm())
  const step = ref(1)
  const paymentChosen = ref(false)
  const checkoutLoading = ref(false)
  const checkoutSuccessOpen = ref(false)
  const items = computed(() => Array.isArray(cart.items.value) ? cart.items.value : [])
  const subtotal = computed(() => items.value.reduce((sum, item) => sum + Number(item.price || 0) * Number(item.qty || 0), 0))
  const quote = useCheckoutQuote(items, subtotal)
  const contactValid = computed(() => fields.contactValid(form.value))
  const deliveryValid = computed(() => fields.deliveryValid(form.value))
  const paymentValid = computed(() => fields.paymentValid(form.value))
  const deliveryLabel = computed(() => fields.deliveryLabel(form.value))
  const paymentLabel = computed(() => fields.paymentLabel(form.value))
  const deliveryNeedsWarehouse = computed(() => form.value.deliveryType === 'nova_warehouse')
  const deliveryNeedsAddress = computed(() => form.value.deliveryType === 'nova_courier')
  const isCreditMode = computed(() => route.query.credit === '1' || form.value.credit.enabled || form.value.needInstallments)
  const creditMonthlyPayment = computed(() => isCreditMode.value && Number(form.value.credit.months) ? Math.ceil(Number(quote.total.value || 0) / Number(form.value.credit.months)) : 0)
  const canCheckout = computed(() => !checkoutLoading.value)
  let active = true
  onScopeDispose(() => { active = false })

  watch(() => form.value.needInstallments, value => {
    form.value.credit.enabled = !!value
    if (value) { form.value.paymentType = 'credit'; paymentChosen.value = true }
    else if (form.value.paymentType === 'credit') { form.value.paymentType = ''; paymentChosen.value = false }
  })
  watch(() => form.value.paymentType, value => { paymentChosen.value = !!value })

  async function finishCheckout(attempt) {
    if (!await cart.fetchCart({ fresh: true }) || !active) return
    if (!resetCheckoutIdempotencyKey(attempt)) return
    quote.promoCode.value = ''
    form.value = fields.createCheckoutForm()
    step.value = 1
    paymentChosen.value = false
  }

  onMounted(async () => {
    await cart.fetchCart()
    if (!active) return
    if (isCheckoutConfirmed()) {
      checkoutSuccessOpen.value = true
      await finishCheckout(getCheckoutIdempotencyKey())
    }
    if (active && route.query.credit === '1') {
      form.value.needInstallments = true
      form.value.credit.enabled = true
      form.value.paymentType = 'credit'
      paymentChosen.value = true
    }
  })

  async function checkout() {
    if (checkoutLoading.value || quote.quoting.value) return
    checkoutLoading.value = true
    // Flush already queued quantity mutations before capturing the server-priced cart.
    await cart.whenIdle()
    if (!active) return
    const attempt = getCheckoutIdempotencyKey()
    try {
      if (isCheckoutConfirmed()) { await finishCheckout(attempt); return }
      if (!items.value.length) { alert('Кошик порожній'); return }
      for (const [valid, nextStep, message] of [
        [contactValid.value, 1, 'Заповніть контактну інформацію'],
        [deliveryValid.value, 2, 'Заповніть дані доставки'],
        [paymentValid.value, 3, 'Оберіть спосіб оплати'],
      ]) {
        if (!valid) { step.value = nextStep; alert(message); return }
      }
      // The POST is deliberately not canceled: losing the page does not undo persistence.
      await API.orders.create(fields.checkoutPayload(form.value, items.value, quote.total.value,
        quote.promoApplied.value ? quote.promoCode.value.trim() : ''), { idempotencyKey: attempt })
      markCheckoutConfirmed(attempt)
      if (!active) return
      checkoutSuccessOpen.value = true
      await finishCheckout(attempt)
    } catch (error) {
      if (!active) return
      if (error?.status === 409) {
        if (error.data?.code !== 'idempotency_conflict') {
          await cart.fetchCart()
          if (!active) return
          if (quote.promoApplied.value) await quote.applyPromo()
        }
        if (active) alert(error.data?.message || 'Оновіть кошик перед оформленням.')
      } else alert('Не вдалося оформити замовлення. Спробуйте ще раз.')
    } finally {
      if (active) checkoutLoading.value = false
    }
  }
  return {
    form, step, paymentChosen, checkoutLoading, checkoutSuccessOpen, items, subtotal, ...quote,
    contactValid, deliveryValid, paymentValid, deliveryLabel, paymentLabel, deliveryNeedsWarehouse, deliveryNeedsAddress,
    isCreditMode, creditMonthlyPayment, canCheckout, checkout
  }
}
