import { expect, test } from '@playwright/test'
import { adminUrl, fixtureProduct, frontendFixture } from './fixtures/frontend.js'

for (const route of ['/', '/systems', '/parts', '/peripherals', '/product/42', '/favorites', '/account', '/checkout']) {
  test('unavailable product media stays usable on ' + route, async ({ page }) => {
    const missing = '/uploads/explicit-missing-demo.png'
    const product = { ...fixtureProduct, mainImage: missing, images: [missing],
      productType: route === '/parts' ? 'part' : route === '/peripherals' ? 'peripheral' : 'pc',
      partKind: 'Процесори', peripheralKind: 'Монітори' }
    await frontendFixture(page, { products: [product], handler: async (route, path) => {
      if (path !== '/api/cart') return false
      await route.fulfill({ json: { items: [{ id: 1, productId: 42, title: product.title, qty: 1, price: 900, image: missing }], subtotal: 900 } })
      return true
    } })
    await page.addInitScript(product => {
      localStorage.setItem('compzona:favorites', JSON.stringify([product]))
      localStorage.setItem('compzona:compare', JSON.stringify([product]))
    }, product)
    await page.route('**' + missing, route => route.fulfill({ status: 404, body: '' }))
    const failedSources = []
    page.on('pageerror', error => failedSources.push(error.message))
    await page.goto(route)
    const image = page.locator('img[data-media-fallback="unavailable"]').first()
    await expect(image).toBeVisible()
    await expect(image).toHaveAttribute('src', /icons\/hardora-placeholder\.svg$/)
    await expect.poll(() => image.evaluate(img => img.complete && img.naturalWidth > 0)).toBe(true)
    await expect(image).toHaveAttribute('aria-description', 'Зображення недоступне')
    expect(failedSources).toEqual([])
    // Rendering fallback must not rewrite saved product media or its price.
    expect(await page.evaluate(() => JSON.parse(localStorage.getItem('compzona:favorites'))[0]))
      .toMatchObject({ mainImage: missing, price: 1000, salePrice: 900 })
  })
}

test('product with no media still has a labeled neutral gallery', async ({ page }) => {
  await frontendFixture(page, { products: [{ ...fixtureProduct, mainImage: '', images: [] }] })
  await page.goto('/product/42')
  const image = page.locator('.stage img.main')
  await expect(image).toHaveAttribute('src', /icons\/hardora-placeholder\.svg$/)
  await expect.poll(() => image.evaluate(img => img.complete && img.naturalWidth > 0)).toBe(true)
  await expect(page.getByRole('heading', { name: fixtureProduct.title }).first()).toBeVisible()
})

test('admin serves its own approved images under the configured base path', async ({ page, request }) => {
  const product = { ...fixtureProduct, mainImage: '/uploads/explicit-missing-demo.png' }
  await frontendFixture(page, { authenticated: true, products: [product] })
  await page.route('**/uploads/explicit-missing-demo.png', route => route.fulfill({ status: 404, body: '' }))
  await page.goto(adminUrl)
  const image = page.locator('.products-table img').first()
  await expect(image).toHaveAttribute('src', /manage-editor-portal-isr\/icons\/hardora-placeholder\.svg$/)
  await expect.poll(() => image.evaluate(img => img.complete && img.naturalWidth > 0)).toBe(true)
  for (const asset of ['hardora-mark.svg', 'icons/hardora-placeholder.svg', 'icons/ui/sliders.svg']) {
    const result = await request.get(adminUrl + asset)
    expect(result.ok()).toBe(true)
    expect(result.headers()['content-type']).toContain('image/svg+xml')
    expect(await result.text()).toContain('<svg')
  }
})
