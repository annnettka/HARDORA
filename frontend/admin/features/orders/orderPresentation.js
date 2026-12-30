export const mapStatus = status => ({ new: 'Новий', processing: 'В обробці', shipped: 'Доставляється', done: 'Успішне', cancelled: 'Скасоване' })[status] ?? status
export function formatDate(value) {
  if (!value) return '—'
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '—' : date.toLocaleString('uk-UA')
}
export const nextOrderAction = status => ({
  new: { status: 'processing', label: 'Перенести в обробку' },
  processing: { status: 'shipped', label: 'Перенести в доставку' },
  shipped: { status: 'done', label: 'Позначити як успішне' },
})[status] || null
