import { expect, test } from '@playwright/test'

const product = {
  id: 42,
  productType: 'pc',
  title: 'Synthetic Test PC',
  price: 1000,
  salePrice: 900,
  stock: 'in_stock',
  sku: 'BROWSER-FIXTURE',
  mainImage: '/placeholder.png',
}

async function mockApi(page, handler) {
  await page.route('**/*', async route => {
    const url = new URL(route.request().url())
    if (url.hostname !== '127.0.0.1') {
      await route.abort()
      return
    }
    if (!url.pathname.startsWith('/api/')) {
      await route.continue()
      return
    }

    await handler(route, url.pathname)
  })
}

test('catalog filters, favorites, comparison and product detail', async ({ page }) => {
  const queries = []
  await mockApi(page, async (route, path) => {
    if (path === '/api/products/search') {
      queries.push(route.request().postDataJSON())
      await route.fulfill({ json: { items: [product], total: 1, page: 1, pages: 1, facets: {} } })
    } else if (path === '/api/products/42') {
      await route.fulfill({ json: product })
    } else {
      await route.fulfill({ json: [] })
    }
  })

  await page.goto('/systems')
  await expect(page.getByRole('link', { name: product.title }).first()).toBeVisible()
  await page.getByRole('button', { name: 'Ігрові ПК', exact: true }).click()
  await expect.poll(() => queries.some(query => query.category === 'gamepc')).toBe(true)

  await page.getByTitle('В обране', { exact: true }).click()
  await expect(page.getByTitle('Прибрати з обраного')).toBeVisible()
  await page.getByTitle('Додати до порівняння').click()
  await expect(page.getByTitle('Прибрати з порівняння')).toBeVisible()

  await page.getByRole('link', { name: product.title }).first().click()
  await expect(page).toHaveURL(/\/product\/42/)
  await expect(page.getByRole('heading', { name: product.title, exact: true })).toBeVisible()
})

test('product distinguishes a failed request from a missing item', async ({ page }) => {
  let attempts = 0
  await mockApi(page, async (route, path) => {
    if (path === '/api/products/42' && attempts++ === 0) {
      await route.fulfill({ status: 503, json: {} })
    } else if (path === '/api/products/42') {
      await route.fulfill({ json: product })
    } else if (path === '/api/products/99') {
      await route.fulfill({ status: 404, json: {} })
    } else {
      await route.fulfill({ json: [] })
    }
  })
  await page.goto('/product/42')
  await expect(page.getByText('Не вдалося завантажити товар.')).toBeVisible()
  await page.getByRole('button', { name: 'Спробувати ще раз' }).click()
  await expect(page.getByRole('heading', { name: product.title, exact: true })).toBeVisible()
  await page.goto('/product/99')
  await expect(page.getByText('Товар не знайдено.')).toBeVisible()
})

test('checkout retains the retry key after repricing and shows confirmation', async ({ page }) => {
  let price = 900
  let cleared = false
  const submitted = []
  await mockApi(page, async (route, path) => {
    const request = route.request()
    if (path === '/api/cart') {
      await route.fulfill({ json: { items: cleared ? [] : [{ ...product, id: 1, productId: product.id, qty: 1, price }], subtotal: price } })
    } else if (path === '/api/orders') {
      submitted.push({ key: request.headers()['x-idempotency-key'], body: request.postDataJSON() })
      if (submitted.length === 1) {
        price = 950
        await route.fulfill({ status: 409, json: { message: 'Ціни змінилися.' } })
      } else {
        cleared = true
        await route.fulfill({ json: { id: 1, status: 'new' } })
      }
    } else {
      await route.fulfill({ json: [] })
    }
  })

  await page.goto('/checkout')
  await expect(page.getByText(product.title, { exact: true })).toBeVisible()
  await page.getByPlaceholder('Вкажіть прізвище').fill('Fixture')
  await page.getByPlaceholder('Вкажіть ім’я').fill('Buyer')
  await page.getByPlaceholder('+38...').fill('0000000000')
  await page.getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Самовивіз/ }).click()
  await page.locator('.step-card').filter({ has: page.getByRole('heading', { name: 'Доставка', exact: true }) })
    .getByRole('button', { name: 'Продовжити', exact: true }).click()
  await page.getByRole('button', { name: /Післяплата/ }).click()

  const dialog = page.waitForEvent('dialog').then(async alert => {
    expect(alert.message()).toContain('Ціни змінилися')
    await alert.accept()
  })
  await page.getByRole('button', { name: 'Підтвердити замовлення' }).click()
  await dialog
  await page.getByRole('button', { name: 'Підтвердити замовлення' }).click()
  await expect(page.getByRole('heading', { name: 'Дякуємо за ваше замовлення' })).toBeVisible()
  expect(submitted).toHaveLength(2)
  expect(submitted[0].key).toBeTruthy()
  expect(submitted[1].key).toBe(submitted[0].key)
  expect(submitted.map(order => order.body.total)).toEqual([900, 950])
  await expect.poll(() => cleared).toBe(true)
})

