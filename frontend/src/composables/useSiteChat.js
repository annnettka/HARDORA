import { readStoredValue, removeStoredValue } from '../../shared/browserStorage.js'
import { computed, reactive, onScopeDispose } from 'vue'
import * as ChatApi from '@/api/chat.js'
import { createRequestGate } from '../../shared/async/requestGate.js'

const OPEN_KEY = 'hardora:chat:open'

function readOpenState() {
  try {
    // The server owns the session. Remove PII saved by earlier storefront builds.
    for (const key of ['user', 'messages', 'sessionId']) removeStoredValue(localStorage, `hardora:chat:${key}`)
    return readStoredValue(localStorage, OPEN_KEY) === '1'
  } catch {
    return false
  }
}

const state = reactive({
  open: readOpenState(),
  submittingProfile: false,
  sendingMessage: false,
  user: { name: '', phone: '' },
  form: { name: '', phone: '' },
  draft: '',
  messages: [],
  sessionId: '',
})

let loadingProfile
let pollTimer
let polling = false
let cursor = null
let owners = 0, lifetime = 0
const messagesGate = createRequestGate()
const profileGate = createRequestGate()

function setOpen(value) {
  state.open = value
  try {
    localStorage.setItem(OPEN_KEY, value ? '1' : '0')
  } catch {
    // Chat can run even when browser storage is disabled.
  }
}

function setProfile(profile) {
  state.sessionId = profile?.sessionId || ''
  state.user = { name: profile?.name || '', phone: profile?.phone || '' }
  state.form = { ...state.user }
}

function expireSession() {
  setProfile(null)
  state.messages = []
  cursor = null
  stopPolling()
}

function mergeMessages(items) {
  if (!items.length) return
  const messages = new Map(state.messages.filter(item => item.id > 0).map(item => [item.id, item]))
  for (const item of items) messages.set(item.id, item)
  state.messages = [...messages.values()].sort((a, b) => a.id - b.id)
}

async function syncMessagesFromServer() {
  const sessionId = state.sessionId
  if (!sessionId || polling || !state.open || document.hidden) return
  polling = true
  const ticket = messagesGate.begin()
  try {
    const data = await ChatApi.getMessages(cursor, { signal: ticket.signal })
    if (!ticket.isCurrent() || state.sessionId !== sessionId || !Array.isArray(data?.items)) return
    mergeMessages(data.items)
    cursor = data.items.at(-1)?.id ?? cursor ?? 0
  } catch (error) {
    if (ticket.isCurrent() && error.status === 404 && state.sessionId === sessionId) expireSession()
  } finally {
    if (ticket.isCurrent()) polling = false
  }
}

function startPolling() {
  if (!pollTimer && state.open && state.sessionId) pollTimer = setInterval(syncMessagesFromServer, 3000)
}

function stopPolling() {
  messagesGate.cancel()
  polling = false
  clearInterval(pollTimer)
  pollTimer = null
}

async function boot() {
  if (state.sessionId) {
    startPolling()
    return syncMessagesFromServer()
  }

  if (loadingProfile) return loadingProfile
  const ticket = profileGate.begin()
  loadingProfile = ChatApi.getSession({ signal: ticket.signal })
    .then(profile => {
      if (!ticket.isCurrent() || state.sessionId || state.submittingProfile) return
      setProfile(profile)
      startPolling()
      return syncMessagesFromServer()
    })
    .catch(() => { /* An initial visit can have no saved session. Keep any typed form data. */ })
    .finally(() => { if (ticket.isCurrent()) loadingProfile = null })
  return loadingProfile
}

function openChat() {
  setOpen(true)
  return boot()
}

function closeChat() {
  setOpen(false)
  stopPolling()
}

function toggleChat() {
  if (state.open) closeChat()
  else openChat()
}

async function saveProfile() {
  if (state.submittingProfile) return { ok: false, reason: 'busy' }
  const expected = lifetime
  const name = state.form.name.trim()
  const phone = state.form.phone.replace(/[^\d+]/g, '')
  if (!name || !phone) return { ok: false, reason: 'validation' }

  state.submittingProfile = true
  try {
    const profile = await ChatApi.startSession({ existingSessionId: state.sessionId || null, name, phone })
    if (expected !== lifetime) return { ok: false, reason: 'disposed' }
    if (profile.sessionId !== state.sessionId) {
      cursor = null
      state.messages = []
    }
    setProfile(profile)
    await syncMessagesFromServer()
    if (!state.messages.length) {
      state.messages = [{
        id: -1,
        role: 'agent',
        text: 'Вітаємо 👋 Напишіть ваше повідомлення, і ми відповімо якнайшвидше.',
        createdAtUtc: new Date().toISOString(),
      }]
    }
    startPolling()
    return { ok: true }
  } catch {
    return { ok: false, reason: 'request' }
  } finally {
    if (expected === lifetime) state.submittingProfile = false
  }
}

async function sendDraftMessage() {
  if (state.sendingMessage) return { ok: false, reason: 'busy' }
  const expected = lifetime, sessionId = state.sessionId
  const text = state.draft.trim()
  if (!text) return { ok: false, reason: 'empty' }
  if (!state.sessionId) return { ok: false, reason: 'session' }

  state.sendingMessage = true
  try {
    const result = await ChatApi.sendMessage({ sessionId: state.sessionId, text })
    if (expected !== lifetime || state.sessionId !== sessionId) return { ok: false, reason: 'disposed' }
    if (!result?.ok || !result.item) return { ok: false, reason: 'request' }
    mergeMessages([result.item])
    if (state.draft.trim() === text) state.draft = ''
    return { ok: true }
  } catch (error) {
    if (expected === lifetime && state.sessionId === sessionId && error.status === 404) expireSession()
    return { ok: false, reason: 'request' }
  } finally {
    if (expected === lifetime) state.sendingMessage = false
  }
}

export function useSiteChat() {
  owners++
  onScopeDispose(() => {
    if (--owners !== 0) return
    lifetime++
    stopPolling()
    profileGate.cancel()
    loadingProfile = null
    state.submittingProfile = false
    state.sendingMessage = false
  })
  return {
    state,
    isOpen: computed(() => state.open),
    hasProfile: computed(() => Boolean(state.sessionId)),
    messages: computed(() => state.messages),
    openChat,
    closeChat,
    toggleChat,
    saveProfile,
    sendDraftMessage,
    boot,
  }
}
