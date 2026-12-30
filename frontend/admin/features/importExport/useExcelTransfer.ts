import { computed, ref, onScopeDispose } from 'vue'
import API from '../../api.js'
import { createRequestGate } from '../../../shared/async/requestGate.js'

export function useExcelTransfer(imported: () => void, closed: () => void) {
  const exporting = ref(false), importing = ref(false)
  const onlyPc = ref(false), onlyPeripheral = ref(false), onlyParts = ref(false)
  const busy = computed(() => exporting.value || importing.value)
  const gate = createRequestGate()
  const downloads = new Map<string, ReturnType<typeof setTimeout>>()
  const revoke = (url: string) => { URL.revokeObjectURL(url); downloads.delete(url) }
  onScopeDispose(() => { gate.dispose(); for (const [url, timer] of downloads) { clearTimeout(timer); revoke(url) } })
  async function onDownload() {
    if (busy.value) return
    const ticket = gate.capture()
    exporting.value = true
    try {
      const blob = await API.exportProductsExcel({ pc: onlyPc.value, peripheral: onlyPeripheral.value, parts: onlyParts.value })
      if (!ticket.isCurrent()) return
      const url = URL.createObjectURL(blob), link = document.createElement('a')
      link.href = url; link.download = 'products.xlsx'
      document.body.appendChild(link); link.click(); link.remove()
      downloads.set(url, setTimeout(() => revoke(url), 1000))
    } catch { if (ticket.isCurrent()) alert('Не вдалося скачати Excel') }
    finally { if (ticket.isCurrent()) exporting.value = false }
  }
  async function onPickFile(event: Event) {
    const input = event.target as HTMLInputElement, file = input.files?.[0]
    if (!file || busy.value) return
    const ticket = gate.capture()
    importing.value = true
    try {
      await API.importProductsExcel(file)
      if (!ticket.isCurrent()) return
      alert('Excel успішно імпортовано')
      imported(); closed()
    } catch { if (ticket.isCurrent()) alert('Не вдалося імпортувати Excel') }
    finally { if (ticket.isCurrent()) importing.value = false; input.value = '' }
  }
  const onClose = () => { if (!busy.value) closed() }
  return { exporting, importing, onlyPc, onlyPeripheral, onlyParts, busy, onDownload, onPickFile, onClose }
}
