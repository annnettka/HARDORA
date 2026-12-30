import { ref, nextTick, onScopeDispose } from 'vue'

export function useCheckoutSteps(step, validation) {
  const deliveryStepRef = ref(null), paymentStepRef = ref(null), commentStepRef = ref(null)
  let timer, frame, disposed = false
  onScopeDispose(() => { disposed = true; clearTimeout(timer); cancelAnimationFrame(frame) })
  async function advance(valid, next, element) {
    if (!valid.value) return
    step.value = next
    await nextTick()
    if (disposed) return
    clearTimeout(timer)
    timer = setTimeout(() => {
      cancelAnimationFrame(frame)
      frame = requestAnimationFrame(() => {
        if (disposed || !element.value) return
        const offset = window.innerWidth <= 640 ? 92 : 110
        window.scrollTo({ top: Math.max(element.value.getBoundingClientRect().top + window.scrollY - offset, 0), behavior: 'smooth' })
      })
    }, 60)
  }
  return {
    deliveryStepRef, paymentStepRef, commentStepRef,
    nextFromContacts: () => advance(validation.contactValid, 2, deliveryStepRef),
    nextFromDelivery: () => advance(validation.deliveryValid, 3, paymentStepRef),
    nextFromPayment: () => advance(validation.paymentValid, 4, commentStepRef)
  }
}
