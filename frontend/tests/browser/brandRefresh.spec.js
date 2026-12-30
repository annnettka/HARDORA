import { expect, test } from '@playwright/test'
import { frontendFixture, adminUrl } from './fixtures/frontend.js'

for (const path of ['/', '/systems', '/parts', '/peripherals', '/contacts', '/about', '/delivery', '/payment', '/warranty', '/returns', '/offer', '/confidentiality']) {
  test('HARDORA identity and page health: ' + path, async ({ page }) => {
    const errors = []
    page.on('pageerror', error => errors.push(error.message))
    await frontendFixture(page)
    await page.goto(path)
    await expect(page.locator('.logo-text')).toHaveText('HARDORA')
    await expect(page).toHaveTitle(/HARDORA/)
    await expect(page.locator('link[rel=canonical]')).toHaveAttribute('href', /^https:\/\/hardora\.example\//)
    await expect(page.locator('body')).not.toContainText(/comp+p?zona|компзона|dev\.murrr|kqlmn1/i)
    expect(errors).toEqual([])
  })
}

test('public contacts are consistently labeled portfolio examples and use sanitized destinations', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/contacts')
  await expect(page.getByText(/вигадані приклади для портфоліо/)).toBeVisible()
  for (const link of await page.locator('a[href^="mailto:"]').all()) await expect(link).toHaveAttribute('href', 'mailto:hello@hardora.example')
  for (const link of await page.locator('a[href^="tel:"]').all()) await expect(link).toHaveAttribute('href', 'tel:+380977777777')
  expect(await page.locator('a[href*="kqlmn"],a[href*="comp_zona"],a[href*="facebook.com"],a[href*="youtube.com"]').count()).toBe(0)
  await expect(page.locator('.social--telegram')).toHaveAttribute('href', 'https://hardora.example/social/telegram')
})

test('light surfaces and primary product action retain readable text contrast', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/product/42')
  const action = page.getByRole('button', { name: 'ДОДАТИ У КОШИК', exact: true }).filter({ visible: true }).first()
  await expect(action).toBeVisible()
  const result = await action.evaluate(element => {
    const rgb = value => value.match(/[\d.]+/g).slice(0, 3).map(Number)
    const luminance = values => values.map(value => { const channel = value / 255; return channel <= .04045 ? channel / 12.92 : ((channel + .055) / 1.055) ** 2.4 }).reduce((sum, value, index) => sum + value * [.2126, .7152, .0722][index], 0)
    const style = getComputedStyle(element), body = getComputedStyle(document.body)
    const text = luminance(rgb(style.color)), background = luminance(rgb(style.backgroundColor))
    return { contrast: (Math.max(text, background) + .05) / (Math.min(text, background) + .05), bodyLuminance: luminance(rgb(body.backgroundColor)) }
  })
  expect(result.contrast).toBeGreaterThanOrEqual(4.5)
  expect(result.bodyLuminance).toBeGreaterThan(.85)
})

test('mobile pages retain horizontal bounds after the light-theme refresh', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await frontendFixture(page)
  for (const path of ['/', '/systems', '/parts', '/peripherals', '/product/42', '/checkout', '/configurator', '/contacts']) {
    await page.goto(path)
    await expect(page.locator('.logo-text')).toBeVisible()
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), path).toBe(true)
  }
})

test('mobile hero action remains inside its panel and separate from slider controls', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await page.emulateMedia({ reducedMotion: 'reduce' })
  await frontendFixture(page)
  await page.goto('/')
  const panel = page.locator('.slider.secondary')
  const link = panel.locator('.slide').first().getByRole('link', { name: /До колекції/ })
  const bounds = await panel.boundingBox(), action = await link.boundingBox()
  expect(action.y + action.height).toBeLessThanOrEqual(bounds.y + bounds.height - 40)
  await link.click()
  await expect(page).toHaveURL(/\/peripherals$/)
})

test('admin login presents HARDORA and retains its labeled credentials', async ({ page }) => {
  await frontendFixture(page)
  await page.goto(adminUrl)
  await expect(page.locator('.auth-brand')).toContainText('HARDORA')
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  await expect(page.getByLabel('Пароль', { exact: true })).toBeVisible()
})

test('reduced motion disables banner autoplay while preserving manual navigation', async ({ page }) => {
  await page.emulateMedia({ reducedMotion: 'reduce' })
  await frontendFixture(page)
  await page.addInitScript(() => {
    const start = window.setInterval.bind(window)
    window.bannerAutoplays = 0
    window.setInterval = (handler, interval, ...args) => {
      if ([4500, 5200].includes(interval)) window.bannerAutoplays++
      return start(handler, interval, ...args)
    }
  })
  await page.goto('/')
  const tabs = page.getByRole('tablist', { name: 'Слайди головного банера', exact: true }).getByRole('tab')
  await expect(tabs.first()).toHaveAttribute('aria-selected', 'true')
  const colors = await tabs.evaluateAll(elements => elements.map(element => getComputedStyle(element).backgroundColor))
  expect(colors[0]).not.toBe(colors[1])
  expect(await page.evaluate(() => window.bannerAutoplays)).toBe(0)
  await tabs.nth(1).click()
  await expect(tabs.nth(1)).toHaveAttribute('aria-selected', 'true')
  await expect(page.getByRole('link', { name: 'Знайти свій ПК', exact: true })).toHaveCount(0)
  await expect(page.getByRole('link', { name: 'Створити збірку', exact: true })).toBeVisible()
})

for (const path of ['/systems', '/parts', '/peripherals']) {
  test('catalog skeleton contrast while loading: ' + path, async ({ page }) => {
    let release
    await frontendFixture(page, {
      handler: async (route, path) => {
        if (path !== '/api/products/search') return false
        await new Promise(resolve => { release = resolve })
        await route.fulfill({ json: { items: [], total: 0, page: 1, pages: 1 } })
        return true
      }
    })
    await page.goto(path)
    const line = page.locator('.skeleton .s-line').first()
    await expect(line).toBeVisible()
    try {
      const difference = await line.evaluate(element => {
        const channels = value => value.match(/[\d.]+/g).map(Number)
        const fill = channels(getComputedStyle(element).backgroundColor)
        const card = channels(getComputedStyle(element.closest('.skeleton')).backgroundColor)
        const alpha = fill[3] ?? 1
        return fill.slice(0, 3).reduce((sum, channel, index) => sum + Math.abs(channel * alpha + card[index] * (1 - alpha) - card[index]), 0)
      })
      expect(difference).toBeGreaterThan(15)
    } finally { release() }
  })
}

test('mobile admin keeps table scrolling within the workspace', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await frontendFixture(page, { authenticated: true })
  await page.goto(adminUrl)
  await expect(page.locator('.products-table')).toBeVisible()
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true)
  expect(await page.locator('.products-table').evaluate(element => element.scrollWidth > element.clientWidth)).toBe(true)
})
