const TOKEN_KEY = 'compzona_admin_token'
export function createAdminTokenStore(storage = () => globalThis.sessionStorage) {
  let token = '', initialized = false
  return {
    get() {
      if (!initialized) {
        initialized = true
        try { token = storage()?.getItem(TOKEN_KEY) || '' } catch { /* Tab memory is sufficient. */ }
      }
      return token
    },
    set(value) {
      initialized = true
      token = typeof value === 'string' ? value : ''
      try {
        if (token) storage()?.setItem(TOKEN_KEY, token)
        else storage()?.removeItem(TOKEN_KEY)
      } catch { /* Do not fall back to persistent localStorage. */ }
    },
  }
}
