import { readStoredValue, removeStoredValue } from '../../../shared/browserStorage.js'
import { computed, reactive, watch } from 'vue'

const storageKey = 'hardora_cfg_v3'
export function readSavedBuild(groups) {
  try {
    const saved = JSON.parse(readStoredValue(localStorage, storageKey) ?? '{}')
    return Object.fromEntries(groups.filter(group => Number.isSafeInteger(Number(saved?.[group.key])) && Number(saved[group.key]) > 0)
      .map(group => [group.key, Number(saved[group.key])]))
  } catch { return {} }
}
export const requiredSlots = ['cpu', 'mobo', 'ram', 'psu', 'case']

const key = value => String(value ?? '').trim().toLowerCase()
export const socketsMatch = (a, b) => !key(a) || !key(b) || key(a) === key(b)

function formFactor(value) {
  const normalized = key(value).replace(/[ -]/g, '')
  if (normalized === 'matx') return 'microatx'
  if (normalized === 'mitx') return 'miniitx'
  return ['atx', 'eatx', 'microatx', 'miniitx'].includes(normalized) ? normalized : null
}

function caseSupports(board, chassis) {
  const factor = formFactor(board)
  const supported = String(chassis ?? '').split(/[/,;]/).filter(x => x.trim()).map(formFactor)
  return !factor || !supported.length || supported.includes(null) || supported.includes(factor)
}

export function useBuildSelection(groups, onBoardRemoved) {
  const selected = reactive({})
  const savedIds = readSavedBuild(groups)
  const touched = new Set()
  const totalPrice = computed(() => Object.values(selected).reduce((sum, item) => sum + Number(item?.price || 0), 0))
  const selectedRequired = computed(() => requiredSlots.filter(slot => selected[slot]).length)
  const cpuOk = computed(() => socketsMatch(selected.cpu?.socket, selected.mobo?.socket))
  const caseOk = computed(() => caseSupports(selected.mobo?.formFactor, selected.case?.formFactor))

  const powerNeed = computed(() => {
    const cpu = Number(selected.cpu?.powerNeed || 0)
    const gpu = Number(selected.gpu?.powerNeed || 0)
    const fan = selected.fan ? 10 : 0
    return cpu || gpu || fan ? Math.ceil((cpu + gpu + fan + 100) * 1.25) : 0
  })
  const psuOk = computed(() => {
    const wattage = Number(selected.psu?.watt || 0)
    return !powerNeed.value || !wattage || wattage >= powerNeed.value
  })
  const canCheckout = computed(() =>
    selectedRequired.value === requiredSlots.length && cpuOk.value && caseOk.value && psuOk.value)

  watch(() => selected.cpu?.socket, (socket, previous) => {
    if (!socket || !previous || socketsMatch(socket, selected.mobo?.socket)) return
    delete selected.mobo
    touched.add('mobo')
    onBoardRemoved()
  })

  watch(selected, () => {
    try {
      const ids = Object.fromEntries(Object.entries(selected).map(([slot, item]) => [slot, item.id]))
      if (Object.keys(ids).length) localStorage.setItem(storageKey, JSON.stringify(ids))
      else removeStoredValue(localStorage, storageKey)
    } catch {
      // Selection remains available in the current tab when storage is unavailable.
    }
  })

  function restore(catalog) {
    try {
      const ids = savedIds
      for (const { key: slot } of groups) {
        if (selected[slot] || touched.has(slot)) continue
        const item = (catalog[slot] || []).find(row => row.id === Number(ids?.[slot]))
        if (item) selected[slot] = item
      }
    } catch {
      // Obsolete or unreadable storage does not prevent configuring a new PC.
    }
  }

  const reset = () => {
    for (const group of groups) touched.add(group.key)
    for (const slot of Object.keys(selected)) delete selected[slot]
  }
  const select = (slot, item) => { touched.add(slot); selected[slot] = item }
  const clear = slot => { touched.add(slot); delete selected[slot] }
  const products = () => groups.map(group => selected[group.key]?.raw).filter(Boolean)
  return { selected, savedIds, select, clear, totalPrice, selectedRequired, cpuOk, caseOk, powerNeed, psuOk, canCheckout, restore, reset, products }
}
