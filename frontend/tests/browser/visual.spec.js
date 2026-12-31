import { expect, test, recordVisualReadiness } from '../visual/fixture.js'
import { adminUrl, fixtureProduct as originalProduct, frontendFixture } from './fixtures/frontend.js'

// Conceptual local demo media for design review; no real product is substituted in the application.
const fixtureProduct = { ...originalProduct, mainImage: '/images/hardora-studio.png', images: ['/images/hardora-studio.png', '/icons/hardora-placeholder.svg'] }

// Motion is set through supported context options in the canonical config; the old top-level field was ignored.
test.use({ viewport: { width: 1440, height: 960 }, timezoneId: 'Europe/Kyiv', locale: 'uk-UA' })
test.beforeEach(async ({ page }, testInfo) => {
  await page.addInitScript(theme => localStorage.setItem('hardora:theme', theme), testInfo.project.name === 'dark' ? 'dark' : 'light')
})

async function screenshot(page, name, testInfo) {
  await page.evaluate(() => document.fonts.ready)
  // Reveal existing intersection-observed footer/review sections before a full-page capture.
  await page.evaluate(async () => {
    for (let y = 0; y < document.documentElement.scrollHeight; y += 600) {
      window.scrollTo(0, y)
      await new Promise(requestAnimationFrame)
    }
    window.scrollTo(0, 0)
  })
  await recordVisualReadiness(page, testInfo)
  await page.screenshot({ path: testInfo.outputPath('viewport.png'), animations: 'disabled' })
  const expectation = name.startsWith('admin-') && name !== 'admin-login' ? ['phase-5', name + '.png'] : name + '.png'
  await expect(page).toHaveScreenshot(expectation, {
    animations: 'disabled', caret: 'hide', fullPage: true, maxDiffPixels: 0,
  })
}

for (const [name, route, size] of [
  ['storefront-desktop', '/systems', { width: 1440, height: 960 }],
  ['storefront-mobile', '/systems', { width: 390, height: 844 }],
  ['product-detail', '/product/42', { width: 1440, height: 960 }],
  ['cart', '/checkout', { width: 1440, height: 960 }],
  ['configurator', '/configurator', { width: 1440, height: 960 }],
]) {
  test('visual preservation: ' + name, async ({ page }, testInfo) => {
    await page.setViewportSize(size)
    await frontendFixture(page, { products: [fixtureProduct] })
    await page.goto(route)
    if (route === '/systems') await expect(page.getByRole('link', { name: fixtureProduct.title }).first()).toBeVisible()
    if (route === '/product/42') await expect(page.getByRole('heading', { name: fixtureProduct.title, exact: true })).toBeVisible()
    if (route === '/checkout') await expect(page.getByText(fixtureProduct.title, { exact: true })).toBeVisible()
    if (route === '/configurator') await expect(page.locator('.slot-card').first()).toBeVisible()
    await screenshot(page, name, testInfo)
  })
}

test('visual preservation: admin-login', async ({ page }, testInfo) => {
  await frontendFixture(page, { products: [fixtureProduct] })
  await page.goto(adminUrl)
  await expect(page.getByPlaceholder('Логін')).toBeVisible()
  await screenshot(page, 'admin-login', testInfo)
})

test('visual preservation: admin-editor', async ({ page }, testInfo) => {
  await frontendFixture(page, { authenticated: true, products: [fixtureProduct] })
  await page.goto(adminUrl)
  await page.getByText(fixtureProduct.title, { exact: true }).click()
  await expect(page.getByPlaceholder('Напр., Gaming PC 1')).toHaveValue(fixtureProduct.title)
  await screenshot(page, 'admin-editor', testInfo)
})

test('visual preservation: admin-order', async ({ page }, testInfo) => {
  await frontendFixture(page, { authenticated: true, products: [fixtureProduct] })
  await page.goto(adminUrl)
  await page.getByRole('button', { name: /Всі замовлення/ }).click()
  await page.getByText('Fixture Buyer', { exact: true }).click()
  await expect(page.getByText('Замовлення #7', { exact: true })).toBeVisible()
  await screenshot(page, 'admin-order', testInfo)
})

