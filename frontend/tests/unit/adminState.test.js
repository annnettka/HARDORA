import test from 'node:test'
import assert from 'node:assert/strict'
import { createRequire } from 'node:module'
import { createAdminTokenStore } from '../../admin/features/adminToken.js'
import { useAdminSession } from '../../admin/features/useAdminSession.ts'
import { useOrderEditor } from '../../admin/features/useOrderEditor.js'
import { isVersionConflict } from '../../admin/features/products/productErrors.js'
import { nextOrderAction, formatDate } from '../../admin/features/orders/orderPresentation.js'
import { leaseStyle } from '../../shared/ui/scrollLock.js'
import { FAVORITES_KEY, readList, toggleSavedProduct } from '../../src/features/savedProducts/storage.js'
const { effectScope, ref, nextTick } = createRequire(new URL('../../admin/package.json', import.meta.url))('vue')
const deferred = () => { let resolve, reject; const promise = new Promise((yes, no) => { resolve = yes; reject = no }); return { promise, resolve, reject } }
const flush = async () => { await nextTick(); await nextTick() }

test('admin token memory supports blocked storage and logout removes the active credential', () => {
  const tokens = createAdminTokenStore(() => { throw Error('storage blocked') })
  assert.equal(tokens.get(), '')
  tokens.set('synthetic-tab-token')
  assert.equal(tokens.get(), 'synthetic-tab-token')
  tokens.set('')
  assert.equal(tokens.get(), '')
})
test('product identity conflicts are not misclassified as stale-version conflicts', () => {
  assert.equal(isVersionConflict({ status: 409, data: { code: 'duplicate_identity' } }), false)
  assert.equal(isVersionConflict({ status: 409, data: { code: 'stale_version' } }), true)
  assert.equal(isVersionConflict({ status: 428 }), true)
  assert.equal(isVersionConflict({ status: 400 }), false)
})
test('actual order composable ignores stale loads and their finalizers', async () => {
  const old = deferred(), current = deferred(), signals = [], scope = effectScope(), id = ref(42)
  const editor = scope.run(() => useOrderEditor(() => id.value, () => { }, { orders: { get: (value, options) => { signals.push(options.signal); return value === 42 ? old.promise : current.promise } } }))
  id.value = 43
  await flush()
  assert.equal(signals[0].aborted, true)
  old.resolve({ id: 42, status: 'new', version: 'OLD' })
  await flush()
  assert.equal(editor.order.value, null)
  assert.equal(editor.loading.value, true)
  current.resolve({ id: 43, status: 'processing', version: 'CURRENT' })
  await flush()
  assert.equal(editor.order.value.id, 43)
  assert.equal(editor.nextAction.value.status, 'shipped')
  scope.stop()
})
test('actual order status save captures its version and cannot emit saved after selection changes', async () => {
  const write = deferred(), scope = effectScope(), id = ref(42), writes = []
  let saves = 0
  const editor = scope.run(() => useOrderEditor(() => id.value, () => saves++, {
    orders: {
      get: async value => ({ id: value, status: 'new', version: 'VERSION-' + value }),
      update: (value, payload) => { writes.push([value, payload]); return write.promise },
    }
  }))
  await flush()
  const pending = editor.saveStatus('processing')
  id.value = 43
  await flush()
  write.resolve({ id: 42, status: 'processing', version: 'NEXT' })
  await pending
  assert.deepEqual(writes, [[42, { status: 'processing', version: 'VERSION-42' }]])
  assert.equal(editor.order.value.id, 43)
  assert.equal(editor.order.value.status, 'new')
  assert.equal(saves, 0)
  assert.equal(editor.saving.value, false)
  scope.stop()
})
test('current order saves use the returned committed version and surface conflicts without erasing the order', async () => {
  const scope = effectScope(), notices = []
  globalThis.alert = message => notices.push(message)
  let conflict = false, saves = 0
  const editor = scope.run(() => useOrderEditor(() => 42, () => saves++, {
    orders: {
      get: async () => ({ id: 42, status: 'new', version: 'OLD' }),
      update: async () => { if (conflict) throw { status: 409, data: { message: 'Conflict fixture' } }; return { id: 42, status: 'processing', version: 'NEW' } },
    }
  }))
  await flush()
  await editor.saveStatus('processing')
  assert.equal(editor.order.value.version, 'NEW')
  assert.equal(saves, 1)
  conflict = true
  await editor.saveStatus('shipped')
  assert.equal(editor.order.value.status, 'processing')
  assert.deepEqual(notices, ['Conflict fixture'])
  scope.stop()
})
test('logout fences an already sent login and prevents accepting a late token', async () => {
  const response = deferred(), accepted = [], scope = effectScope()
  let authenticated = 0, signedOut = 0
  const session = scope.run(() => useAdminSession(async () => { authenticated++ }, () => signedOut++, {
    auth: {
      login: () => response.promise, me: async () => ({}), acceptToken: value => accepted.push(value), logout: () => accepted.push(''),
    }
  }))
  const pending = session.login()
  session.logout()
  response.resolve({ token: 'synthetic-old-token' })
  await pending
  assert.deepEqual(accepted, [''])
  assert.equal(authenticated, 0)
  assert.equal(signedOut, 1)
  assert.equal(session.isAuthed.value, false)
  scope.stop()
})
test('saved-product writes retain same-tab functionality when browser storage is denied', () => {
  globalThis.localStorage = { getItem() { throw Error('blocked') }, setItem() { throw Error('blocked') } }
  globalThis.window = { dispatchEvent() { } }
  toggleSavedProduct(FAVORITES_KEY, { id: 100, salePrice: 0 })
  assert.equal(readList(FAVORITES_KEY)[0].salePrice, 0)
  toggleSavedProduct(FAVORITES_KEY, { id: 100 })
  assert.deepEqual(readList(FAVORITES_KEY), [])
})
test('overlapping style leases preserve the style set by their previous owner', () => {
  const element = { style: { touchAction: 'pan-y' } }
  const first = leaseStyle(element, 'touchAction', 'none'), second = leaseStyle(element, 'touchAction', 'none')
  first()
  assert.equal(element.style.touchAction, 'none')
  second(); second()
  assert.equal(element.style.touchAction, 'pan-y')
})
test('order presentation gives no invented transition for terminal or unknown states', () => {
  assert.equal(nextOrderAction('new').status, 'processing')
  for (const status of ['done', 'cancelled', 'unknown']) assert.equal(nextOrderAction(status), null)
  assert.equal(formatDate('not-a-date'), '—')
})
