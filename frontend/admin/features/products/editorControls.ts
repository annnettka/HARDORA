import { computed, onBeforeUnmount, onMounted, type Ref } from 'vue'

export function makeFiltered(query: Ref<string>, options: readonly string[]) {
  return computed(() => {
    const value = String(query.value || '').trim().toLowerCase()
    return value ? options.filter(option => option.toLowerCase().includes(value)) : options
  })
}

export function addOrRemove(selection: Ref<string[]> | string[], value: string) {
  const values = new Set(Array.isArray(selection) ? selection : selection.value)
  values.has(value) ? values.delete(value) : values.add(value)
  if (Array.isArray(selection)) selection.splice(0, selection.length, ...values)
  else selection.value = [...values]
}

// Vue unwraps refs passed from templates. Mutate that reactive array; don't read `.value` on it.
export function removeOne(selection: string[], value: string) {
  selection.splice(0, selection.length, ...selection.filter(item => item !== value))
}

type Combo = { open: Ref<boolean>; element: Ref<HTMLElement | null>; query: Ref<string> }
export function useEditorCombos(combos: Combo[]) {
  function close(combo: Combo) { combo.open.value = false; combo.query.value = '' }
  function outside(event: MouseEvent) {
    for (const combo of combos) {
      if (combo.open.value && combo.element.value && !combo.element.value.contains(event.target as Node)) close(combo)
    }
  }
  function keyboard(event: KeyboardEvent) {
    if (event.key !== 'Escape') return
    const current = combos.find(combo => combo.open.value && combo.element.value?.contains(event.target as Node))
    if (current) { close(current); event.stopPropagation() }
  }
  onMounted(() => { document.addEventListener('click', outside); document.addEventListener('keydown', keyboard) })
  onBeforeUnmount(() => { document.removeEventListener('click', outside); document.removeEventListener('keydown', keyboard) })
}
