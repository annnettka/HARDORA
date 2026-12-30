import { expect, test } from '@playwright/test'
import { adminUrl, frontendFixture } from './fixtures/frontend.js'

test('admin logout sends the bearer for server revocation before clearing tab state', async ({ page }) => {
  let revoked = false
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (path === '/api/admin/auth/logout') {
        expect(route.request().method()).toBe('POST')
        expect(route.request().headers().authorization).toBe('Bearer synthetic-browser-token')
        revoked = true
        await route.fulfill({ status: 204, body: '' })
        return true
      }
      return false
    }
  })
  await page.goto(adminUrl)
  await page.getByRole('button', { name: 'Вийти', exact: true }).click()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  expect(revoked).toBe(true)
  expect(await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))).toBeNull()
})

test('a rejected bearer returns the admin workspace to login and discards stale state', async ({ page }) => {
  let expired = false
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (expired && path === '/api/products') { await route.fulfill({ status: 401, json: {} }); return true }
      return false
    }
  })
  await page.goto(adminUrl)
  await expect(page.locator('.products-table')).toBeVisible()
  expired = true
  await page.getByRole('button', { name: 'Фільтр', exact: true }).click()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  await expect(page.getByRole('alert')).toContainText('Сесія завершилась')
  await expect(page.locator('.products-table')).toHaveCount(0)
  expect(await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))).toBeNull()
})

test('failed logout revocation is reported honestly while local state is cleared', async ({ page }) => {
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (path === '/api/admin/auth/logout') { await route.fulfill({ status: 503, json: {} }); return true }
      return false
    }
  })
  await page.goto(adminUrl)
  await page.getByRole('button', { name: 'Вийти', exact: true }).click()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  await expect(page.getByRole('alert')).toContainText('відкликання не підтверджено')
  expect(await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))).toBeNull()
})

test('a late rejection for an old bearer cannot clear a replacement session', async ({ page }) => {
  let hold = false, pending
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (hold && path === '/api/products') { pending = route; return true }
      return false
    }
  })
  await page.goto(adminUrl)
  await expect(page.locator('.products-table')).toBeVisible()
  hold = true
  await page.evaluate(async () => {
    const { default: api } = await import('/manage-editor-portal-isr/api.js')
    window.oldAdminRequest = api.list().catch(() => { })
    api.auth.acceptToken('replacement-browser-token')
  })
  await expect.poll(() => !!pending).toBe(true)
  await pending.fulfill({ status: 401, json: {} })
  await page.evaluate(() => window.oldAdminRequest)
  await expect(page.locator('.products-table')).toBeVisible()
  expect(await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))).toBe('replacement-browser-token')
})

test('an obsolete logout cannot clear a newer login after expiry', async ({ page }) => {
  let pending, expire = false
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (path === '/api/admin/auth/logout') { pending = route; return true }
      if (expire && path === '/api/products') { expire = false; await route.fulfill({ status: 401, json: {} }); return true }
      if (path === '/api/admin/auth/login') { await route.fulfill({ json: { token: 'replacement-browser-token' } }); return true }
      return false
    }
  })
  await page.goto(adminUrl)
  await page.getByRole('button', { name: 'Вийти', exact: true }).click()
  await expect.poll(() => !!pending).toBe(true)
  expire = true
  await page.getByRole('button', { name: 'Фільтр', exact: true }).click()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  await page.getByLabel('Логін', { exact: true }).fill('synthetic-user')
  await page.getByLabel('Пароль', { exact: true }).fill('synthetic-fixture-password')
  await page.getByRole('button', { name: 'Увійти', exact: true }).click()
  await expect(page.locator('.products-table')).toBeVisible()
  await pending.fulfill({ status: 204, body: '' }).catch(() => { }) // Obsolete fetch may already be aborted.
  await expect(page.locator('.products-table')).toBeVisible()
  expect(await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))).toBe('replacement-browser-token')
})
