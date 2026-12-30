import { expect, test } from '@playwright/test'
import { admin, apiOrigin, username } from './fixture.mjs'

test.beforeEach(async ({ context }) => {
  await context.route('**/*', route => {
    if (new URL(route.request().url()).hostname === '127.0.0.1') return route.continue()
    return route.abort()
  })
})

let apiHeaders
async function authenticate(request) {
  if (apiHeaders) return apiHeaders
  const login = await request.post(apiOrigin + '/api/admin/auth/login', {
    data: { username, password: process.env.COMPZONA_LIVE_ADMIN_PASSWORD },
  })
  expect(login.ok()).toBe(true)
  const { token } = await login.json()
  apiHeaders = { authorization: 'Bearer ' + token }
  return apiHeaders
}

test('configurator restores real selected products and submits one validated atomic cart batch', async ({ page, request }) => {
  const headers = await authenticate(request)
  const parts = [
    { slot: 'Процесор', partKind: 'cpu', cpu: { socket: 'AM5', brand: 'AMD' } },
    { slot: 'Материнська плата', partKind: 'Материнські плати', motherboard: { socket: 'AM5', formFactor: 'MicroATX' } },
    { slot: "Оперативна пам'ять", partKind: "Оперативна пам'ять", ramPart: { capacity: '16GB', type: 'DDR5' } },
    { slot: 'Блок живлення', partKind: 'Блоки живлення', psuPart: { power: '650W' } },
    { slot: 'Корпус', partKind: 'Корпуси', casePart: { mbFormFactor: 'ATX/MicroATX' } },
  ]
  for (const [index, part] of parts.entries()) {
    part.title = `Build fixture ${index} ${Date.now()}`
    const created = await request.post(apiOrigin + '/api/products', { headers, data: { ...part, productType: 'part', price: 100, stock: '5' } })
    expect(created.ok()).toBe(true)
    part.id = (await created.json()).id
  }
  await page.goto('/configurator')
  for (const part of parts) {
    const slot = page.locator('.slot-card').filter({ has: page.getByRole('heading', { name: part.slot, exact: true }) })
    await slot.getByRole('button', { name: 'Обрати', exact: true }).click()
    const row = page.locator('.picker-item').filter({ has: page.getByRole('heading', { name: part.title, exact: true }) })
    await row.getByRole('button', { name: 'Обрати', exact: true }).click()
    await expect(slot).toContainText(part.title)
  }
  await page.reload()
  const submit = page.getByRole('button', { name: 'Купити / Замовити збірку', exact: true }).first()
  await expect(submit).toBeEnabled()
  const batch = page.waitForResponse(response => new URL(response.url()).pathname === '/api/cart/add-configuration')
  await submit.click()
  const result = await batch
  expect(result.ok()).toBe(true)
  expect(result.request().postDataJSON()).toEqual(parts.map(part => ({ productId: part.id, qty: 1 })))
  await expect(page).toHaveURL(/\/checkout$/)
  const cart = await (await page.request.get('/api/cart')).json()
  expect(cart.items.map(item => ({ productId: item.productId, qty: item.qty, price: item.price })))
    .toEqual(parts.map(part => ({ productId: part.id, qty: 1, price: 100 })))
})

