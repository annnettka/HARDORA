import { test, expect } from '@playwright/test'

const cases = [
  { name: 'no sale', fields: {}, price: 100 },
  { name: 'null sale', fields: { salePrice: null }, price: 100 },
  { name: 'discount', fields: { salePrice: 70 }, price: 70 },
  { name: 'zero sale', fields: { salePrice: 0 }, price: 0 },
  { name: 'above-base sale', fields: { salePrice: 120 }, price: 120 },
]

for (const scenario of cases) {
  test(`pricing stays consistent in catalogs, saved views and detail: ${scenario.name}`, async ({ page }) => {
    const product = {
      id: 42, title: 'Pricing fixture', price: 100, stock: '10', productType: 'pc',
      mainImage: '/assets/placeholder.png', ...scenario.fields,
    }
    await page.addInitScript(snapshot => {
      localStorage.setItem('compzona:favorites', JSON.stringify([snapshot]))
      // A cleared server sale must replace a stale comparison snapshot.
      localStorage.setItem('compzona:compare', JSON.stringify([{ ...snapshot, salePrice: 70 }]))
    }, product)
    await page.route('**/*', async route => {
      const url = new URL(route.request().url())
      if (url.hostname !== '127.0.0.1') return route.abort()
      if (!url.pathname.startsWith('/api/')) return route.continue()
      if (url.pathname === '/api/products/search') {
        const query = route.request().postDataJSON()
        return route.fulfill({ json: { items: [{ ...product, productType: query.productType }], page: 1, pages: 1, total: 1, facets: {} } })
      }
      if (url.pathname === '/api/products/42') {
        return route.fulfill({ json: { ...product, salePrice: product.salePrice ?? null, available: true, currentPrice: scenario.price } })
      }
      return route.fulfill({ json: [] })
    })
    const money = await page.evaluate(amount => amount.toLocaleString('uk-UA', {
      style: 'currency', currency: 'UAH', maximumFractionDigits: 0,
    }), scenario.price)
    for (const path of ['/systems', '/parts', '/peripherals', '/favorites', '/product/42']) {
      await page.goto(path)
      await expect(page.locator('.now:visible').first()).toHaveText(money)
    }
    await page.goto('/account')
    await expect(page.locator('.compare-card .card-price')).toHaveText(`${scenario.price} грн`)
  })
}