// Intentional HARDORA review set; the original eight Phase 4 PNGs are kept untouched.
for (const [name, route, mobile] of [
  ['home-desktop', '/', false], ['home-mobile', '/', true],
  ['parts', '/parts', false], ['peripherals', '/peripherals', false],
  ['favorites', '/favorites', false], ['comparison', '/account', false],
  ['contacts', '/contacts', false], ['about', '/about', false],
  ['product-mobile', '/product/42', true],
]) {
  test('HARDORA visual: ' + name, async ({ page }, testInfo) => {
    if (mobile) await page.setViewportSize({ width: 390, height: 844 })
    const product = route === '/parts' ? { ...fixtureProduct, productType: 'part', partKind: 'Процесори', cpu: { brand: 'AMD', socket: 'AM5' } }
      : route === '/peripherals' ? { ...fixtureProduct, productType: 'peripheral', peripheralKind: 'Монітори', monitor: { brand: 'Philips', diagonal: '27' } } : fixtureProduct
    await page.addInitScript(product => {
      localStorage.setItem('compzona:favorites', JSON.stringify([product]))
      localStorage.setItem('compzona:compare', JSON.stringify([product]))
    }, product)
    await frontendFixture(page, { products: route === '/' ? [product, ...[43, 44, 45].map(id => ({ ...product, id, title: 'HARDORA Studio ' + id }))] : [product] })
    await page.goto(route)
    await expect(page.locator('.logo-text')).toHaveText('HARDORA')
    if (['/parts', '/peripherals', '/favorites'].includes(route)) await expect(page.locator('article.card, article.cz-card').first()).toBeVisible()
    if (route === '/account') await expect(page.locator('.compare-card').first()).toBeVisible()
    if (route === '/product/42') await expect(page.getByRole('heading', { name: product.title, exact: true })).toBeVisible()
    if (route === '/' && !mobile) await expect(page.getByRole('heading', { name: 'Технології, що пасують вам.', exact: true })).toBeVisible()
    await screenshot(page, name, testInfo)
  })
}

test('HARDORA visual: chat', async ({ page }, testInfo) => {
  await frontendFixture(page, { products: [fixtureProduct] })
  await page.goto('/contacts')
  await page.getByRole('button', { name: 'Відкрити чат', exact: true }).click()
  await expect(page.getByPlaceholder('Ваше ім’я')).toBeVisible()
  await screenshot(page, 'chat', testInfo)
})

test('HARDORA visual: admin-excel', async ({ page }, testInfo) => {
  await frontendFixture(page, { authenticated: true, products: [fixtureProduct] })
  await page.goto(adminUrl)
  await page.getByRole('button', { name: 'Excel', exact: true }).click()
  await expect(page.getByRole('dialog', { name: 'Excel товарів', exact: true })).toBeVisible()
  await screenshot(page, 'admin-excel', testInfo)
})

test('HARDORA visual: admin-mobile', async ({ page }, testInfo) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await frontendFixture(page, { authenticated: true, products: [fixtureProduct] })
  await page.goto(adminUrl)
  await expect(page.locator('.products-table')).toBeVisible()
  await screenshot(page, 'admin-mobile', testInfo)
})

for (const family of ['part', 'peripheral']) {
  test('HARDORA visual: admin-' + family, async ({ page }, testInfo) => {
    const product = { ...fixtureProduct, productType: family, partKind: 'Процесори', peripheralKind: 'Миші' }
    await frontendFixture(page, { authenticated: true, products: [product] })
    await page.goto(adminUrl)
    await page.getByText(product.title, { exact: true }).click()
    await expect(page.getByLabel('Назва', { exact: true })).toHaveValue(product.title)
    await screenshot(page, 'admin-' + family, testInfo)
  })
}
