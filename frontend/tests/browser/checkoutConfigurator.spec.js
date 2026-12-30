import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

test('saved configurator selections restore supported legacy CPU and motherboard aliases', async ({ page }) => {
  await page.addInitScript(() => localStorage.setItem('compzona_cfg_v3', JSON.stringify({ cpu: 42, mobo: 43 })))
  const products = [
    { ...fixtureProduct, id: 42, title: 'Legacy CPU fixture', productType: 'part', partKind: 'cpu', cpu: { socket: 'AM5' } },
    { ...fixtureProduct, id: 43, title: 'Legacy board fixture', productType: 'part', partKind: 'motherboard', motherboard: { socket: 'AM5' } },
  ]
  await frontendFixture(page, { products })
  await page.goto('/configurator')
  await expect(page.locator('.slot-selected__title').filter({ hasText: 'Legacy CPU fixture' })).toBeVisible()
  await expect(page.locator('.slot-selected__title').filter({ hasText: 'Legacy board fixture' })).toBeVisible()
  await expect(page.locator('.hero-chip strong').first()).toHaveText('2/5')
})

test('configurator requests only an opened category and cancels a closed picker', async ({ page }) => {
  const queries = []
  let finish
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path !== '/api/products/search') return false
      queries.push(route.request().postDataJSON())
      await new Promise(resolve => { finish = resolve })
      await route.fulfill({ json: { items: [], page: 1, pages: 1 } }).catch(() => { })
      return true
    }
  })
  await page.goto('/configurator')
  await expect(page.getByRole('heading', { name: 'Збери свій ПК' })).toBeVisible()
  expect(queries).toEqual([])
  await page.locator('.slot-card').first().getByRole('button', { name: 'Обрати', exact: true }).click()
  await expect.poll(() => queries.length).toBe(1)
  expect(queries[0].category).toBe('Процесори')
  await page.locator('.picker-close').click()
  finish()
  await expect(page.locator('.picker-overlay')).toHaveCount(0)
  expect(queries).toHaveLength(1)
})

test('a delayed saved build cannot undo a reset made while restoration was loading', async ({ page }) => {
  let finish
  await page.addInitScript(() => localStorage.setItem('compzona_cfg_v3', JSON.stringify({ cpu: 42 })))
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path !== '/api/products/42') return false
      await new Promise(resolve => { finish = resolve })
      await route.fulfill({ json: { ...fixtureProduct, productType: 'part', partKind: 'Процесори', cpu: { socket: 'AM5' } } })
      return true
    }
  })
  await page.goto('/configurator')
  await expect.poll(() => !!finish).toBe(true)
  await page.getByRole('button', { name: 'Скинути все', exact: true }).click()
  finish()
  await expect(page.locator('.hero-chip strong').first()).toHaveText('0/5')
  await expect(page.locator('.slot-selected')).toHaveCount(0)
})

test('editing a promo code prevents a late quote from restoring a stale discount', async ({ page }) => {
  let finish
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path !== '/api/orders/quote') return false
      await new Promise(resolve => { finish = resolve })
      await route.fulfill({ json: { total: 1, discount: 899, promoApplied: true, discountPercent: 99 } }).catch(() => { })
      return true
    }
  })
  await page.goto('/checkout')
  const input = page.getByPlaceholder('Введіть код')
  await input.fill('COMPZONA7')
  await page.getByRole('button', { name: 'ОК', exact: true }).click()
  await expect.poll(() => !!finish).toBe(true)
  await input.fill('NEW')
  finish()
  await expect(page.getByText(/Знижку застосовано/)).toHaveCount(0)
  await expect(page.locator('.summary-final')).toContainText('900')
})

test('confirmed checkout arriving after navigation is recovered without another order POST', async ({ page }) => {
  let finish, posts = 0, cleared = false
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (path === '/api/orders') {
        posts++
        await new Promise(resolve => { finish = resolve })
        cleared = true
        await route.fulfill({ json: { id: 7, status: 'new' } })
        return true
      }
      if (path === '/api/cart' && cleared) { await route.fulfill({ json: { items: [] } }); return true }
      return false
    }
  })
  await page.goto('/checkout')
  await page.getByPlaceholder('Вкажіть прізвище').fill('Fixture')
  await page.getByPlaceholder('Вкажіть ім’я').fill('Buyer')
  await page.getByPlaceholder('+38...').fill('0000000000')
  await page.getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Самовивіз/ }).click()
  await page.locator('.step-card').filter({ has: page.getByRole('heading', { name: 'Доставка', exact: true }) }).getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Післяплата/ }).click()
  await page.getByRole('button', { name: 'Підтвердити замовлення' }).click()
  await expect.poll(() => !!finish).toBe(true)
  await page.getByRole('link', { name: '← Назад до покупок', exact: true }).click()
  finish()
  await expect(page).toHaveURL(/\/$/)
  await expect.poll(() => page.evaluate(() => sessionStorage.getItem('compzona_checkout_idem_key:confirmed'))).toBeTruthy()
  await page.getByRole('link', { name: 'Кошик', exact: true }).first().click()
  await expect(page.getByRole('heading', { name: 'Дякуємо за ваше замовлення' })).toBeVisible()
  expect(posts).toBe(1)
  await expect.poll(() => page.evaluate(() => sessionStorage.getItem('compzona_checkout_idem_key:confirmed'))).toBeNull()
})