test('production storefront and admin share real stock, quotes, checkout and product updates', async ({ page, request }, testInfo) => {
  const headers = await authenticate(request)
  const title = 'Checkout fixture ' + Date.now()
  const created = await request.post(apiOrigin + '/api/products', {
    headers,
    data: { title, price: 101, stock: '6', productType: 'pc', categories: ['Ігрові ПК'], mainImage: '/assets/placeholder.png' },
  })
  expect(created.ok()).toBe(true)
  const { id } = await created.json()

  await page.setViewportSize({ width: 390, height: 844 })
  await page.goto('/category/gamepc')
  await expect(page).toHaveURL(/\/systems\?category=gamepc$/)
  await expect(page.getByRole('link', { name: title }).first()).toBeVisible()
  const image = page.locator('.img1').and(page.getByRole('img', { name: title, exact: true }))
  await expect.poll(() => image.evaluate(element => element.complete && element.naturalWidth > 0)).toBe(true)
  await page.screenshot({ path: testInfo.outputPath('catalog-390.png'), animations: 'disabled' })
  await page.getByRole('link', { name: title }).first().click()
  await expect(page.getByRole('heading', { name: title }).first()).toBeVisible()
  await expect.poll(() => page.locator('script[data-seo-id="product-jsonld"]').textContent())
    .toContain('https://schema.org/InStock')
  await page.getByRole('button', { name: 'ДОДАТИ У КОШИК', exact: true }).filter({ visible: true }).first().click()
  await expect(page).toHaveURL(/\/checkout$/)
  await expect(page.getByRole('heading', { name: title, exact: true })).toBeVisible()
  const addOne = page.locator('.qty-btn:visible').filter({ hasText: /^\+$/ }).first()
  await addOne.evaluate(button => { button.click(); button.click() })
  await expect.poll(async () => {
    const cart = await page.request.get('/api/cart')
    return (await cart.json()).items[0]?.qty
  }).toBe(3)

  await page.getByPlaceholder('Вкажіть прізвище').fill('Fixture')
  await page.getByPlaceholder('Вкажіть ім’я').fill('Buyer')
  await page.getByPlaceholder('+38...').fill('0000000000')
  await page.getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Самовивіз/ }).click()
  await page.locator('.step-card').filter({ has: page.getByRole('heading', { name: 'Доставка', exact: true }) })
    .getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Післяплата/ }).click()
  await page.getByPlaceholder('Введіть код').fill('COMPZONA7')
  await page.getByRole('button', { name: 'ОК', exact: true }).click()
  await expect(page.getByText(/Знижку застосовано/)).toBeVisible()
  await page.getByRole('button', { name: 'Підтвердити замовлення' }).click()
  await expect(page.getByRole('heading', { name: 'Дякуємо за ваше замовлення' })).toBeVisible()
  await expect.poll(async () => (await (await page.request.get('/api/cart')).json()).items).toEqual([])

  const orders = await request.get(apiOrigin + '/api/orders?paged=true', { headers })
  expect(orders.ok()).toBe(true)
  const order = (await orders.json()).items.find(row => row.items.some(item => item.productId === id))
  expect(order).toMatchObject({ status: 'new', total: 282, delivery: { service: 'Самовивіз' } })
  expect(order.items).toMatchObject([{ productId: id, qty: 3, price: 101 }])
  const publicDetail = await request.get(apiOrigin + '/api/products/' + id)
  expect(await publicDetail.json()).toMatchObject({ stock: '3', available: true, currentPrice: 101 })

  await page.setViewportSize({ width: 1440, height: 960 })
  await page.goto(admin)
  await expect(page.getByPlaceholder('Логін')).toBeVisible()
  await page.screenshot({ path: testInfo.outputPath('admin-login-1440.png'), animations: 'disabled' })
  await page.getByPlaceholder('Логін').fill(username)
  await page.getByPlaceholder('Пароль').fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти' }).click()
  await page.getByText(title, { exact: true }).click()
  await page.getByPlaceholder('Напр., Gaming PC 1').fill(title + ' edited')
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await expect(page.getByText(title + ' edited', { exact: true })).toBeVisible()
  await page.goto('/product/' + id)
  await expect(page.getByRole('heading', { name: title + ' edited' }).first()).toBeVisible()
})

test('chat resumes through its cookie without persisting personal data in local storage', async ({ page }) => {
  await page.goto('/systems')
  await page.getByRole('button', { name: 'Відкрити чат' }).click()
  await page.getByPlaceholder('Ваше ім’я').fill('Chat fixture')
  await page.getByPlaceholder('+380...').fill('0000000000')
  const started = page.waitForResponse(response => new URL(response.url()).pathname === '/api/chat/start')
  await page.getByRole('button', { name: 'Почати чат' }).click()
  expect((await started).ok()).toBe(true)
  await page.getByPlaceholder('Напишіть повідомлення...').fill('Synthetic browser transcript')
  await page.getByRole('button', { name: 'Надіслати' }).click()
  await expect(page.getByText('Synthetic browser transcript', { exact: true })).toBeVisible()
  await page.reload()
  await expect(page.getByText('Synthetic browser transcript', { exact: true })).toBeVisible()
  expect(await page.evaluate(() => ['user', 'messages', 'sessionId'].map(key => localStorage.getItem('compzona:chat:' + key))))
    .toEqual([null, null, null])
})

