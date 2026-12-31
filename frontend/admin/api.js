import { createApiClient, queryPath } from '../shared/apiClient.js'
import { createAdminTokenStore } from './features/adminToken.js'
import { removeStoredValue } from '../shared/browserStorage.js'

const TOKEN_KEY = 'hardora_admin_token'
try { removeStoredValue(localStorage, TOKEN_KEY) } catch { /* Remove obsolete persistent credentials when permitted. */ }
const token = createAdminTokenStore()

const { request, resolveImageUrl } = createApiClient(import.meta.env || {}, {
  token: () => token.get(),
  onUnauthorized: rejected => {
    if (rejected === token.get()) window.dispatchEvent(new Event('hardora-admin-expired'))
  },
})
const productPath = id => `/products/${encodeURIComponent(id)}`
const orderPath = id => `/orders/${encodeURIComponent(id)}`

function fileToDataUrl(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader()
    reader.onload = () => resolve(reader.result)
    reader.onerror = () => reject(reader.error)
    reader.readAsDataURL(file)
  })
}

export default {
  resolveImageUrl,
  meta: options => request('/meta', options),
  auth: {
    login: (username, password, options) => request('/admin/auth/login', { ...options, method: 'POST', body: { username, password } }),
    acceptToken: value => token.set(value),
    me: options => request('/admin/auth/me', options),
    logout: () => token.set(''),
    revokeSession: options => request('/admin/auth/logout', { ...options, method: 'POST' }),
  },
  list: (params, options) => request(queryPath('/products', params), options),
  get: (id, options) => request(productPath(id), options),
  create: body => request('/products', { method: 'POST', body }),
  update: (id, body) => request(productPath(id), { method: 'PATCH', body }),
  remove: (id, rowVersion) => request(productPath(id), {
    method: 'DELETE',
    headers: rowVersion ? { 'If-Match': `"${rowVersion}"` } : {},
  }),
  async uploadFileToDataUrl(file) {
    const dataUrl = await fileToDataUrl(file)
    const response = await request('/uploads/data-url', { method: 'POST', body: { dataUrl } })
    if (!response || typeof response !== 'object' || !('url' in response) || typeof response.url !== 'string')
      throw new Error('Некоректна відповідь завантаження зображення.')
    return { url: response.url }
  },
  async importProductsExcel(file) {
    const body = new FormData()
    body.append('file', file)
    return request('/products/import-excel', { method: 'POST', body })
  },
  async exportProductsExcel({ pc = false, peripheral = false, parts = false } = {}) {
    return request('/products/export-excel', {
      method: 'POST', body: { pc, peripheral, parts }, responseType: 'blob',
    })
  },
  orders: {
    list: (params, options) => request(queryPath('/orders', params), options),
    get: (id, options) => request(orderPath(id), options),
    update: (id, body) => request(orderPath(id), { method: 'PUT', body }),
  },
}
