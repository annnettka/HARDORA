import { socketsMatch } from './useBuildSelection.js'
export function pickerItems(items, slot, brand, cpuSocket, search) {
  const query = search.trim().toLowerCase()
  return items.filter(item => {
    if (brand && ['cpu', 'gpu'].includes(slot) && String(item.brand || '').toLowerCase() !== String(brand).toLowerCase()) return false
    if (slot === 'mobo' && cpuSocket && (!item.socket || !socketsMatch(item.socket, cpuSocket))) return false
    return !query || [item.title, item.brand, item.socket, item.capacity, item.memoryType, item.formFactor].join(' ').toLowerCase().includes(query)
  })
}
