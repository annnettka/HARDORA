import { expect, test } from '@playwright/test'
import { frontendFixture } from './fixtures/frontend.js'

test('product gallery preserves image navigation, slideshow and Escape close', async ({ page }) => {
  await frontendFixture(page)
  await page.goto('/product/42')
  await page.locator('.stage .main').click()
  const box = page.locator('.lb')
  await expect(box).toBeVisible()
  await expect(box.locator('.lb-img')).toHaveAttribute('src', /placeholder/)
  await box.getByRole('button', { name: 'Вперед', exact: true }).click()
  await expect(box.locator('.lb-img')).toHaveAttribute('src', /hardora-studio\.png/)
  await box.getByRole('button', { name: 'Слайдшоу', exact: true }).click()
  await expect(box.getByRole('button', { name: 'Пауза', exact: true })).toBeVisible()
  await page.keyboard.press('Escape')
  await expect(box).toBeHidden()
  expect(await page.evaluate(() => document.documentElement.style.overflow)).toBe('')
})

test('review form keeps its existing local acknowledgement without creating an API review', async ({ page }) => {
  const mutations = []
  await frontendFixture(page, {
    handler: async (route, path) => {
      if (route.request().method() !== 'GET' && path !== '/api/products/search') mutations.push(path)
      return false
    }
  })
  await page.goto('/product/42')
  await page.getByRole('button', { name: 'ЗАЛИШИТИ ВІДГУК', exact: true }).click()
  const modal = page.locator('.reviewModal')
  await expect(modal).toBeVisible()
  await modal.getByPlaceholder('Ваше ім’я').fill('Local fixture')
  await modal.getByRole('button', { name: /Надіслати/ }).click()
  await expect(modal.locator('.reviewModalBody')).toHaveCount(0)
  await expect(modal).toBeHidden()
  expect(mutations).toEqual([])
})
