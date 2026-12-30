import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

for (const [route, type] of [['/parts', 'part'], ['/peripherals', 'peripheral']]) {
  test(`${type} card recovers from a failed source using an existing local fallback image`, async ({ page }) => {
    await frontendFixture(page, { products: [{ ...fixtureProduct, productType: type, mainImage: '/missing-catalog-image.png', images: [] }] })
    await page.goto(route)
    const image = page.getByRole('img', { name: fixtureProduct.title, exact: true }).first()
    await expect(image).toBeVisible()
    await expect.poll(() => image.evaluate(element => element.complete && element.naturalWidth > 0)).toBe(true)
  })
}
