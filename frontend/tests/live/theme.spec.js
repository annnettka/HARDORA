import { expect, test } from '@playwright/test'
import { admin } from './fixture.mjs'

test('production theme entries load on both origins and retain catalog connectivity', async ({ page }) => {
  const errors = [], failedScripts = []
  page.on('pageerror', error => errors.push(error.message))
  page.on('response', response => { if (response.request().resourceType() === 'script' && response.status() >= 400) failedScripts.push(response.url()) })
  await page.route('**/*', route => new URL(route.request().url()).hostname === '127.0.0.1' ? route.continue() : route.abort())
  await page.goto('/systems')
  await expect(page.locator('article.card').first()).toBeVisible()
  await page.getByRole('button', { name: 'Увімкнути темну тему', exact: true }).click()
  await page.reload()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark')
  await expect(page.locator('article.card').first()).toBeVisible()
  await page.goto(admin)
  // Preferences are deliberately origin-local; dev and production deployment origins may differ.
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light')
  await page.getByRole('button', { name: 'Увімкнути темну тему', exact: true }).click()
  await page.reload()
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark')
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  expect(errors).toEqual([])
  expect(failedScripts).toEqual([])
})