test('admin editors preserve legacy inventory and clear blank sale prices', async ({ page, request }) => {
  const headers = await authenticate(request)
  const fixtures = [
    { type: 'pc', placeholder: 'Напр., Gaming PC 1' },
    { type: 'part', partKind: 'Процесори', placeholder: 'Напр., Відеокарта RTX 4060' },
    { type: 'peripheral', peripheralKind: 'Миші', placeholder: 'Назва товару' },
  ]
  for (const fixture of fixtures) {
    fixture.title = `Inventory fixture ${fixture.type} ${Date.now()}`
    const created = await request.post(apiOrigin + '/api/products', {
      headers,
      data: {
        title: fixture.title, productType: fixture.type, partKind: fixture.partKind, peripheralKind: fixture.peripheralKind,
        price: 100, salePrice: 70, stock: 'in_stock', tags: ['Synthetic tag'],
      },
    })
    expect(created.ok()).toBe(true)
    fixture.id = (await created.json()).id
  }

  await page.goto(admin)
  await page.getByPlaceholder('Логін').fill(username)
  await page.getByPlaceholder('Пароль').fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти' }).click()

  for (const fixture of fixtures) {
    await page.getByText(fixture.title, { exact: true }).click()
    const titleField = page.getByPlaceholder(fixture.placeholder, { exact: true })
    await expect(titleField).toHaveValue(fixture.title)
    await titleField.fill(fixture.title + ' edited')
    await page.getByPlaceholder("(необов'язково)", { exact: true }).fill('')
    await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
    await expect(page.getByText(fixture.title + ' edited', { exact: true })).toBeVisible()
    const response = await request.get(apiOrigin + '/api/products/' + fixture.id)
    expect(await response.json()).toMatchObject({
      title: fixture.title + ' edited', stock: 'in_stock', available: true, salePrice: null, currentPrice: 100,
      tags: ['Synthetic tag'],
    })
  }
})

test('real catalog, detail, favorites and comparison preserve zero and above-base sale prices', async ({ page, request }) => {
  const headers = await authenticate(request)
  const fixtures = [
    { name: 'base', expected: 100 },
    { name: 'null', salePrice: null, expected: 100 },
    { name: 'discount', salePrice: 70, expected: 70 },
    { name: 'zero', salePrice: 0, expected: 0 },
    { name: 'above', salePrice: 120, expected: 120 },
  ]
  const products = []
  for (const fixture of fixtures) {
    const response = await request.post(apiOrigin + '/api/products', {
      headers,
      data: {
        title: `Price ${fixture.name} ${Date.now()}`, price: 100, salePrice: fixture.salePrice,
        stock: '10', productType: 'pc', mainImage: '/assets/placeholder.png',
      },
    })
    expect(response.ok()).toBe(true)
    products.push(await response.json())
  }
  await page.goto('/systems')
  await page.evaluate(items => {
    localStorage.setItem('compzona:favorites', JSON.stringify(items))
    localStorage.setItem('compzona:compare', JSON.stringify(items.map(item => ({ ...item, salePrice: 70 }))))
  }, products)
  for (const path of ['/systems', '/favorites']) {
    await page.goto(path)
    for (const [index, product] of products.entries()) {
      const card = page.locator('article.card').filter({ has: page.getByText(product.title, { exact: true }) })
      const money = await page.evaluate(amount => amount.toLocaleString('uk-UA', {
        style: 'currency', currency: 'UAH', maximumFractionDigits: 0,
      }), fixtures[index].expected)
      await expect(card.locator('.now')).toHaveText(money)
    }
  }
  await page.goto('/account')
  for (const [index, product] of products.entries()) {
    const card = page.locator('.compare-card').filter({ has: page.getByText(product.title, { exact: true }) })
    await expect(card.locator('.card-price')).toHaveText(`${fixtures[index].expected} грн`)
    await page.goto('/product/' + product.id)
    const data = await page.locator('script[data-seo-id="product-jsonld"]').textContent()
    expect(JSON.parse(data).offers.price).toBe(fixtures[index].expected)
    await page.goto('/account')
  }
  await page.goto(admin)
  await page.getByPlaceholder('Логін').fill(username)
  await page.getByPlaceholder('Пароль').fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти' }).click()
  const zero = products[3]
  const row = page.locator('.row').filter({ has: page.getByText(zero.title, { exact: true }) })
  await expect(row.locator('.price-value')).toHaveText('0 ₴')
  await page.getByText(zero.title, { exact: true }).click()
  const baseInput = page.locator('.field').filter({ has: page.getByText('Ціна, ₴', { exact: true }) }).locator('input')
  await expect(baseInput).toHaveValue('100')
  const saleInput = page.getByPlaceholder("(необов'язково)", { exact: true })
  await expect(saleInput).toHaveValue('0')
  await baseInput.fill('100000001')
  const rejected = page.waitForEvent('dialog').then(async dialog => {
    expect(dialog.message()).toContain('Помилка збереження')
    await dialog.accept()
  })
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await rejected
  expect(await (await request.get(apiOrigin + '/api/products/' + zero.id)).json()).toMatchObject({ price: 100, salePrice: 0 })
  await baseInput.fill('100')
  await saleInput.fill('')
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  await expect(row.locator('.price-value')).toHaveText('100 ₴')
  expect(await (await request.get(apiOrigin + '/api/products/' + zero.id)).json()).toMatchObject({ price: 100, salePrice: null, currentPrice: 100 })
})

