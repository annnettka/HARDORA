import { ref, onScopeDispose } from 'vue'
import API from '../api.js'
import { createRequestGate } from '../../shared/async/requestGate.js'

export function useAdminSession(onAuthenticated: () => Promise<void>, onSignedOut: () => void, client = API) {
  const isAuthChecked = ref(false)
  const isAuthed = ref(false)
  const authError = ref('')
  const authenticating = ref(false)
  const gate = createRequestGate()
  const browser = typeof window === 'undefined' ? null : window
  browser?.addEventListener('hardora-admin-expired', expired)
  onScopeDispose(() => { browser?.removeEventListener('hardora-admin-expired', expired); gate.dispose(); client.auth.logout(); onSignedOut() })
  const loginForm = ref({
    username: '',
    password: ''
  })

  async function checkAuth() {
    const ticket = gate.begin()
    try {
      await client.auth.me({ signal: ticket.signal })
      if (ticket.isCurrent()) isAuthed.value = true
    } catch {
      if (ticket.isCurrent()) { client.auth.logout(); isAuthed.value = false }
    } finally {
      if (ticket.isCurrent()) isAuthChecked.value = true
    }
  }

  async function login() {
    if (authenticating.value) return
    const ticket = gate.begin()
    authenticating.value = true
    authError.value = ''

    try {
      const response = await client.auth.login(loginForm.value.username, loginForm.value.password, { signal: ticket.signal })
      if (!ticket.isCurrent()) return
      if (!response?.token) throw Error('Відсутній токен доступу')
      client.auth.acceptToken(response.token)
      loginForm.value.password = ''
      await client.auth.me({ signal: ticket.signal })
      if (!ticket.isCurrent()) return
      isAuthed.value = true
      await onAuthenticated()
    } catch (e: any) {
      if (!ticket.isCurrent()) return
      client.auth.logout()
      authError.value = e?.status === 429
        ? 'Забагато спроб. Спробуйте через хвилину.'
        : e?.data?.message || 'Не вдалося увійти'
      isAuthed.value = false
    } finally {
      if (ticket.isCurrent()) { authenticating.value = false; isAuthChecked.value = true; loginForm.value.password = '' }
    }
  }

  function expired() {
    resetSession()
    authError.value = 'Сесія завершилась. Увійдіть ще раз.'
  }

  async function logout() {
    // Revoke while the bearer is still available. Local clearing alone cannot revoke a JWT.
    const ticket = gate.begin()
    let failed = false
    try { await client.auth.revokeSession?.({ signal: ticket.signal }) } catch { failed = true }
    if (!ticket.isCurrent()) return
    resetSession()
    if (failed) authError.value = 'Вихід на цьому пристрої виконано. Серверне відкликання не підтверджено; сесія спливе автоматично.'
  }

  function resetSession() {
    gate.cancel()
    client.auth.logout()
    isAuthed.value = false
    authenticating.value = false
    loginForm.value.password = ''
    authError.value = ''
    onSignedOut()
  }

  return { isAuthChecked, isAuthed, authError, authenticating, loginForm, login, checkAuth, logout }
}
