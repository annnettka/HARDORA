import { expect, test } from '@playwright/test'
import { adminUrl, frontendFixture, fixtureProduct } from './fixtures/frontend.js'

test('admin editor exposes associated fields and traps keyboard focus then returns it', async ({ page }) => {
  await frontendFixture(page, { authenticated: true })
  await page.goto(adminUrl)
  const row = page.getByRole('button', { name: fixtureProduct.title, exact: true })
  await row.focus()
  await row.press('Enter')
  const dialog = page.getByRole('dialog', { name: 'Редагування', exact: true })
  await expect(dialog).toBeVisible()
  await expect(page.getByLabel('Назва', { exact: true })).toHaveValue(fixtureProduct.title)
  const controls = dialog.locator('button:visible:not([disabled]),input:visible:not([disabled]),textarea:visible:not([disabled]),select:visible:not([disabled]),a[href]:visible')
  await controls.last().focus()
  await page.keyboard.press('Tab')
  await expect(controls.first()).toBeFocused()
  await page.keyboard.press('Shift+Tab')
  await expect(controls.last()).toBeFocused()
  await page.keyboard.press('Escape')
  await expect(dialog).toHaveCount(0)
  await expect(row).toBeFocused()
})

test('mobile filters close with Escape and restore previous scroll and touch styles', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await frontendFixture(page)
  await page.goto('/systems')
  await page.evaluate(() => { document.body.style.touchAction = 'pan-y'; document.body.style.overflow = 'auto' })
  const trigger = page.getByRole('button', { name: /Фільтри/ }).first()
  await trigger.click()
  await expect(page.getByRole('dialog', { name: 'Фільтри', exact: true })).toBeVisible()
  await expect.poll(() => page.evaluate(() => document.body.style.touchAction)).toBe('none')
  await page.keyboard.press('Escape')
  await expect(page.getByRole('dialog')).toHaveCount(0)
  expect(await page.evaluate(() => [document.body.style.touchAction, document.body.style.overflow])).toEqual(['pan-y', 'auto'])
  await expect(trigger).toBeFocused()
})

test('review modal closes with Escape and returns keyboard focus to its trigger', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/product/42')
  const trigger = page.getByRole('button', { name: 'ЗАЛИШИТИ ВІДГУК', exact: true })
  await trigger.click()
  await expect(page.getByRole('dialog', { name: 'Залишити відгук', exact: true })).toBeVisible()
  await expect(page.getByLabel('Ваше ім’я', { exact: true })).toBeVisible()
  await page.keyboard.press('Escape')
  await expect(page.getByRole('dialog')).toHaveCount(0)
  await expect(trigger).toBeFocused()
})

test('blocked browser storage does not prevent admin login with an in-memory tab credential', async ({ page }) => {
  const errors = []
  page.on('pageerror', error => errors.push(error.message))
  await page.addInitScript(() => {
    for (const name of ['getItem', 'setItem', 'removeItem']) Storage.prototype[name] = () => { throw new DOMException('Denied', 'SecurityError') }
  })
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path === '/api/admin/auth/login') { await route.fulfill({ json: { token: 'synthetic-memory-token' } }); return true }
      if (path === '/api/admin/auth/me') {
        await route.fulfill(route.request().headers().authorization === 'Bearer synthetic-memory-token' ? { json: { role: 'Admin' } } : { status: 401, json: {} })
        return true
      }
      return false
    }
  })
  await page.goto(adminUrl)
  await page.getByLabel('Логін', { exact: true }).fill('fixture')
  await page.getByLabel('Пароль', { exact: true }).fill('synthetic-password')
  await page.getByRole('button', { name: 'Увійти', exact: true }).click()
  await expect(page.getByText(fixtureProduct.title, { exact: true })).toBeVisible()
  expect(errors).toEqual([])
})

test('duplicate SKU rejection preserves the PC draft instead of reloading it as a version conflict', async ({ page }) => {
  let reads = 0
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (path !== '/api/products/42') return false
      if (route.request().method() === 'PATCH') await route.fulfill({ status: 409, json: { code: 'duplicate_identity', message: 'SKU already exists' } })
      else { reads++; await route.fulfill({ json: fixtureProduct }) }
      return true
    }
  })
  await page.goto('/tests/browser/harness.html?family=pc')
  const title = page.getByLabel('Назва', { exact: true })
  await title.fill('Unsaved fixture draft')
  const notice = page.waitForEvent('dialog').then(async dialog => { expect(dialog.message()).toContain('SKU already exists'); await dialog.accept() })
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await notice
  await expect(title).toHaveValue('Unsaved fixture draft')
  expect(reads).toBe(1)
})

test('admin table deletion sends the current opaque version and refreshes the list', async ({ page }) => {
  const versions = []
  let deleted = false
  await frontendFixture(page, {
    authenticated: true, handler: async (route, path) => {
      if (path === '/api/products/42' && route.request().method() === 'DELETE') {
        versions.push(route.request().headers()['if-match'])
        deleted = true
        await route.fulfill({ json: { ok: true } })
        return true
      }
      if (path === '/api/products' && deleted) { await route.fulfill({ json: { items: [], total: 0, page: 1 } }); return true }
      return false
    }
  })
  await page.goto(adminUrl)
  const confirm = page.waitForEvent('dialog').then(async dialog => { expect(dialog.type()).toBe('confirm'); await dialog.accept() })
  await page.getByRole('button', { name: 'Видалити ' + fixtureProduct.title, exact: true }).click()
  await confirm
  await expect(page.getByText(fixtureProduct.title, { exact: true })).toHaveCount(0)
  expect(versions).toEqual(['"' + fixtureProduct.rowVersion + '"'])
})