test('admin catalog edits use current versions and Excel UI round trips without losing hidden product fields', async ({ page, request }, testInfo) => {
  const headers = await authenticate(request)
  const title = 'Catalog workbook fixture ' + Date.now()
  const created = await request.post(apiOrigin + '/api/products', {
    headers, data: {
      title, price: 123, salePrice: 0, productType: 'pc', stock: 'в наявності', tags: ['keep-import'],
      images: ['/placeholder.png'], mainImage: '/placeholder.png', cpuModel: 'Catalog CPU'
    },
  })
  expect(created.ok()).toBe(true)
  const { id } = await created.json()
  await page.goto(admin)
  await page.getByPlaceholder('Логін').fill(username)
  await page.getByPlaceholder('Пароль').fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти' }).click()
  await page.getByText(title, { exact: true }).click()
  await page.getByPlaceholder('Напр., Gaming PC 1').fill(title + ' edited')
  const saved = page.waitForResponse(response => response.request().method() === 'PATCH' && new URL(response.url()).pathname === '/api/products/' + id)
  await page.getByRole('button', { name: 'Зберегти', exact: true }).click()
  expect((await saved).ok()).toBe(true)
  await expect(page.getByText(title + ' edited', { exact: true })).toBeVisible()

  await page.getByRole('button', { name: 'Excel', exact: true }).click()
  await page.getByLabel('Тільки ПК', { exact: true }).check()
  const exported = page.waitForResponse(response => new URL(response.url()).pathname === '/api/products/export-excel')
  const downloaded = page.waitForEvent('download')
  await page.getByRole('button', { name: 'Скачати Excel', exact: true }).click()
  const download = await downloaded
  expect(download.suggestedFilename()).toBe('products.xlsx')
  const exportResponse = await exported
  expect(exportResponse.ok()).toBe(true)
  const networkBody = await exportResponse.body()
  const stream = await download.createReadStream()
  expect(stream).not.toBeNull()
  const chunks = []
  for await (const chunk of stream) chunks.push(chunk)
  const workbook = Buffer.concat(chunks)
  await testInfo.attach('workbook-transport.json', {
    body: JSON.stringify({ networkBodyBytes: networkBody.length, downloadedBytes: workbook.length }), contentType: 'application/json'
  })
  expect(workbook.length).toBeGreaterThan(0)
  expect(workbook.subarray(0, 2).toString()).toBe('PK')
  const accepted = page.waitForEvent('dialog')
  const imported = page.waitForResponse(response => new URL(response.url()).pathname === '/api/products/import-excel')
  await page.locator('.excel-drawer input[type=file]').setInputFiles({ name: 'products.xlsx', mimeType: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', buffer: workbook })
  const notice = await accepted
  const noticeMessage = notice.message()
  await notice.accept()
  const importResponse = await imported
  expect(importResponse.ok(), `Workbook HTTP ${importResponse.status()}: ${importResponse.ok() ? '' : await importResponse.text()}`).toBe(true)
  expect(noticeMessage).toBe('Excel успішно імпортовано')
  expect((await imported).ok()).toBe(true)
  await expect(page.locator('.excel-drawer')).toHaveCount(0)
  const result = await (await request.get(apiOrigin + '/api/products/' + id, { headers })).json()
  expect(result).toMatchObject({
    title: title + ' edited', price: 123, salePrice: 0, tags: ['keep-import'],
    images: ['/placeholder.png'], mainImage: '/placeholder.png', cpuModel: 'Catalog CPU'
  })
})

test('admin order UI uses current versions through cancellation, restore, delivery and completion; archived orders leave the list', async ({ page, request }) => {
  const headers = await authenticate(request)
  const name = 'Order transition fixture ' + Date.now()
  const product = await request.post(apiOrigin + '/api/products', { headers, data: { title: name, price: 100, stock: '5', productType: 'pc' } })
  expect(product.ok()).toBe(true)
  const productId = (await product.json()).id
  await page.goto('/systems')
  const add = await page.request.post('/api/cart/add', { data: { productId, qty: 1 } })
  expect(add.ok()).toBe(true)
  const created = await page.request.post('/api/orders', {
    headers: { 'X-Idempotency-Key': 'phase4-order-' + Date.now() },
    data: {
      customer: { name, phone: '0000000000', email: '' }, delivery: { city: '', address: 'Самовивіз', comment: '' },
      fulfillment: { deliveryMode: 'pickup', paymentMethod: 'cod' }, items: [{ productId, qty: 1 }], total: 100, promoCode: ''
    },
  })
  expect(created.ok()).toBe(true)
  const id = (await created.json()).id
  await page.goto(admin)
  await page.getByLabel('Логін', { exact: true }).fill(username)
  await page.getByLabel('Пароль', { exact: true }).fill(process.env.COMPZONA_LIVE_ADMIN_PASSWORD)
  await page.getByRole('button', { name: 'Увійти', exact: true }).click()
  await page.getByRole('button', { name: /Всі замовлення/ }).click()
  const row = page.locator('.orders-table .row').filter({ hasText: name })
  for (const [action, status, stock] of [
    ['Скасувати замовлення', 'cancelled', '5'], ['Повернути в нові', 'new', '4'],
    ['Перенести в обробку', 'processing', '4'], ['Перенести в доставку', 'shipped', '4'], ['Позначити як успішне', 'done', '4'],
  ]) {
    const current = await (await request.get(apiOrigin + '/api/orders/' + id, { headers })).json()
    await row.click()
    const drawer = page.getByRole('dialog', { name: 'Інформація про замовлення', exact: true })
    const saved = page.waitForResponse(response => response.request().method() === 'PUT' && new URL(response.url()).pathname === '/api/orders/' + id)
    await drawer.getByRole('button', { name: action, exact: true }).click()
    const result = await saved
    expect(result.ok()).toBe(true)
    expect(result.request().postDataJSON()).toEqual({ status, version: current.version })
    expect(await result.json()).toMatchObject({ id, status })
    await expect(drawer).toHaveCount(0)
    await expect(row.locator('.badge')).toHaveAttribute('data-s', status)
    expect(await (await request.get(apiOrigin + '/api/products/' + productId)).json()).toMatchObject({ stock })
  }
  // Archiving exists as an authorized API operation; the preserved UI has no archive button.
  expect((await request.delete(apiOrigin + '/api/orders/' + id, { headers })).ok()).toBe(true)
  expect((await request.get(apiOrigin + '/api/orders/' + id, { headers })).status()).toBe(404)
  await page.getByRole('button', { name: 'Фільтр', exact: true }).click()
  await expect(row).toHaveCount(0)
})
