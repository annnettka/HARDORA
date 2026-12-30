import { expect, test } from '@playwright/test'
import { admin, apiOrigin, username } from './fixture.mjs'

test('real admin UI logout revokes the captured session and reload stays signed out', async ({ page, request }) => {
  await page.route('**/*', route => new URL(route.request().url()).hostname === '127.0.0.1' ? route.continue() : route.abort())
  await page.goto(admin)
  await page.getByLabel('Логін', { exact: true }).fill(username)
  await page.getByLabel('Пароль', { exact: true }).fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти', exact: true }).click()
  await expect(page.getByRole('button', { name: 'Вийти', exact: true })).toBeVisible()
  const token = await page.evaluate(() => sessionStorage.getItem('compzona_admin_token'))
  expect(token).toBeTruthy()
  await page.getByRole('button', { name: 'Вийти', exact: true }).click()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
  expect((await request.get(apiOrigin + '/api/admin/auth/me', { headers: { authorization: 'Bearer ' + token } })).status()).toBe(401)
  await page.reload()
  await expect(page.getByLabel('Логін', { exact: true })).toBeVisible()
})
