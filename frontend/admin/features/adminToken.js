import { readStoredValue, removeStoredValue } from '../../shared/browserStorage.js'
const TOKEN_KEY = 'hardora_admin_token'
export function createAdminTokenStore(storage = () => globalThis.sessionStorage) {
  let token = '', initialized = false
  return {
    get() {
      if (!initialized) {
        initialized = true
        try { token = readStoredValue(storage(), TOKEN_KEY) || '' } catch { /* Tab memory is sufficient. */ }
      }
      return token
    },
    set(value) {
      initialized = true
      token = typeof value === 'string' ? value : ''
      try {
        if (token) storage()?.setItem(TOKEN_KEY, token)
        else removeStoredValue(storage(), TOKEN_KEY)
      } catch { /* Do not fall back to persistent localStorage. */ }
    },
  }
}
