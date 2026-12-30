import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

for (const [route, productType, label, key] of [
  ['/systems', 'pc', 'AMD', 'cpuBrand'], ['/parts', 'part', 'AMD', 'brand'], ['/peripherals', 'peripheral', 'Philips', 'brand'],
]) {
  test(`${productType} filters retain their family contract`, async ({ page }) => {
    const queries = []
    await frontendFixture(page, {
      handler: async (route, path) => {
        if (path !== '/api/products/search') return false
        queries.push(route.request().postDataJSON())
        await route.fulfill({ json: { items: [{ ...fixtureProduct, productType }], total: 1, page: 1, pages: 1, facets: {} } })
        return true
      }
    })
    await page.goto(route)
    await page.getByLabel(label, { exact: true }).check()
    await expect.poll(() => queries.at(-1)?.filters?.[key]).toEqual([label])
    expect(queries.at(-1).productType).toBe(productType)
    expect(queries.at(-1).page).toBe(1)
  })
}

test('related product comparison uses shared saved state and survives navigation', async ({ page }) => {
  const related = { ...fixtureProduct, id: 43, title: 'Related fixture' }
  const errors = []
  page.on('pageerror', error => errors.push(error.message))
  await frontendFixture(page, {
    products: [fixtureProduct, related], handler: async (route, path) => {
      if (path !== '/api/products/similar/42') return false
      await route.fulfill({ json: [related] })
      return true
    }
  })
  await page.goto('/product/42')
  const card = page.locator('article').filter({ has: page.getByRole('link', { name: 'Related fixture', exact: true }) })
  await card.getByTitle('Додати до порівняння').click()
  await expect(card.getByTitle('Прибрати з порівняння')).toBeVisible()
  await page.goto('/account')
  await expect(page.getByText('Related fixture', { exact: true }).first()).toBeVisible()
  expect(errors).toEqual([])
})
