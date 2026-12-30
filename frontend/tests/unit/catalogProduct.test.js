import assert from 'node:assert/strict'
import { test } from 'node:test'
import { catalogCategory, catalogFilterValues, catalogMedia, catalogProductFields } from '../../shared/catalogProduct.js'
import { similarCatalogQuery } from '../../src/features/catalog/similarQuery.js'
import { mapPartProduct } from '../../src/features/configurator/partProduct.js'

test('catalog fields normalize aliases without changing nullable or zero sale semantics', () => {
  assert.deepEqual(catalogProductFields({ Id: 7, Title: 'CPU', Price: '100', SalePrice: '0', PartKind: 'cpu' }, 'part'),
    { id: 7, title: 'CPU', price: 100, salePrice: 0, productType: 'part', partKind: 'cpu', peripheralKind: '' })
  assert.equal(catalogProductFields({ price: 100, salePrice: null, SalePrice: 70 }).salePrice, null)
})

test('gallery selection preserves alias priority and the original image array', () => {
  const images = ['/first', '/second']
  const result = catalogMedia({ images, mainImage: '/main', MainImage: '/other' })
  assert.equal(result.images, images)
  assert.equal(result.main, '/main')
  assert.equal(result.second, '/second')
  assert.deepEqual(images, ['/first', '/second'])
})

test('card and gallery secondary-image policies preserve blank secondary and legacy CSV behavior', () => {
  const input = { mainImage: '/main', images: ['/gallery', ''] }
  assert.equal(catalogMedia(input).second, '/gallery')
  assert.equal(catalogMedia(input, { secondaryMode: 'card' }).second, '')
  assert.deepEqual(catalogMedia({ Images: ' /one, /two ' }, { allowCsv: true }).images, ['/one', '/two'])
  assert.deepEqual(catalogMedia({ Images: '/one,/two' }).images, [])
  assert.equal(catalogMedia({ image2: '/alternate' }, { secondaryMode: 'card' }).second, '/alternate')
})

test('catalog filter values preserve set, array and primitive handling', () => {
  assert.deepEqual(catalogFilterValues({ brand: new Set([' AMD ', 'Intel']), empty: [], socket: ' AM5 ', number: 0, ignored: {} }),
    { brand: ['AMD', 'Intel'], socket: ['AM5'], number: ['0'] })
})

test('catalog category normalization retains the existing apostrophe aliases', () => {
  assert.equal(catalogCategory(' Оперативна памʼять '), "Оперативна пам'ять")
  assert.equal(catalogCategory(null), '')
})

test('similar fallback uses the current family and authoritative effective sale including zero', () => {
  assert.deepEqual(similarCatalogQuery({ productType: 'part', price: 100, salePrice: 0 }),
    { productType: 'part', sort: 'recommended', page: 1, pageSize: 12, price: { from: null, to: 10000 } })
  assert.equal(similarCatalogQuery({ ProductType: 'peripheral', Price: 100, SalePrice: 120 }).price.to, 10120)
  assert.equal(similarCatalogQuery({ price: 100_000_000 }).price.to, 100_000_000)
  assert.equal(similarCatalogQuery({ price: 'bad' }).price.to, null)
})

test('configurator consumes the GPU specification fields returned by catalog part search', () => {
  const gpu = mapPartProduct({ id: 7, title: 'GPU', price: 100, productType: 'part', partKind: 'gpu',
    gpu: { brand: 'Gigabyte', vram: '16GB', memoryType: 'GDDR6X' } }, 'gpu', value => value)
  assert.equal(gpu.brand, 'Gigabyte')
  assert.equal(gpu.capacity, '16GB')
  assert.equal(gpu.memoryType, 'GDDR6X')
})
