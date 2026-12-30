import test from 'node:test'
import assert from 'node:assert/strict'
import { effectScope, nextTick } from 'vue'
import { systemProductPayload } from '../../admin/features/systemProductPayload.ts'
import { createPeripheralForm, peripheralProductPayload } from '../../admin/features/peripheralProductForm.ts'
import { createPartFields } from '../../admin/features/partFields.ts'
import { createEditorInventory } from '../../admin/features/editorInventory.ts'
import { createCheckoutForm, checkoutAddress, checkoutName } from '../../src/features/checkout/form.js'
import { getCheckoutIdempotencyKey, resetCheckoutIdempotencyKey } from '../../src/features/checkout/idempotency.js'
import { useBuildSelection } from '../../src/features/configurator/useBuildSelection.js'
import { readList, toggleSavedProduct, FAVORITES_KEY, COMPARE_KEY, MAX_COMPARE } from '../../src/features/savedProducts/storage.js'

function storage() {
  const values = new Map()
  return { getItem: key => values.get(key) ?? null, setItem: (key, value) => values.set(key, value), removeItem: key => values.delete(key) }
}

test('system payload retains explicit sale clearing and omits unchanged legacy inventory', () => {
  const inventory = createEditorInventory()
  const qty = inventory.load('в наявності')
  const form = { title: 'PC', price: 100, salePrice: '', tags: ['keep'], images: ['old'], sku: '' }
  const payload = JSON.parse(JSON.stringify(systemProductPayload(form, inventory.forSave(qty))))
  assert.equal(payload.SalePrice, null)
  assert.equal(Object.hasOwn(payload, 'Stock'), false)
  assert.deepEqual(payload.Tags, ['keep'])
  assert.deepEqual(payload.Images, ['old'])
})

test('peripheral payload retains every family while keeping non-monitor brands omitted', () => {
  const form = createPeripheralForm()
  Object.assign(form, { title: ' Mouse ', price: 100, salePrice: 0, peripheralKind: 'Миші' })
  form.mouse.brand = 'Legacy'
  form.monitor.resolution = '1920x1080'
  const payload = JSON.parse(JSON.stringify(peripheralProductPayload(form, 'main', ['main'], undefined)))
  assert.equal(payload.Title, 'Mouse')
  assert.equal(payload.SalePrice, 0)
  assert.equal(Object.hasOwn(payload, 'Brands'), false)
  assert.equal(payload.Mouse.brand, 'Legacy')
  assert.equal(payload.Monitor.resolution, '1920x1080')
})

test('part defaults are independent across editor instances', () => {
  const first = createPartFields(), second = createPartFields()
  first.cpu.promo.push('custom')
  first.motherboard.socket = 'AM5'
  assert.deepEqual(second.cpu.promo, [])
  assert.equal(second.motherboard.socket, '')
})

test('inventory preserves unchanged numeric stock and deliberately converts an edited blank to zero', () => {
  const inventory = createEditorInventory()
  assert.equal(inventory.load('6'), 6)
  assert.equal(inventory.forSave(6), undefined)
  assert.equal(inventory.forSave(''), '0')
})

test('checkout name and fulfillment address retain existing presentation semantics', () => {
  const form = createCheckoutForm()
  Object.assign(form, { lastName: ' Buyer ', firstName: ' Fixture ', warehouse: ' Depot ', address: ' Street ' })
  assert.equal(checkoutName(form), 'Buyer Fixture')
  assert.equal(checkoutAddress(form), 'Depot')
  form.deliveryType = 'nova_courier'
  assert.equal(checkoutAddress(form), 'Street')
  form.deliveryType = 'pickup'
  assert.equal(checkoutAddress(form), 'Самовивіз')
})

test('checkout retry identity stays stable until confirmed reset, including unavailable browser storage', () => {
  globalThis.sessionStorage = storage()
  resetCheckoutIdempotencyKey()
  const key = getCheckoutIdempotencyKey()
  assert.equal(getCheckoutIdempotencyKey(), key)
  resetCheckoutIdempotencyKey()
  assert.notEqual(getCheckoutIdempotencyKey(), key)
  resetCheckoutIdempotencyKey()
  globalThis.sessionStorage = { getItem() { throw Error('blocked') }, removeItem() { throw Error('blocked') } }
  const fallback = getCheckoutIdempotencyKey()
  assert.equal(getCheckoutIdempotencyKey(), fallback)
  resetCheckoutIdempotencyKey()
})

test('saved lists reject malformed storage and preserve explicit zero/null snapshot values', () => {
  globalThis.localStorage = storage()
  globalThis.window = { dispatchEvent() { } }
  localStorage.setItem(FAVORITES_KEY, 'invalid')
  assert.deepEqual(readList(FAVORITES_KEY), [])
  toggleSavedProduct(FAVORITES_KEY, { id: 42, price: 100, salePrice: 0 })
  assert.equal(readList(FAVORITES_KEY)[0].salePrice, 0)
  toggleSavedProduct(FAVORITES_KEY, { id: '42' })
  assert.deepEqual(readList(FAVORITES_KEY), [])
})

test('comparison limit applies before adding another product', () => {
  globalThis.localStorage = storage()
  globalThis.window = { dispatchEvent() { } }
  for (let id = 1; id <= MAX_COMPARE; id++) toggleSavedProduct(COMPARE_KEY, { id })
  assert.equal(toggleSavedProduct(COMPARE_KEY, { id: 99 }).limited, true)
  assert.equal(readList(COMPARE_KEY).length, MAX_COMPARE)
})

test('configurator restores saved IDs and removes an incompatible board after a CPU switch', async () => {
  globalThis.localStorage = storage()
  localStorage.setItem('compzona_cfg_v3', JSON.stringify({ cpu: 1, mobo: 2 }))
  const scope = effectScope()
  let notices = 0
  const build = scope.run(() => useBuildSelection([{ key: 'cpu' }, { key: 'mobo' }], () => notices++))
  build.restore({ cpu: [{ id: 1, socket: 'AM4' }], mobo: [{ id: 2, socket: 'AM4' }] })
  await nextTick()
  build.selected.cpu = { id: 3, socket: 'AM5' }
  await nextTick()
  assert.equal(build.selected.mobo, undefined)
  assert.equal(notices, 1)
  scope.stop()
})
