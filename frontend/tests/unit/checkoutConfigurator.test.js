import test from 'node:test'
import assert from 'node:assert/strict'
import { effectScope, nextTick } from 'vue'
import { createOrderedQueue } from '../../shared/async/orderedQueue.js'
import { createCheckoutForm, contactValid, deliveryValid, paymentValid, checkoutPayload } from '../../src/features/checkout/form.js'
import { getCheckoutIdempotencyKey, resetCheckoutIdempotencyKey, markCheckoutConfirmed, isCheckoutConfirmed } from '../../src/features/checkout/idempotency.js'
import { readSavedBuild, useBuildSelection } from '../../src/features/configurator/useBuildSelection.js'
import { pickerItems } from '../../src/features/configurator/pickerItems.js'
import { isConfiguratorProduct } from '../../src/features/configurator/partProduct.js'
import { configuratorGroups } from '../../src/features/configurator/groups.js'

test('configurator restoration accepts documented legacy part aliases without accepting a different slot or family', () => {
  for (const group of configuratorGroups) {
    for (const partKind of [group.partKind, group.key, ...(group.key === 'mobo' ? ['motherboard'] : [])]) {
      assert.equal(isConfiguratorProduct({ productType: 'part', partKind }, group), true, partKind)
    }
    assert.equal(isConfiguratorProduct({ productType: 'pc', partKind: group.partKind }, group), false)
    assert.equal(isConfiguratorProduct({ productType: 'part', partKind: 'unknown' }, group), false)
  }
  assert.equal(isConfiguratorProduct({ ProductType: 'part', PartKind: 'MOTHERBOARD' }, configuratorGroups[1]), true)
  assert.equal(isConfiguratorProduct({ productType: 'part', partKind: 'mobo' }, configuratorGroups[0]), false)
})

const storage = () => { const entries = new Map(); return { getItem: key => entries.get(key), setItem: (key, value) => entries.set(key, value), removeItem: key => entries.delete(key) } }
test('contact guidance requires names and the existing minimum phone length', () => {
  const form = createCheckoutForm()
  assert.equal(contactValid(form), false)
  Object.assign(form, { lastName: ' Buyer ', firstName: ' Test ', phone: '123456' })
  assert.equal(contactValid(form), true)
  form.lastName = ' '
  assert.equal(contactValid(form), false)
})
test('delivery guidance respects pickup, depot, courier and unknown modes', () => {
  const form = createCheckoutForm()
  assert.equal(deliveryValid(form), false)
  Object.assign(form, { city: ' City ', warehouse: ' 1 ' })
  assert.equal(deliveryValid(form), true)
  form.deliveryType = 'nova_courier'
  assert.equal(deliveryValid(form), false)
  form.address = ' Street '
  assert.equal(deliveryValid(form), true)
  form.deliveryType = 'pickup'
  form.city = ''
  assert.equal(deliveryValid(form), true)
  form.deliveryType = 'unknown'
  assert.equal(deliveryValid(form), false)
})
test('payment guidance preserves all current methods and installment fields', () => {
  const form = createCheckoutForm()
  for (const method of ['card', 'cod', 'cashless']) { form.paymentType = method; assert.equal(paymentValid(form), true) }
  form.paymentType = 'credit'
  assert.equal(paymentValid(form), false)
  form.credit.enabled = true
  assert.equal(paymentValid(form), true)
  form.credit.months = 0
  assert.equal(paymentValid(form), false)
})
test('checkout DTO contains server item IDs, trimmed fulfillment and quoted total', () => {
  const form = createCheckoutForm()
  Object.assign(form, { lastName: ' Buyer ', firstName: ' Test ', phone: ' 123456 ', paymentType: 'cod', deliveryType: 'pickup' })
  const result = checkoutPayload(form, [{ productId: '42', qty: 2, price: 99999 }], 0, '')
  assert.deepEqual(result.items, [{ productId: 42, qty: 2 }])
  assert.equal(result.total, 0)
  assert.equal(result.customer.name, 'Buyer Test')
  assert.deepEqual(result.fulfillment, { deliveryMode: 'pickup', paymentMethod: 'cod' })
})
test('cart queue orders reads after writes and continues after a rejected operation', async () => {
  const queue = createOrderedQueue(), seen = []
  let release
  const barrier = new Promise(resolve => { release = resolve })
  const first = queue.enqueue(async () => { await barrier; seen.push('write') })
  const failed = queue.enqueue(() => { seen.push('failure'); throw Error('expected') })
  const caught = assert.rejects(failed, /expected/)
  const read = queue.enqueue(() => seen.push('read'))
  await Promise.resolve()
  assert.deepEqual(seen, [])
  release()
  await Promise.all([first, caught, read, queue.whenIdle()])
  assert.deepEqual(seen, ['write', 'failure', 'read'])
})
test('a late checkout response cannot confirm or reset a newer attempt', () => {
  globalThis.sessionStorage = storage()
  resetCheckoutIdempotencyKey()
  const first = getCheckoutIdempotencyKey()
  assert.equal(isCheckoutConfirmed(), false)
  assert.equal(markCheckoutConfirmed(first), true)
  assert.equal(isCheckoutConfirmed(), true)
  resetCheckoutIdempotencyKey(first)
  const second = getCheckoutIdempotencyKey()
  assert.notEqual(second, first)
  assert.equal(markCheckoutConfirmed(first), false)
  assert.equal(resetCheckoutIdempotencyKey(first), false)
  assert.equal(getCheckoutIdempotencyKey(), second)
  assert.equal(isCheckoutConfirmed(), false)
  resetCheckoutIdempotencyKey()
})
test('saved build storage rejects malformed IDs and ignores unknown slots', () => {
  globalThis.localStorage = storage()
  localStorage.setItem('compzona_cfg_v3', JSON.stringify({ cpu: 42, mobo: -1, ram: 'oops', alien: 90 }))
  assert.deepEqual(readSavedBuild([{ key: 'cpu' }, { key: 'mobo' }, { key: 'ram' }]), { cpu: 42 })
})
test('late restoration respects deliberate clear, reset and newer selections', async () => {
  globalThis.localStorage = storage()
  localStorage.setItem('compzona_cfg_v3', JSON.stringify({ cpu: 42, mobo: 43 }))
  const scope = effectScope()
  const build = scope.run(() => useBuildSelection([{ key: 'cpu' }, { key: 'mobo' }], () => { }))
  build.clear('cpu')
  build.select('mobo', { id: 99 })
  build.restore({ cpu: [{ id: 42 }], mobo: [{ id: 43 }] })
  assert.equal(build.selected.cpu, undefined)
  assert.equal(build.selected.mobo.id, 99)
  build.reset()
  build.restore({ cpu: [{ id: 42 }], mobo: [{ id: 43 }] })
  assert.deepEqual({ ...build.selected }, {})
  await nextTick()
  scope.stop()
})
test('picker keeps socket and brand restrictions while searching existing displayed metadata', () => {
  const rows = [{ title: 'Board', socket: 'AM5', brand: 'AMD' }, { title: 'Unknown board', brand: 'AMD' }, { title: 'Intel', socket: 'LGA1700', brand: 'Intel' }]
  assert.deepEqual(pickerItems(rows, 'mobo', null, 'am5', 'board'), [rows[0]])
  assert.deepEqual(pickerItems(rows, 'cpu', 'Intel', null, ''), [rows[2]])
})
