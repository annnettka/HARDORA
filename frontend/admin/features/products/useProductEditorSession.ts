import { computed, onBeforeUnmount, ref, watch } from 'vue'
import API from '../../api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'
import { changedProductFields, snapshotPayload, type ProductPayload } from './productPatch.ts'
import type { EditorProduct } from '../../../shared/contracts/catalog.ts'
import { isVersionConflict } from './productErrors.js'

type EditorId = string | number | null | undefined
type Options = {
  id: () => EditorId
  reset: () => void
  hydrate: (product: EditorProduct) => void
  payload: () => ProductPayload
  saved: () => void
  validate?: () => string | undefined
  loadMessage: string
  reloadOnConflict?: boolean
}

// The three editor families own their fields and mapping; this owns their asynchronous session.
export function useProductEditorSession(options: Options) {
  const loading = ref(false), saving = ref(false), loadError = ref('')
  const gate = createRequestGate()
  const initial = ref<ProductPayload>({})
  let version: string | null = null
  const editing = () => options.id() != null && options.id() !== 'new'
  const dirty = computed(() => {
    try { return Object.keys(changedProductFields(snapshotPayload(options.payload()), initial.value)).length > 0 }
    catch { return true } // An invalid monetary draft is still a changed draft.
  })

  async function load() {
    const request = gate.begin(), id = options.id()
    saving.value = false
    loading.value = false
    loadError.value = ''
    version = null
    options.reset()
    if (id == null || id === 'new') {
      initial.value = snapshotPayload(options.payload())
      return
    }
    loading.value = true
    try {
      const product: EditorProduct = await API.get(id, { signal: request.signal })
      if (!request.isCurrent()) return
      options.hydrate(product)
      version = product.rowVersion ?? product.RowVersion ?? null
      if (!version) throw new Error('Відсутня версія товару. Оновіть форму перед збереженням.')
      initial.value = snapshotPayload(options.payload())
    } catch (error: any) {
      if (request.isCurrent()) loadError.value = error?.message || options.loadMessage
    } finally {
      if (request.isCurrent()) loading.value = false
    }
  }

  async function save() {
    if (loading.value || saving.value || loadError.value) return
    const message = options.validate?.()
    if (message) { alert(message); return }
    const request = gate.capture(), id = options.id()
    saving.value = true
    try {
      const payload = snapshotPayload(options.payload())
      if (editing()) {
        if (!version) throw new Error('Оновіть форму перед збереженням.')
        await API.update(id, { ...changedProductFields(payload, initial.value), rowVersion: version })
      } else await API.create(payload)
      if (request.isCurrent()) options.saved()
    } catch (error: any) {
      if (!request.isCurrent()) return
      if (isVersionConflict(error)) {
        alert('Цей товар вже був змінений іншим менеджером. Оновіть форму перед повторним збереженням.')
        if (options.reloadOnConflict) await load()
      } else alert('Помилка збереження' + (error?.message ? ': ' + error.message : ''))
    } finally {
      if (request.isCurrent()) saving.value = false
    }
  }

  async function remove() {
    if (loading.value || saving.value || loadError.value || !editing() || !version) return
    const request = gate.capture(), id = options.id()
    saving.value = true
    try {
      await API.remove(id, version)
      if (request.isCurrent()) options.saved()
    } catch {
      if (request.isCurrent()) alert('Помилка видалення')
    } finally {
      if (request.isCurrent()) saving.value = false
    }
  }

  watch(options.id, load, { immediate: true })
  onBeforeUnmount(() => gate.dispose())
  return { loading, saving, loadError, dirty, load, save, remove, capture: gate.capture }
}
