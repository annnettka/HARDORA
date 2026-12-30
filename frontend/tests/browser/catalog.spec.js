import { expect, test } from '@playwright/test'

test('part detail keeps its family and zero price when similar-products transport fails', async ({ page }) => {
  const fallback = []
  await page.route('**/*', route => {
    const url = new URL(route.request().url())
    if (url.hostname !== '127.0.0.1') return route.abort()
    if (!url.pathname.startsWith('/api/')) return route.continue()
    if (url.pathname === '/api/products/42') return route.fulfill({ json: {
      id: 42, title: 'Synthetic zero CPU', productType: 'part', partKind: 'cpu', price: 100, salePrice: 0,
      stock: '3', images: [], cpu: { brand: 'AMD', socket: 'AM5' },
    } })
    if (url.pathname.startsWith('/api/products/similar/')) return route.fulfill({ status: 503, json: { message: 'Synthetic provider failure' } })
    if (url.pathname === '/api/products/search') {
      fallback.push(route.request().postDataJSON())
      return route.fulfill({ json: { items: [{ id: 43, title: 'Related CPU fixture', productType: 'part', price: 70, stock: '1' }], total: 1, page: 1, pages: 1 } })
    }
    return route.fulfill({ json: { items: [] } })
  })
  await page.goto('/product/42')
  await expect(page.getByText('Related CPU fixture', { exact: true })).toBeVisible()
  expect(fallback).toHaveLength(1)
  expect(fallback[0]).toMatchObject({ productType: 'part', price: { from: null, to: 10000 } })
})