test('admin rejects a failed login and keeps an accepted token in tab storage', async ({ page }) => {
  await mockApi(page, async (route, path) => {
    if (path === '/api/admin/auth/login') {
      const allowed = route.request().postDataJSON().password === 'fixture-password'
      await route.fulfill(allowed
        ? { json: { token: 'synthetic-browser-token', username: 'fixture-admin' } }
        : { status: 401, json: { message: 'Невірний логін або пароль.' } })
    } else if (path === '/api/admin/auth/me') {
      const allowed = route.request().headers().authorization === 'Bearer synthetic-browser-token'
      await route.fulfill(allowed ? { json: { role: 'Admin' } } : { status: 401, json: {} })
    } else if (path === '/api/meta') {
      await route.fulfill({ json: { categories: { pc: [], parts: [], peripherals: [] }, brands: [], tags: [] } })
    } else if (path === '/api/products') {
      await route.fulfill({ json: [product] })
    } else {
      await route.fulfill({ json: [] })
    }
  })

  await page.goto('http://127.0.0.1:5173/manage-editor-portal-isr/')
  await page.getByPlaceholder('Логін').fill('fixture-admin')
  await page.getByPlaceholder('Пароль').fill('incorrect')
  await page.getByRole('button', { name: 'Увійти' }).click()
  await expect(page.getByText('Невірний логін або пароль.', { exact: true })).toBeVisible()
  await page.getByPlaceholder('Пароль').fill('fixture-password')
  await page.getByRole('button', { name: 'Увійти' }).click()
  await expect(page.getByPlaceholder('Пошук по назві…')).toBeVisible()
  await expect(page.getByText(product.title, { exact: true })).toBeVisible()

  const storage = await page.evaluate(() => ({
    persisted: localStorage.getItem('compzona_admin_token'),
    tab: sessionStorage.getItem('compzona_admin_token'),
  }))
  expect(storage).toEqual({ persisted: null, tab: 'synthetic-browser-token' })
})

test('configurator loads later catalog pages and submits one atomic cart batch', async ({ page }) => {
  const parts = [
    { slot: 'Процесор', category: 'Процесори', id: 11, cpu: { socket: 'AM5' } },
    { slot: 'Материнська плата', category: 'Материнські плати', id: 12, motherboard: { socket: 'AM5', formFactor: 'MicroATX' } },
    { slot: "Оперативна пам'ять", category: "Оперативна пам'ять", id: 13 },
    { slot: 'Блок живлення', category: 'Блоки живлення', id: 14, psuPart: { power: '650W' } },
    { slot: 'Корпус', category: 'Корпуси', id: 15, casePart: { mbFormFactor: 'ATX/MicroATX' } },
  ]
  const batches = []
  await mockApi(page, async (route, path) => {
    if (path === '/api/products/search') {
      const query = route.request().postDataJSON()
      const match = parts.find(part => part.category === query.category)
      const pages = match?.id === 11 ? 2 : 1
      const items = match && query.page === pages
        ? [{ ...product, ...match, title: 'Fixture ' + match.id, productType: 'part', partKind: match.category }]
        : []
      await route.fulfill({ json: { items, page: query.page, pages, total: match ? 1 : 0, facets: {} } })
    } else if (/^\/api\/products\/\d+$/.test(path)) {
      const match = parts.find(part => part.id === Number(path.split('/').pop()))
      await route.fulfill({ json: { ...product, ...match, title: 'Fixture ' + match.id, productType: 'part', partKind: match.category } })
    } else if (path === '/api/cart/add-configuration') {
      batches.push(route.request().postDataJSON())
      await route.fulfill({ json: { items: [] } })
    } else {
      await route.fulfill({ json: { items: [] } })
    }
  })

  await page.goto('/configurator')
  for (const part of parts) {
    const slot = page.locator('.slot-card').filter({ has: page.getByRole('heading', { name: part.slot, exact: true }) })
    await slot.getByRole('button', { name: 'Обрати', exact: true }).click()
    const choice = page.locator('.picker-item').filter({ has: page.getByRole('heading', { name: 'Fixture ' + part.id }) })
    await choice.getByRole('button', { name: 'Обрати', exact: true }).click()
  }

  await page.reload()
  const checkout = page.getByRole('button', { name: 'Купити / Замовити збірку', exact: true }).first()
  await expect(checkout).toBeEnabled()
  await checkout.click()
  await expect(page).toHaveURL(/\/checkout$/)
  expect(batches).toEqual([parts.map(part => ({ productId: part.id, qty: 1 }))])
})
