import assert from 'node:assert/strict'
import { test } from 'node:test'
import { effectivePrice, hasDiscount, monetaryAmount, productPriceFields, editableProductPrices } from '../../shared/productPricing.js'

const scenarios = [
  ['no sale field', { price: 100 }, 100, false],
  ['null sale', { price: 100, salePrice: null }, 100, false],
  ['ordinary discount', { price: 100, salePrice: 70 }, 70, true],
  ['zero sale', { price: 100, salePrice: 0 }, 0, true],
  ['above-base sale', { price: 100, salePrice: 120 }, 120, false],
  ['equal sale', { price: 100, salePrice: 100 }, 100, false],
  ['zero base', { price: 0 }, 0, false],
  ['numeric legacy strings', { Price: '100.25', SalePrice: '0' }, 0, true],
]

for (const [name, product, expected, discounted] of scenarios) {
  test(name, () => {
    assert.equal(effectivePrice(product), expected)
    assert.equal(hasDiscount(product), discounted)
  })
}

test('an explicit server null clears a saved sale, while a failed fetch can keep its snapshot', () => {
  const snapshot = { price: 100, salePrice: 70 }
  assert.equal(effectivePrice(productPriceFields({ price: 120, salePrice: null }, snapshot)), 120)
  assert.equal(effectivePrice(productPriceFields({}, snapshot)), 70)
  assert.equal(effectivePrice({ price: 100, salePrice: null, SalePrice: 1 }), 100)
  assert.deepEqual(productPriceFields({ Price: '100.25', SalePrice: '0' }), { price: 100.25, salePrice: 0 })
})

test('editor payloads preserve valid sales and clear blank or null sales', () => {
  for (const sale of [0, 70, 120, null, '']) {
    const payload = editableProductPrices({ price: '100', salePrice: sale })
    assert.deepEqual(payload, { Price: 100, SalePrice: sale === '' ? null : sale })
    assert.equal(effectivePrice(payload), sale == null || sale === '' ? 100 : sale)
  }
})

test('invalid money is rejected rather than silently coerced to zero or a fallback price', () => {
  for (const value of [-1, 100_000_001, NaN, Infinity, -Infinity, '', ' ', 'NaN', 'Infinity', '12oops', true, {}, []]) {
    assert.equal(monetaryAmount(value), null)
    assert.equal(effectivePrice({ price: value }), null)
    assert.equal(effectivePrice({ price: 100, salePrice: value }), null)
    assert.throws(() => editableProductPrices({ price: value, salePrice: null }), RangeError)
    if (value !== '') assert.throws(() => editableProductPrices({ price: 100, salePrice: value }), RangeError)
  }
  assert.equal(monetaryAmount(100_000_000), 100_000_000)
  assert.equal(effectivePrice(undefined), null)
})
