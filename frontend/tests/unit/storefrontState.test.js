import test from 'node:test'
import assert from 'node:assert/strict'
import { stableCatalogKey, catalogPriceBounds } from '../../src/features/catalog/catalogQuery.js'
import { manufacturerText } from '../../src/features/catalog/cardDisplay.js'
import { comparisonDetails, comparisonSnapshot } from '../../src/features/savedProducts/comparisonProduct.js'
import { reviewColumns, previewReview, reviewStars } from '../../src/features/products/useProductReviews.js'
import { lockScrolling } from '../../shared/ui/scrollLock.js'
import { reactive } from 'vue'
import { useFilterSelection, usePriceRange } from '../../src/features/catalog/useCatalogFilters.ts'

test('catalog criteria identity is deterministic for object keys and set order', () => {
  assert.equal(stableCatalogKey({ category: 'cpu', filters: new Set(['AM5', 'AM4']) }), stableCatalogKey({ filters: new Set(['AM4', 'AM5']), category: 'cpu' }))
  assert.notEqual(stableCatalogKey({ category: 'cpu' }), stableCatalogKey({ category: 'gpu' }))
})

test('untouched catalog price limits are omitted, while a user range is retained', () => {
  assert.deepEqual(catalogPriceBounds({ from: 0, min: 0, to: 100, max: 100 }), { from: null, to: null })
  assert.deepEqual(catalogPriceBounds({ from: 10, min: 0, to: 80, max: 100 }), { from: 10, to: 80 })
})

test('manufacturer display preserves direct, legacy list and attribute aliases', () => {
  assert.equal(manufacturerText({ brand: 'AMD' }), 'AMD')
  assert.equal(manufacturerText({ Brands: ['ASUS'] }), 'ASUS')
  assert.equal(manufacturerText({ attributes: [{ label: 'vendor', value: 'MSI' }] }), 'MSI')
  assert.equal(manufacturerText({ specs: { trademark: 'Legacy' } }, true), 'Legacy')
  assert.equal(manufacturerText({}), '—')
})

test('comparison refresh preserves explicit server null sale over a stale browser discount', () => {
  const snapshot = comparisonSnapshot({ id: 42, title: 'Saved', price: 100, salePrice: 0, _img1: '/old.png' })
  const current = comparisonDetails({ id: 42, price: 100, salePrice: null }, snapshot, value => value)
  assert.equal(snapshot.salePrice, 0)
  assert.equal(current.salePrice, null)
  assert.equal(current.price, 100)
  assert.equal(current.mainImage, '/old.png')
})

test('comparison failed-refresh fallback retains its snapshot, including above-base sale', () => {
  const current = comparisonDetails({}, { id: 42, price: 100, salePrice: 120, cpuModel: 'Legacy CPU' })
  assert.equal(current.salePrice, 120)
  assert.equal(current.cpuModel, 'Legacy CPU')
})

test('review presentation retains responsive columns, preview cutoff and five-star rendering', () => {
  assert.deepEqual([390, 900, 1440].map(reviewColumns), [1, 2, 3])
  assert.equal(previewReview('x'.repeat(181)), 'x'.repeat(180) + '...')
  assert.equal(previewReview('x'.repeat(181), true).length, 181)
  assert.deepEqual(reviewStars(3), [true, true, true, false, false])
})

test('overlapping scroll locks restore the original style only after the last owner releases', () => {
  const element = { style: { overflow: 'auto' } }
  const first = lockScrolling(element), second = lockScrolling(element)
  assert.equal(element.style.overflow, 'hidden')
  first(); first()
  assert.equal(element.style.overflow, 'hidden')
  second()
  assert.equal(element.style.overflow, 'auto')
})

test('catalog selection toggles keep reactive API arrays and clear without changing the category', () => {
  let changed = 0
  const state = useFilterSelection(() => changed++)
  state.toggleOption('socket', 'AM5')
  assert.deepEqual(state.pickedPlain.value, { socket: ['AM5'] })
  assert.equal(state.isPicked('socket', 'AM5'), true)
  state.toggleOption('socket', 'AM5')
  assert.equal(state.isPicked('socket', 'AM5'), false)
  state.clearSelections()
  assert.deepEqual(state.pickedPlain.value, {})
  assert.equal(changed, 2)
})

test('systems/peripheral price draft preserves stepping, separation, clearing and application callbacks', () => {
  const price = reactive({ min: 5000, max: 350000, from: 5000, to: 350000 })
  let applied = 0
  const controls = usePriceRange(price, { gap: 20000, step: 100, changed: () => applied++ })
  controls.priceDraft.from = '8050'
  controls.applyFromDraft()
  assert.equal(price.from, 8100)
  controls.priceDraft.to = '9000'
  controls.applyToDraft()
  assert.equal(price.to, 28100)
  controls.priceDraft.from = ''
  controls.applyFromDraft()
  assert.equal(price.from, 5000)
  assert.equal(applied, 3)
})

test('parts retain continuous price bounds without introducing the other families gap rule', () => {
  const price = reactive({ min: 0, max: 100, from: 0, to: 100 })
  const controls = usePriceRange(price)
  controls.setFrom('-4.5')
  controls.setTo('5.25')
  assert.equal(price.from, 0)
  assert.equal(price.to, 5.25)
  controls.setFrom('1000')
  assert.equal(price.from, 5.25)
})
