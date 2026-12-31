import { readStoredValue, removeStoredValue } from '../../../shared/browserStorage.js'
const STORAGE_KEY = 'hardora_checkout_idem_key'
let key
let confirmedKey
const CONFIRMED_KEY = STORAGE_KEY + ':confirmed'

export function getCheckoutIdempotencyKey() {
  if (key) return key
  const random = () => Array.from(crypto.getRandomValues(new Uint8Array(16)), byte => byte.toString(16).padStart(2, '0')).join('')
  try {
    key = readStoredValue(sessionStorage, STORAGE_KEY) || random()
    sessionStorage.setItem(STORAGE_KEY, key)
  } catch {
    key ??= random()
  }
  return key
}

export function isCheckoutConfirmed() {
  try { confirmedKey ||= readStoredValue(sessionStorage, CONFIRMED_KEY) } catch { /* Optional storage. */ }
  return confirmedKey === getCheckoutIdempotencyKey()
}

export function markCheckoutConfirmed(expectedKey) {
  if (getCheckoutIdempotencyKey() !== expectedKey) return false
  confirmedKey = expectedKey
  try { sessionStorage.setItem(CONFIRMED_KEY, expectedKey) } catch { /* No customer data is stored. */ }
  return true
}

export function resetCheckoutIdempotencyKey(expectedKey) {
  if (expectedKey && getCheckoutIdempotencyKey() !== expectedKey) return false
  key = undefined
  confirmedKey = undefined
  try { removeStoredValue(sessionStorage, STORAGE_KEY) } catch { /* Browser storage is optional. */ }
  try { removeStoredValue(sessionStorage, CONFIRMED_KEY) } catch { /* Browser storage is optional. */ }
  return true
}
