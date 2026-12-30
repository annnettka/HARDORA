import { reactive, readonly } from 'vue'

let seed = 1
const timers = new Map()

const state = reactive({
  items: []
})

function remove(id) {
  clearTimeout(timers.get(id))
  timers.delete(id)
  const idx = state.items.findIndex(x => x.id === id)
  if (idx !== -1) state.items.splice(idx, 1)
}

function clear() {
  for (const timer of timers.values()) clearTimeout(timer)
  timers.clear()
  state.items.splice(0)
}

function show(payload) {
  const id = seed++

  const toast = {
    id,
    type: payload?.type || 'info',
    title: payload?.title || '',
    message: payload?.message || '',
    duration: Number(payload?.duration ?? 3200),
  }

  state.items.push(toast)

  if (toast.duration > 0) {
    timers.set(id, setTimeout(() => {
      remove(id)
    }, toast.duration))
  }

  return id
}

if (import.meta.hot) import.meta.hot.dispose(() => { for (const timer of timers.values()) clearTimeout(timer); timers.clear() })

function success(title, message = '', duration = 3200) {
  return show({ type: 'success', title, message, duration })
}

function warning(title, message = '', duration = 3600) {
  return show({ type: 'warning', title, message, duration })
}

function error(title, message = '', duration = 3800) {
  return show({ type: 'error', title, message, duration })
}

function info(title, message = '', duration = 3000) {
  return show({ type: 'info', title, message, duration })
}

export function useToast() {
  return {
    toasts: readonly(state.items),
    show,
    success,
    warning,
    error,
    info,
    remove,
    clear
  }
}
