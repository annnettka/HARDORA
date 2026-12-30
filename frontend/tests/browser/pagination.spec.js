import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

test('systems paging appends the requested page and resets only when criteria change', async ({ page }) => {
  const queries = []
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path !== '/api/products/search') return false
      const query = route.request().postDataJSON()
      queries.push(query)
      await route.fulfill({ json: { items: [{ ...fixtureProduct, id: 41 + query.page, title: 'Page ' + query.page }], total: 61, page: query.page, pages: 3, facets: {} } })
      return true
    }
  })
  await page.goto('/systems')
  await expect(page.getByRole('link', { name: 'Page 1', exact: true })).toBeVisible()
  await page.getByRole('button', { name: /Показати ще/ }).click()
  await expect(page.getByRole('link', { name: 'Page 2', exact: true })).toBeVisible()
  await expect(page.getByRole('link', { name: 'Page 1', exact: true })).toBeVisible()
  expect(queries.map(query => query.page)).toEqual([1, 2])
  await page.getByRole('button', { name: 'Ігрові ПК', exact: true }).click()
  await expect.poll(() => queries.at(-1)?.category).toBe('gamepc')
  expect(queries.at(-1).page).toBe(1)
})
