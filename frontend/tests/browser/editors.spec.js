import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

const titleInput = { pc: 'Напр., Gaming PC 1', part: 'Напр., Відеокарта RTX 4060', peripheral: 'Назва товару' }
const product = (family, id = 42) => ({
  ...fixtureProduct, id, title: 'Editor ' + id, productType: family,
  partKind: 'Процесори', peripheralKind: 'Монітори', cpu: { brand: 'AMD', socket: 'AM5', family: 'Hidden family', promo: ['Keep'] },
  monitor: { brand: 'AMD', resolution: '1920x1080' },
})
const harness = family => `/tests/browser/harness.html?family=${family}`

for (const family of ['pc', 'part', 'peripheral']) {
  test(`${family} editor cancels late loads while switching the current product`, async ({ page }) => {
    let release, complete
    const wait = new Promise(resolve => { release = resolve })
    const completed = new Promise(resolve => { complete = resolve })
    let started
    const entered = new Promise(resolve => { started = resolve })
    await frontendFixture(page, {
      handler: async (route, path) => {
        if (path === '/api/products/42') {
          started()
          await wait
          await route.fulfill({ json: product(family) }).catch(() => { }) // A cancelled browser read may already be closed.
          complete()
          return true
        }
        if (path === '/api/products/43') { await route.fulfill({ json: product(family, 43) }); return true }
        return false
      }
    })
    await page.goto(harness(family))
    await entered
    await page.getByRole('button', { name: 'Switch to 43' }).click()
    await expect(page.getByPlaceholder(titleInput[family])).toHaveValue('Editor 43')
    release()
    await completed
    await expect(page.getByPlaceholder(titleInput[family])).toHaveValue('Editor 43')
    await expect(page.locator('#saved')).toHaveText('0')
  })

  test(`${family} editor PATCH clears sale and omits unchanged inventory, tags and hidden fields`, async ({ page }) => {
    let body
    await frontendFixture(page, {
      handler: async (route, path) => {
        if (path !== '/api/products/42') return false
        if (route.request().method() === 'PATCH') body = route.request().postDataJSON()
        await route.fulfill({ json: product(family) })
        return true
      }
    })
    await page.goto(harness(family))
    await expect(page.getByPlaceholder(titleInput[family])).toHaveValue('Editor 42')
    await page.locator('input[type=number]').nth(1).fill('')
    await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
    await expect(page.locator('#saved')).toHaveText('1')
    expect(body).toEqual({ SalePrice: null, rowVersion: fixtureProduct.rowVersion })
  })
}

test('subtype chip removal updates the real model without a ref-unwrapping error', async ({ page }) => {
  const errors = [], patches = []
  page.on('pageerror', error => errors.push(error.message))
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path !== '/api/products/42') return false
      if (route.request().method() === 'PATCH') patches.push(route.request().postDataJSON())
      await route.fulfill({ json: product('part') })
      return true
    }
  })
  await page.goto(harness('part'))
  await expect(page.getByPlaceholder(titleInput.part)).toHaveValue('Editor 42')
  await page.locator('.chip[title="Прибрати"]').filter({ hasText: 'Keep' }).click()
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await expect(page.locator('#saved')).toHaveText('1')
  expect(errors).toEqual([])
  expect(patches).toEqual([{ Cpu: { promo: [] }, rowVersion: fixtureProduct.rowVersion }])
})

test('editor preserves the draft after a version conflict and reports upload failure', async ({ page }) => {
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path === '/api/uploads/data-url') { await route.fulfill({ status: 503, json: { message: 'Unavailable' } }); return true }
      if (path !== '/api/products/42') return false
      await route.fulfill(route.request().method() === 'PATCH' ? { status: 409, json: { code: 'stale_version' } } : { json: product('part') })
      return true
    }
  })
  await page.goto(harness('part'))
  const field = page.getByPlaceholder(titleInput.part)
  await expect(field).toHaveValue('Editor 42')
  const uploadDialog = page.waitForEvent('dialog').then(async dialog => { expect(dialog.message()).toContain('Не вдалося завантажити'); await dialog.accept() })
  await page.locator('input[type=file]').first().setInputFiles({ name: 'fixture.png', mimeType: 'image/png', buffer: Buffer.from('synthetic upload') })
  await uploadDialog
  await field.fill('Keep this draft')
  const conflict = page.waitForEvent('dialog').then(async dialog => { expect(dialog.message()).toContain('змінений іншим менеджером'); await dialog.accept() })
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await conflict
  await expect(field).toHaveValue('Keep this draft')
  await expect(page.locator('#saved')).toHaveText('0')
})
