export function createCheckoutForm() {
  return {
    lastName: '', firstName: '', middleName: '', phone: '+38', email: '',
    deliveryType: 'nova_warehouse', city: '', warehouse: '', address: '',
    paymentType: '', needInstallments: false, comment: '',
    credit: { enabled: false, provider: 'monobank', program: 'installments', months: 3 },
  }
}

export function checkoutName(form) {
  return [form.lastName, form.firstName, form.middleName].map(value => value.trim()).filter(Boolean).join(' ')
}

export function checkoutAddress(form) {
  if (form.deliveryType === 'pickup') return 'Самовивіз'
  return form.deliveryType === 'nova_warehouse' ? form.warehouse.trim() : form.address.trim()
}

// Client guidance only. The order endpoint validates all fulfillment and monetary values.
export const contactValid = form => Boolean(form.lastName.trim() && form.firstName.trim() && form.phone.trim().length >= 6)
export function deliveryValid(form) {
  if (form.deliveryType === 'pickup') return true
  if (form.deliveryType === 'nova_warehouse') return Boolean(form.city.trim() && form.warehouse.trim())
  if (form.deliveryType === 'nova_courier') return Boolean(form.city.trim() && form.address.trim())
  return false
}
export function paymentValid(form) {
  if (['card', 'cod', 'cashless'].includes(form.paymentType)) return true
  return form.paymentType === 'credit' && Boolean(form.credit.enabled && form.credit.provider && form.credit.program && Number(form.credit.months) > 0)
}
export function checkoutItems(items) {
  return items.map(item => ({ productId: Number(item.productId), qty: Number(item.qty) }))
}
export function checkoutPayload(form, items, total, promoCode) {
  return {
    customer: { name: checkoutName(form), phone: form.phone.trim(), email: form.email.trim() },
    delivery: { city: form.city.trim(), address: checkoutAddress(form), comment: form.comment.trim() },
    fulfillment: {
      deliveryMode: form.deliveryType, paymentMethod: form.paymentType,
      ...(form.credit.enabled ? { installment: { provider: form.credit.provider, program: form.credit.program, months: form.credit.months } } : {}),
    },
    items: checkoutItems(items), total: Number(total || 0), promoCode,
  }
}
export const deliveryLabel = form => ({ nova_warehouse: 'Нова пошта — відділення', nova_courier: 'Нова пошта — курʼєр', pickup: 'Самовивіз' }[form.deliveryType] || 'Не обрано')
export const paymentLabel = form => ({ card: 'Оплата карткою', cashless: 'Безготівковий розрахунок', cod: 'Післяплата', credit: 'Кредит / оплата частинами' }[form.paymentType] || 'Не обрано')
