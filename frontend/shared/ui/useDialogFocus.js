import { ref, watch, nextTick, onScopeDispose } from 'vue'

const stack = []
const controls = 'button:not([disabled]),a[href],input:not([disabled]),select:not([disabled]),textarea:not([disabled]),[tabindex]:not([tabindex="-1"])'
// A small lifecycle owner for modal keyboard behavior, shared by both SPA entry points.
export function useDialogFocus(isOpen, close) {
  const dialog = ref(null)
  const owner = Symbol('dialog')
  let previous, release, generation = 0
  const visibleControls = () => [...(dialog.value?.querySelectorAll(controls) || [])].filter(node => node.getClientRects().length && !node.hidden)
  function key(event) {
    if (stack.at(-1) !== owner || !dialog.value) return
    if (event.key === 'Escape') { event.preventDefault(); event.stopImmediatePropagation(); close(); return }
    if (event.key !== 'Tab') return
    const items = visibleControls(), first = items[0], last = items.at(-1)
    if (!first) { event.preventDefault(); dialog.value.focus(); return }
    if (event.shiftKey && (document.activeElement === first || document.activeElement === dialog.value || !dialog.value.contains(document.activeElement))) {
      event.preventDefault(); last.focus()
    } else if (!event.shiftKey && (document.activeElement === last || !dialog.value.contains(document.activeElement))) {
      event.preventDefault(); first.focus()
    }
  }
  function stop() {
    generation++
    release?.()
    release = undefined
  }
  watch(() => isOpen() && dialog.value, async element => {
    stop()
    if (!element) return
    const revision = generation
    previous = document.activeElement
    stack.push(owner)
    document.addEventListener('keydown', key, true)
    release = () => {
      const wasTop = stack.at(-1) === owner
      const index = stack.indexOf(owner)
      if (index !== -1) stack.splice(index, 1)
      document.removeEventListener('keydown', key, true)
      if (wasTop && previous?.isConnected) previous.focus({ preventScroll: true })
    }
    await nextTick()
    if (revision === generation) element.focus({ preventScroll: true })
  }, { flush: 'post', immediate: true })
  onScopeDispose(stop)
  return dialog
}
