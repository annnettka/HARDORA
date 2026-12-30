import test from 'node:test'
import assert from 'node:assert/strict'
import { systemCardModel, homeCardModel, relatedCardModel, partCardModel, peripheralCardModel } from '../../src/features/catalog/catalogCardModels.js'
import { systemFavoriteSnapshot, familyFavoriteSnapshot } from '../../src/features/savedProducts/favoriteProduct.js'

const product = {
  id: 42, title: 'Fixture', price: 100, salePrice: 0, mainImage: 'main', images: ['main', 'second'], productType: 'pc',
  cpuBrand: 'AMD', cpuModel: 'Ryzen 5', cpu: { brand: 'AMD', model: 'Ryzen 5' }, gpuModel: 'RTX', gpu: { model: 'RTX' }, ram: '16GB'
}
const resolve = value => value ? '/resolved/' + value : ''

test('system/home/related projections preserve their intentional CPU summary differences and image/pricing contracts', () => {
  const system = systemCardModel(product, resolve, 'fallback')
  const home = homeCardModel(product, resolve, 'fallback')
  const related = relatedCardModel(product, resolve, 'fallback')
  assert.equal(system.cpu, 'AMD Ryzen 5')
  assert.equal(home.cpu, 'AMD Ryzen 5')
  assert.equal(related.cpu, 'Ryzen 5')
  for (const row of [system, home, related]) {
    assert.equal(row.salePrice, 0)
    assert.equal(row.price, 100)
    assert.equal(row._img1, '/resolved/main')
    assert.equal(row._img2, '/resolved/second')
  }
})

test('part projection preserves GPU specification and Pascal identity aliases without inventing a price', () => {
  const row = partCardModel({ Id: 43, Title: 'GPU', Price: 100, SalePrice: 120, PartKind: 'Відеокарти', gpu: { brand: 'AMD', vram: '16GB', memoryType: 'GDDR6' } }, resolve, 'Відеокарти')
  assert.equal(row.id, 43)
  assert.equal(row.salePrice, 120)
  assert.equal(row.brand, 'AMD')
  assert.equal(row.socket, '16GB')
  assert.equal(row.memoryType, 'GDDR6')
})

test('peripheral projection retains raw specification fields for its card presentation', () => {
  const row = peripheralCardModel({ ...product, productType: 'peripheral', monitor: { diagonal: '27' }, PeripheralKind: 'Монітори' }, resolve, 'Монітори')
  assert.equal(row.monitor.diagonal, '27')
  assert.equal(row.peripheralKind, 'Монітори')
  assert.equal(row.image, '/resolved/main')
})

test('favorite snapshot policies preserve explicit sale null and the legacy family-specific secondary-image choice', () => {
  const input = { ...product, salePrice: null, _img1: 'main', _img2: 'custom' }
  assert.equal(systemFavoriteSnapshot(input).salePrice, null)
  assert.equal(systemFavoriteSnapshot(input)._img2, 'custom')
  assert.equal(familyFavoriteSnapshot(input, 'part', 'Процесори', 'fallback')._img2, 'second')
  assert.equal(familyFavoriteSnapshot(input, 'peripheral', 'Монітори', 'fallback')._img2, 'custom')
})
