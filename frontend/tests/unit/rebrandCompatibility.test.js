import test from 'node:test'
import assert from 'node:assert/strict'
import { effectScope, nextTick } from 'vue'
import { readStoredValue, removeStoredValue } from '../../shared/browserStorage.js'
import { createAdminTokenStore } from '../../admin/features/adminToken.js'
import { readFavorites, readCompare } from '../../src/features/savedProducts/storage.js'
import { readSavedBuild, useBuildSelection } from '../../src/features/configurator/useBuildSelection.js'

const storage = values => {
  const entries = new Map(Object.entries(values))
  return { getItem: key => entries.get(key) ?? null, setItem: (key, value) => entries.set(key, value), removeItem: key => entries.delete(key) }
}

test('legacy saved lists migrate through the actual favorites and comparison reader', () => {
  globalThis.localStorage = storage({ 'compzona:favorites': '[{"id":42}]', 'compzona:compare': '[{"id":43}]' })
  assert.deepEqual(readFavorites(), [{ id: 42 }])
  assert.deepEqual(readCompare(), [{ id: 43 }])
  assert.equal(localStorage.getItem('compzona:favorites'), null)
  assert.equal(localStorage.getItem('hardora:compare'), '[{"id":43}]')
})

test('tab token migration preserves login and logout removes both identities', () => {
  const entries = storage({ compzona_admin_token: 'synthetic-legacy-tab-token' })
  const tokens = createAdminTokenStore(() => entries)
  assert.equal(tokens.get(), 'synthetic-legacy-tab-token')
  assert.equal(entries.getItem('hardora_admin_token'), 'synthetic-legacy-tab-token')
  entries.setItem('compzona_admin_token', 'synthetic-stale-token')
  tokens.set('')
  assert.equal(createAdminTokenStore(() => entries).get(), '')
})

test('pending checkout and confirmation migrate together without generating a new purchase key', async () => {
  globalThis.sessionStorage = storage({ compzona_checkout_idem_key: 'synthetic-pending-key', 'compzona_checkout_idem_key:confirmed': 'synthetic-pending-key' })
  const checkout = await import('../../src/features/checkout/idempotency.js?legacy-migration')
  assert.equal(checkout.getCheckoutIdempotencyKey(), 'synthetic-pending-key')
  assert.equal(checkout.isCheckoutConfirmed(), true)
  assert.equal(checkout.resetCheckoutIdempotencyKey('another-key'), false)
  assert.equal(checkout.resetCheckoutIdempotencyKey('synthetic-pending-key'), true)
  for (const name of ['compzona_checkout_idem_key', 'hardora_checkout_idem_key', 'compzona_checkout_idem_key:confirmed', 'hardora_checkout_idem_key:confirmed']) assert.equal(sessionStorage.getItem(name), null)
})

test('configurator restores legacy IDs and reset cannot resurrect the old selection', async () => {
  globalThis.localStorage = storage({ compzona_cfg_v3: '{"cpu":42}' })
  const groups = [{ key: 'cpu' }]
  assert.deepEqual(readSavedBuild(groups), { cpu: 42 })
  const scope = effectScope(), build = scope.run(() => useBuildSelection(groups, () => {}))
  build.restore({ cpu: [{ id: 42 }] })
  await nextTick()
  assert.equal(build.selected.cpu.id, 42)
  build.reset()
  await nextTick()
  assert.deepEqual(readSavedBuild(groups), {})
  scope.stop()
})

test('canonical state takes precedence and failed migration writes preserve readable legacy state', () => {
  const entries = storage({ 'hardora:chat:open': '0', 'compzona:chat:open': '1' })
  assert.equal(readStoredValue(entries, 'hardora:chat:open'), '0')
  entries.removeItem('hardora:chat:open')
  entries.setItem = () => { throw Error('quota') }
  assert.equal(readStoredValue(entries, 'hardora:chat:open'), '1')
  assert.equal(entries.getItem('compzona:chat:open'), '1')
})

test('chat privacy cleanup removes both namespaces without copying personal state', () => {
  for (const field of ['user', 'messages', 'sessionId']) {
    const entries = storage({ ['compzona:chat:' + field]: 'synthetic-private-state', ['hardora:chat:' + field]: 'synthetic-private-state' })
    removeStoredValue(entries, 'hardora:chat:' + field)
    assert.equal(entries.getItem('compzona:chat:' + field), null)
    assert.equal(entries.getItem('hardora:chat:' + field), null)
  }
})


test('actual admin API bootstrap removes both obsolete persistent credentials and keeps new login tab-only', async () => {
  globalThis.localStorage = storage({ compzona_admin_token: 'synthetic-obsolete-credential', hardora_admin_token: 'synthetic-obsolete-credential' })
  globalThis.sessionStorage = storage({})
  const { default: api } = await import('../../admin/api.js?persistent-cleanup-regression')
  assert.equal(localStorage.getItem('compzona_admin_token'), null)
  assert.equal(localStorage.getItem('hardora_admin_token'), null)
  api.auth.acceptToken('synthetic-new-tab-token')
  assert.equal(sessionStorage.getItem('hardora_admin_token'), 'synthetic-new-tab-token')
  assert.equal(localStorage.getItem('hardora_admin_token'), null)
  api.auth.logout()
})
