import { createApiClient, queryPath } from '../shared/apiClient.js'

const { request, resolveImageUrl } = createApiClient(import.meta.env)
const searchProducts = (body, options) => request('/products/search', {
  ...options, method: 'POST', body: { includeFacets: false, ...body },
})

async function featured(sort, limit) {
  const result = await searchProducts({ productType: 'pc', sort, page: 1, pageSize: limit })
  return Array.isArray(result?.items) ? result.items.slice(0, limit) : []
}

export default {
  resolveImageUrl,
  searchProducts,
  get: (id, options) => request(`/products/${encodeURIComponent(id)}`, options),
  latestProducts: (limit = 8) => featured('new_desc', limit),
  topProducts: (limit = 8) => featured('price_desc', limit),
  similarProducts: (id, params = {}, options) => request(queryPath(`/products/similar/${encodeURIComponent(id)}`, params), options),
  orders: {
    quote: (body, options) => request('/orders/quote', { ...options, method: 'POST', body }),
    create: (body, { idempotencyKey } = {}) => request('/orders', {
      method: 'POST', body, headers: idempotencyKey ? { 'X-Idempotency-Key': idempotencyKey } : {},
    }),
  },
  cart: {
    get: () => request('/cart'),
    add: body => request('/cart/add', { method: 'POST', body }),
    addConfiguration: body => request('/cart/add-configuration', { method: 'POST', body }),
    setQty: body => request('/cart/set-qty', { method: 'POST', body }),
    removeItem: id => request(`/cart/item/${id}`, { method: 'DELETE' }),
    clear: () => request('/cart', { method: 'DELETE' }),
  },
}
