export const fixtureProduct = {
  id: 42, productType: 'pc', title: 'Phase 4 catalog fixture', price: 1000, salePrice: 900,
  stock: '6', available: true, sku: 'PHASE4-42', rowVersion: 'AQIDBA==',
  mainImage: '/icons/hardora-placeholder.svg', images: ['/icons/hardora-placeholder.svg', '/images/hardora-studio.png'],
  categories: ['Ігрові ПК'], brands: ['AMD'], tags: ['keep'], cpuModel: 'Ryzen 5 5600',
  cpuBrand: 'AMD', ram: '16GB', description: 'Deterministic catalog description.',
}

export const fixtureOrder = {
  id: 7, status: 'new', version: 'AQIDBA==', date: '2026-01-02T12:00:00Z', total: 900,
  customer: { name: 'Fixture Buyer', phone: '0000000000', email: 'fixture@example.invalid' },
  delivery: { service: 'Самовивіз', city: '', address: '', comment: '' },
  items: [{ productId: 42, title: fixtureProduct.title, price: 900, qty: 1, sku: 'PHASE4-42' }],
}

export async function frontendFixture(page, { authenticated = false, products = [fixtureProduct], handler } = {}) {
  await page.clock.setFixedTime(new Date('2026-01-02T12:00:00Z'))
  await page.addInitScript(authed => {
    if (authed) sessionStorage.setItem('compzona_admin_token', 'synthetic-browser-token')
  }, authenticated)
  await page.route('**/*', async route => {
    const path = new URL(route.request().url()).pathname
    if (new URL(route.request().url()).hostname !== '127.0.0.1') return route.abort()
    if (!path.startsWith('/api/')) return route.continue()
    if (handler && await handler(route, path)) return
    if (path === '/api/admin/auth/me') return route.fulfill(authenticated
      ? { json: { role: 'Admin' } } : { status: 401, json: {} })
    if (path === '/api/products/search') return route.fulfill({ json: { items: products, total: products.length, page: 1, pages: 1, facets: {}, facetsOmitted: true } })
    if (path === '/api/products') return route.fulfill({ json: { items: products, total: products.length, page: 1, pageSize: 60 } })
    if (path === '/api/products/similar/42') return route.fulfill({ json: [] })
    if (path.startsWith('/api/products/')) return route.fulfill({ json: products.find(p => String(p.id) === path.split('/').at(-1)) || fixtureProduct })
    if (path === '/api/cart') return route.fulfill({ json: { items: [{ ...fixtureProduct, id: 1, productId: 42, price: 900, qty: 1, image: fixtureProduct.mainImage }], subtotal: 900 } })
    if (path === '/api/orders') return route.fulfill({ json: { items: [fixtureOrder], total: 1, page: 1, counts: { all: 1, new: 1 } } })
    if (path.startsWith('/api/orders/')) return route.fulfill({ json: fixtureOrder })
    if (path === '/api/meta') return route.fulfill({ json: { categories: { pc: ['Ігрові ПК'], parts: ['Процесори'], peripherals: ['Монітори'] }, brands: ['AMD'], tags: ['keep'] } })
    return route.fulfill({ json: [] })
  })
}

export const adminUrl = 'http://127.0.0.1:5173/manage-editor-portal-isr/'
