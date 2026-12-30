import { expect, test } from '@playwright/test'
import { frontendFixture, fixtureProduct } from './fixtures/frontend.js'

test('home featured gallery keeps its image policy and keyboard close behavior', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/')
  const card = page.locator('article.card').filter({ has: page.getByRole('link', { name: fixtureProduct.title, exact: true }) }).first()
  await expect(card).toBeVisible()
  await card.locator('.thumb').click()
  const gallery = page.getByRole('dialog', { name: 'Галерея товару', exact: true })
  await expect(gallery).toBeVisible()
  await expect(gallery.locator('.lb-img')).toHaveAttribute('src', /placeholder/)
  await gallery.getByRole('button', { name: 'Вперед', exact: true }).click()
  await expect(gallery.locator('.lb-img')).toHaveAttribute('src', /hardora-studio\.png/)
  await page.keyboard.press('Escape')
  await expect(gallery).toBeHidden()
  await card.getByRole('link', { name: fixtureProduct.title, exact: true }).click()
  await expect(page).toHaveURL(/\/product\/42$/)
})

test('home banner tabs support arrow navigation and their autoplay timers stop on route disposal', async ({ page }) => {
  await frontendFixture(page)
  await page.addInitScript(() => {
    const start = window.setInterval.bind(window), stop = window.clearInterval.bind(window)
    window.bannerTimers = new Set()
    window.setInterval = (handler, interval, ...args) => {
      const id = start(handler, interval, ...args)
      if ([4500, 5200].includes(interval)) window.bannerTimers.add(id)
      return id
    }
    window.clearInterval = id => { window.bannerTimers.delete(id); return stop(id) }
  })
  await page.goto('/')
  await expect.poll(() => page.evaluate(() => window.bannerTimers.size)).toBe(2)
  const tabs = page.getByRole('tablist', { name: 'Слайди головного банера', exact: true }).getByRole('tab')
  await tabs.first().focus()
  await page.keyboard.press('ArrowRight')
  await expect(tabs.nth(1)).toHaveAttribute('aria-selected', 'true')
  await expect(tabs.nth(1)).toBeFocused()
  await page.getByRole('link', { name: 'Системні блоки', exact: true }).first().click()
  await expect(page).toHaveURL(/\/systems$/)
  await expect.poll(() => page.evaluate(() => window.bannerTimers.size)).toBe(0)
})
