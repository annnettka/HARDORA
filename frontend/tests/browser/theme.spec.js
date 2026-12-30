import { expect, test } from '@playwright/test'
import { frontendFixture, adminUrl } from './fixtures/frontend.js'

async function contrast(locator) {
  return locator.evaluate(element => {
    const rgb = value => value.match(/[\d.]+/g).slice(0, 3).map(Number)
    const luminance = values => values.map(value => { const channel = value / 255; return channel <= .04045 ? channel / 12.92 : ((channel + .055) / 1.055) ** 2.4 }).reduce((sum, value, index) => sum + value * [.2126, .7152, .0722][index], 0)
    const style = getComputedStyle(element)
    const fg = luminance(rgb(style.color)), bg = luminance(rgb(style.backgroundColor))
    return (Math.max(fg, bg) + .05) / (Math.min(fg, bg) + .05)
  })
}

test('theme toggles with keyboard, persists across reload and navigation, and returns to light', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/')
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light')
  const toggle = page.getByRole('button', { name: 'Увімкнути темну тему', exact: true })
  await toggle.focus()
  await page.keyboard.press('Space')
  await expect(page.getByRole('button', { name: 'Увімкнути світлу тему', exact: true })).toHaveAttribute('aria-pressed', 'true')
  expect(await page.evaluate(() => localStorage.getItem('hardora:theme'))).toBe('dark')
  await page.reload()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark')
  await page.locator('.main-nav').getByRole('link', { name: 'Системні блоки', exact: true }).click()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark')
  await page.getByRole('button', { name: 'Увімкнути світлу тему', exact: true }).click()
  await page.reload()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light')
})

test('theme stays usable when local storage access is denied', async ({ page }) => {
  await frontendFixture(page)
  await page.addInitScript(() => Object.defineProperty(window, 'localStorage', { get() { throw new DOMException('Denied', 'SecurityError') } }))
  const errors = []
  page.on('pageerror', error => errors.push(error.message))
  await page.goto('/')
  await page.getByRole('button', { name: 'Увімкнути темну тему', exact: true }).click()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark')
  expect(errors).toEqual([])
})

test('same-origin tabs synchronize storage updates and reject invalid theme values', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/')
  const other = await page.context().newPage()
  await frontendFixture(other)
  await other.goto('/about')
  await page.getByRole('button', { name: 'Увімкнути темну тему', exact: true }).click()
  await expect(other.locator('html')).toHaveAttribute('data-theme', 'dark')
  await expect(other.getByRole('button', { name: 'Увімкнути світлу тему', exact: true })).toHaveAttribute('aria-pressed', 'true')
  await page.evaluate(() => localStorage.setItem('hardora:theme', 'invalid'))
  await expect(other.locator('html')).toHaveAttribute('data-theme', 'light')
  await other.close()
})

for (const theme of ['light', 'dark']) {
  test(theme + ' theme: product actions and body text meet sampled contrast', async ({ page }) => {
    await frontendFixture(page)
    await page.addInitScript(theme => localStorage.setItem('hardora:theme', theme), theme)
    await page.goto('/product/42')
    const action = page.getByRole('button', { name: 'ДОДАТИ У КОШИК', exact: true }).filter({ visible: true }).first()
    await expect(action).toBeVisible()
    expect(await contrast(action)).toBeGreaterThanOrEqual(4.5)
    expect(await contrast(page.locator('body'))).toBeGreaterThanOrEqual(7)
  })

  test(theme + ' theme: mobile pages, category dialog and focus remain usable', async ({ page }) => {
    await page.setViewportSize({ width: 390, height: 844 })
    await frontendFixture(page)
    await page.addInitScript(theme => localStorage.setItem('hardora:theme', theme), theme)
    for (const path of ['/', '/systems', '/parts', '/peripherals', '/product/42', '/favorites', '/account', '/checkout', '/configurator', '/contacts']) {
      await page.goto(path)
      await expect(page.locator('html')).toHaveAttribute('data-theme', theme)
      expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), path).toBe(true)
    }
    const menu = page.getByRole('button', { name: 'Категорії', exact: true })
    await menu.click()
    const dialog = page.getByRole('dialog', { name: 'Категорії', exact: true })
    await expect(dialog).toBeVisible()
    await page.keyboard.press('Escape')
    await expect(dialog).toHaveCount(0)
    await expect(menu).toBeFocused()
  })

  test(theme + ' theme: admin editor shares theme tokens', async ({ page }) => {
    await frontendFixture(page, { authenticated: true })
    await page.addInitScript(theme => localStorage.setItem('hardora:theme', theme), theme)
    await page.goto(adminUrl)
    await expect(page.locator('html')).toHaveAttribute('data-theme', theme)
    await page.getByText('Phase 4 catalog fixture', { exact: true }).click()
    await expect(page.getByPlaceholder('Напр., Gaming PC 1')).toBeVisible()
    const difference = await page.locator('.drawer').evaluate(element => ({ fill: getComputedStyle(element).backgroundColor, text: getComputedStyle(element).color }))
    expect(difference.fill).not.toBe(difference.text)
  })

  test(theme + ' theme: admin login toggle persists without authentication', async ({ page }) => {
    await frontendFixture(page)
    await page.goto(adminUrl)
    if (theme === 'dark') await page.getByRole('button', { name: 'Увімкнути темну тему', exact: true }).click()
    await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
    const action = page.getByRole('button', { name: 'Увійти', exact: true })
    expect(await contrast(action)).toBeGreaterThanOrEqual(4.5)
    await page.locator('.theme-toggle').click()
    expect(await page.evaluate(() => localStorage.getItem('hardora:theme'))).toBe(theme === 'dark' ? 'light' : 'dark')
    await page.reload()
    await expect(page.locator('html')).toHaveAttribute('data-theme', theme === 'dark' ? 'light' : 'dark')
  })
}

test('header search reaches the existing server catalog and preserves the submitted query', async ({ page }) => {
  let request
  await frontendFixture(page, { handler: async (route, path) => { if (path === '/api/products/search') request = route.request().postDataJSON(); return false } })
  await page.goto('/contacts')
  await page.getByRole('searchbox', { name: 'Знайти системний блок', exact: true }).fill('Ryzen')
  await page.getByRole('button', { name: 'Шукати системні блоки', exact: true }).click()
  await expect(page).toHaveURL(/\/systems\?q=Ryzen$/)
  await expect.poll(() => request?.search).toBe('Ryzen')
})

test('desktop header has distinct utility, search and navigation rows within the viewport', async ({ page }) => {
  await page.setViewportSize({ width: 1440, height: 960 })
  await frontendFixture(page)
  await page.goto('/')
  const row = await page.locator('.header-row').boundingBox(), nav = await page.locator('.main-nav').boundingBox()
  const search = await page.locator('.header-search').boundingBox()
  expect(nav.y).toBeGreaterThanOrEqual(row.y + row.height)
  expect(search.width).toBeGreaterThan(300)
  expect(row.x).toBeGreaterThanOrEqual(24)
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true)
})
