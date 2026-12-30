import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureOrder } from './fixtures/frontend.js'

test('switching order drawers ignores an older detail response', async ({ page }) => {
  let finish, delivered = false
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path === '/api/orders/42') {
        await new Promise(resolve => { finish = resolve })
        await route.fulfill({ json: { ...fixtureOrder, id: 42 } }).catch(() => { })
        delivered = true
        return true
      }
      if (path === '/api/orders/43') { await route.fulfill({ json: { ...fixtureOrder, id: 43 } }); return true }
      return false
    }
  })
  await page.goto('/tests/browser/harness.html?family=order')
  await expect.poll(() => !!finish).toBe(true)
  await page.getByRole('button', { name: 'Switch to 43' }).click()
  await expect(page.locator('.order-id')).toHaveText('Замовлення #43')
  finish()
  await expect.poll(() => delivered).toBe(true)
  await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve))))
  await expect(page.locator('.order-id')).toHaveText('Замовлення #43')
})

test('a late status update cannot close or reload a newer order session', async ({ page }) => {
  let finish
  const writes = []
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (!/^\/api\/orders\/\d+$/.test(path)) return false
      const id = Number(path.split('/').at(-1))
      if (route.request().method() === 'PUT') {
        writes.push({ id, body: route.request().postDataJSON() })
        await new Promise(resolve => { finish = resolve })
        await route.fulfill({ json: { ...fixtureOrder, id, status: 'processing', version: 'NEXT' } })
      } else await route.fulfill({ json: { ...fixtureOrder, id } })
      return true
    }
  })
  await page.goto('/tests/browser/harness.html?family=order')
  await page.getByRole('button', { name: 'Перенести в обробку' }).click()
  await expect.poll(() => !!finish).toBe(true)
  await page.getByRole('button', { name: 'Switch to 43' }).click()
  await expect(page.locator('.order-id')).toHaveText('Замовлення #43')
  const completed = page.waitForResponse(response => response.request().method() === 'PUT')
  finish()
  await (await completed).finished()
  await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve))))
  await expect(page.locator('#saved')).toHaveText('0')
  await expect(page.getByRole('button', { name: 'Перенести в обробку' })).toBeEnabled()
  expect(writes).toEqual([{ id: 42, body: { status: 'processing', version: fixtureOrder.version } }])
})
