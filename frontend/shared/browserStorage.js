// Compatibility boundary for browser state created before the technical rebrand.
// Copy only when the destination write succeeds; never resurrect removed state.
const legacyKeys = Object.freeze({
  'hardora:favorites': 'compzona:favorites',
  'hardora:compare': 'compzona:compare',
  hardora_admin_token: 'compzona_admin_token',
  hardora_checkout_idem_key: 'compzona_checkout_idem_key',
  'hardora_checkout_idem_key:confirmed': 'compzona_checkout_idem_key:confirmed',
  hardora_cfg_v3: 'compzona_cfg_v3',
  'hardora:chat:open': 'compzona:chat:open',
  'hardora:chat:user': 'compzona:chat:user',
  'hardora:chat:messages': 'compzona:chat:messages',
  'hardora:chat:sessionId': 'compzona:chat:sessionId',
})

export function readStoredValue(storage, key) {
  const current = storage?.getItem(key)
  if (current != null) return current
  const legacy = legacyKeys[key]
  if (!legacy) return null
  const value = storage?.getItem(legacy) ?? null
  if (value != null) {
    try { storage.setItem(key, value); storage.removeItem(legacy) }
    catch { /* Preserve the readable legacy value when persistence is unavailable. */ }
  }
  return value
}

export function removeStoredValue(storage, key) {
  for (const name of [key, legacyKeys[key]].filter(Boolean)) {
    try { storage?.removeItem(name) } catch { /* Attempt both even when one removal fails. */ }
  }
}
