// Mirror the existing API contract for presentation. The API prices every order.
export const MAX_PRODUCT_PRICE = 100_000_000

export function monetaryAmount(value) {
  if (typeof value !== 'number' && typeof value !== 'string') return null
  if (typeof value === 'string' && !/^\+?(?:\d+(?:\.\d*)?|\.\d+)$/.test(value.trim())) return null
  const amount = Number(value)
  return Number.isFinite(amount) && amount >= 0 && amount <= MAX_PRODUCT_PRICE ? amount : null
}

function field(source, name, alias) {
  return Object.hasOwn(source, name) ? source[name] : source[alias]
}

// A fresh explicit null must clear a stale saved sale, not fall back to it.
export function productPriceFields(product, fallback = {}) {
  const source = product ?? {}
  const read = (name, alias) => Object.hasOwn(source, name) || Object.hasOwn(source, alias)
    ? field(source, name, alias) : field(fallback, name, alias)
  const normalize = value => monetaryAmount(value) ?? value
  return { price: normalize(read('price', 'Price')), salePrice: normalize(read('salePrice', 'SalePrice')) }
}

export function effectivePrice(product) {
  const { price, salePrice } = productPriceFields(product)
  return monetaryAmount(salePrice ?? price)
}

export function hasDiscount(product) {
  const fields = productPriceFields(product)
  const base = monetaryAmount(fields.price)
  const sale = monetaryAmount(fields.salePrice)
  return base !== null && sale !== null && sale < base
}

export function requiredMonetaryAmount(value) {
  const amount = monetaryAmount(value)
  if (amount === null) throw new RangeError('Некоректна ціна.')
  return amount
}

export function editableProductPrices(form) {
  return {
    Price: requiredMonetaryAmount(form.price),
    SalePrice: form.salePrice == null || form.salePrice === '' ? null : requiredMonetaryAmount(form.salePrice),
  }
}
