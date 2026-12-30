import { expect, test } from '@playwright/test'
import { mkdirSync } from 'node:fs'
import { resolve } from 'node:path'
import { adminUrl, fixtureProduct, frontendFixture } from '../browser/fixtures/frontend.js'

test.use({ viewport: { width: 1440, height: 960 }, reducedMotion: 'reduce', locale: 'uk-UA', timezoneId: 'Europe/Kyiv' })
const demo = { ...fixtureProduct, title: 'HARDORA Studio — Demo', sku: 'DEMO-001', mainImage: 'http://127.0.0.1:5174/images/hardora-studio.png', images: ['http://127.0.0.1:5174/images/hardora-studio.png'] }
for (const [name, path, theme] of [['home-light', '/', 'light'], ['home-dark', '/', 'dark'], ['catalog', '/systems', 'light'], ['product', '/product/42', 'light'], ['configurator', '/configurator', 'dark'], ['cart', '/checkout', 'light'], ['admin', adminUrl, 'light']]) {
  test('publication synthetic screenshot: ' + name, async ({ page }) => {
    await frontendFixture(page, {
      authenticated: name === 'admin', products: [demo], handler: async (route, routePath) => {
        if (routePath !== '/api/cart') return false
        await route.fulfill({ json: { items: [{ id: 1, productId: 42, title: demo.title, qty: 1, price: 900, image: demo.mainImage }], subtotal: 900 } })
        return true
      }
    })
    await page.addInitScript(theme => localStorage.setItem('hardora:theme', theme), theme)
    await page.goto(path)
    await expect(page.locator('html')).toHaveAttribute('data-theme', theme)
    if (name === 'admin') await expect(page.locator('.products-table')).toBeVisible()
    else await expect(page.locator('.logo-text')).toHaveText('HARDORA')
    await page.evaluate(async () => {
      await document.fonts.ready
      // Start lazy image requests explicitly for deterministic capture, without substituting assets.
      for (const image of document.images) image.loading = 'eager'
    })
    await expect.poll(() => page.locator('img').evaluateAll(images => images
      .filter(image => image.getClientRects().length && image.getAttribute('src'))
      .every(image => image.complete && image.naturalWidth > 0))).toBe(true)
    mkdirSync(resolve('../docs/screenshots'), { recursive: true })
    await page.screenshot({ path: resolve('../docs/screenshots', name + '.png'), animations: 'disabled' })
  })
}
