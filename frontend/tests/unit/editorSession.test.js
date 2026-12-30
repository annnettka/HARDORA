import test from 'node:test'
import assert from 'node:assert/strict'
import { createRequestGate } from '../../shared/async/requestGate.js'
import { changedProductFields, snapshotPayload } from '../../admin/features/products/productPatch.ts'
import { createRequire } from 'node:module'
import { createPartProductForm, hydratePartProductForm, partProductPayload } from '../../admin/features/products/partProductForm.ts'
import { createSystemProductForm, hydrateSystemProductForm } from '../../admin/features/products/systemProductForm.ts'
import { createEditorInventory } from '../../admin/features/editorInventory.ts'
import { normalizeEditorImages } from '../../admin/features/products/editorImages.ts'
import { addOrRemove, removeOne, makeFiltered } from '../../admin/features/products/editorControls.ts'

// Each SPA has its own installed Vue. Use the admin's reactive instance for admin composables.
const { ref } = createRequire(new URL('../../admin/package.json', import.meta.url))('vue')

test('request replacement aborts the old read and fences late success/error/finally work', async () => {
  const gate = createRequestGate()
  const first = gate.begin(), upload = gate.capture(), next = gate.begin()
  assert.equal(first.signal.aborted, true)
  assert.equal(first.isCurrent(), false)
  assert.equal(upload.isCurrent(), false)
  assert.equal(next.isCurrent(), true)
  gate.dispose()
  assert.equal(next.signal.aborted, true)
  assert.equal(next.isCurrent(), false)
})

test('modern product patches preserve omitted fields and send only deliberate null/empty clears', () => {
  const old = { Title: 'CPU', SalePrice: 0, Tags: ['keep'], Cpu: { family: 'Ryzen', socket: 'AM5' }, Stock: undefined }
  const next = { ...old, SalePrice: null, Cpu: { ...old.Cpu, socket: '' } }
  const patch = changedProductFields(snapshotPayload(next), snapshotPayload(old))
  assert.deepEqual(patch, { SalePrice: null, Cpu: { socket: '' } })
  assert.equal(Object.hasOwn(patch, 'Tags'), false)
  assert.equal(Object.hasOwn(patch, 'Stock'), false)
})

test('product patch treats arrays as explicit replacements and does not synthesize missing backend keys', () => {
  assert.deepEqual(changedProductFields({ Images: [], Sku: null }, { Images: ['old'], Hidden: 'keep', Sku: 'OLD' }), { Images: [], Sku: null })
  assert.deepEqual(changedProductFields({ Price: 100, SalePrice: 120 }, { Price: 100, SalePrice: 120 }), {})
})

test('part hydration and patch preserve hidden specs, tags and legacy inventory while editing a single field', () => {
  const form = createPartProductForm(), inventory = createEditorInventory()
  hydratePartProductForm(form, { title: 'CPU', price: 100, salePrice: 120, stock: 'в наявності', partKind: 'Процесори', cpu: { brand: 'AMD', family: 'Ryzen', socket: 'AM5' }, motherboard: { lan: 'hidden' } }, inventory)
  const initial = snapshotPayload(partProductPayload(form, 'main', ['main'], inventory.forSave(form.stockQty)))
  form.cpu.socket = ''
  const patch = changedProductFields(snapshotPayload(partProductPayload(form, 'main', ['main'], inventory.forSave(form.stockQty))), initial)
  assert.deepEqual(patch, { Cpu: { socket: '' } })
  assert.equal(form.motherboard.lan, 'hidden')
  assert.equal(form.cpu.family, 'Ryzen')
})

test('system hydration preserves Pascal aliases, zero sales, versions and image arrays without sharing input arrays', () => {
  const form = createSystemProductForm(), inventory = createEditorInventory()
  const source = { Title: 'PC', Price: 100, SalePrice: 0, RowVersion: 'current', Tags: ['keep'], Images: ['main'], Stock: '4', Fps4K: 60 }
  hydrateSystemProductForm(form, source, inventory)
  assert.equal(form.rowVersion, 'current')
  assert.equal(form.salePrice, 0)
  assert.equal(form.fps4k, 60)
  form.tags.push('new')
  assert.deepEqual(source.Tags, ['keep'])
})

test('image integrity preserves main-first ordering and removes only blanks/duplicates', () => {
  assert.deepEqual(normalizeEditorImages(' main ', ['second', 'main', '', 'second']), { main: 'main', list: ['main', 'second'] })
  assert.deepEqual(normalizeEditorImages('', ['first', 'second']), { main: 'first', list: ['first', 'second'] })
})

test('editor controls support both script refs and Vue-unwrapped template arrays', () => {
  const values = ref(['keep'])
  addOrRemove(values, 'next')
  assert.deepEqual(values.value, ['keep', 'next'])
  removeOne(values.value, 'keep')
  addOrRemove(values.value, 'next')
  assert.deepEqual(values.value, [])
})

test('editor option filtering is reactive and preserves unknown selected legacy values', () => {
  const query = ref('')
  const options = ['AMD', 'Intel']
  const visible = makeFiltered(query, options)
  assert.deepEqual(visible.value, options)
  query.value = '  INT '
  assert.deepEqual(visible.value, ['Intel'])
  assert.deepEqual(options, ['AMD', 'Intel'])
})
