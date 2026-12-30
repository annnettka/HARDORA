import { computed, onBeforeUnmount, reactive, ref, watch } from 'vue'
import { lockScrolling, leaseStyle } from '../../../shared/ui/scrollLock.js'

export function useFilterPanel() {
  const filtersOpen = ref(false)
  const toggleFilters = () => { filtersOpen.value = !filtersOpen.value }
  const closeFilters = () => { filtersOpen.value = false }
  let releases: (() => void)[] = []
  const release = () => { releases.forEach(stop => stop()); releases = [] }

  watch(filtersOpen, open => {
    release()
    if (open) {
      releases = [lockScrolling(document.body), leaseStyle(document.body, 'touchAction', 'none'), leaseStyle(document.documentElement, 'overflowX', 'hidden')]
    }
  })
  onBeforeUnmount(() => {
    release()
  })

  return { filtersOpen, toggleFilters, closeFilters }
}

type Section = { key: string, options?: unknown[] }
export function useFilterOptionPaging(sections: () => Section[], counts: Record<string, number>,
  initial: number, step: number, canPage = (_section: Section) => true) {
  const limit = (key: string) => counts[key] ?? initial
  const visibleOptions = <T extends Section>(section: T): NonNullable<T['options']> =>
    (section.options ?? []).slice(0, limit(section.key)) as NonNullable<T['options']>
  const remainingCount = (section: Section) => Math.max(0, (section.options?.length ?? 0) - limit(section.key))
  const isExpandable = (section: Section) => canPage(section) && remainingCount(section) > 0
  const isCollapsible = (section: Section) => canPage(section) && limit(section.key) > initial
  function showMore(key: string) {
    const section = sections().find(item => item.key === key)
    if (section) counts[key] = Math.min(section.options?.length ?? 0, limit(key) + step)
  }
  function showLess(key: string) { counts[key] = initial }
  return { visibleOptions, remainingCount, isExpandable, isCollapsible, showMore, showLess }
}

export function useFilterSelection(changed: () => void = () => { }) {
  const picked = reactive<Record<string, Set<string>>>({})
  const pickedPlain = computed(() => Object.fromEntries(Object.entries(picked).map(([key, values]) => [key, [...values]])))
  const isPicked = (key: string, value: string) => picked[key]?.has(value) || false
  function toggleOption(key: string, value: string) {
    picked[key] ??= new Set<string>()
    picked[key].has(value) ? picked[key].delete(value) : picked[key].add(value)
    changed()
  }
  const clearSelections = () => { for (const key of Object.keys(picked)) delete picked[key] }
  return { picked, pickedPlain, isPicked, toggleOption, clearSelections }
}

type PriceRange = { min: number; max: number; from: number; to: number }
export function usePriceRange(price: PriceRange, { gap = 0, step = 1, changed = () => { } }: { gap?: number; step?: number; changed?: () => void } = {}) {
  const priceDraft = reactive({ from: String(price.from), to: String(price.to) })
  const clamp = (value: number, minimum: number, maximum: number) => Math.min(Math.max(value, minimum), maximum)
  const cleanNumber = (value: string) => Number(String(value).replace(/[^\d]/g, ''))
  const snap = (value: number) => Math.round(value / step) * step
  function syncDrafts() { priceDraft.from = String(price.from); priceDraft.to = String(price.to) }
  function applyFromDraft() {
    const raw = String(priceDraft.from).trim()
    if (!raw) {
      price.from = price.min
      if (price.to < price.from + gap) price.to = clamp(price.from + gap, price.min + gap, price.max)
    } else {
      const value = cleanNumber(raw)
      if (Number.isNaN(value)) { syncDrafts(); return }
      price.from = clamp(snap(value), price.min, price.to - gap)
    }
    syncDrafts(); changed()
  }
  function applyToDraft() {
    const raw = String(priceDraft.to).trim()
    if (!raw) {
      price.to = price.max
      if (price.from > price.to - gap) price.from = clamp(price.to - gap, price.min, price.max - gap)
    } else {
      const value = cleanNumber(raw)
      if (Number.isNaN(value)) { syncDrafts(); return }
      price.to = clamp(snap(value), price.from + gap, price.max)
    }
    syncDrafts(); changed()
  }
  function onMinSliderInput(raw: string) {
    const value = cleanNumber(raw)
    if (!Number.isNaN(value)) { price.from = clamp(value, price.min, price.to - gap); syncDrafts(); changed() }
  }
  function onMaxSliderInput(raw: string) {
    const value = cleanNumber(raw)
    if (!Number.isNaN(value)) { price.to = clamp(value, price.from + gap, price.max); syncDrafts(); changed() }
  }
  // Parts historically use continuous bounds; systems/peripherals use a stepped, separated range.
  function setFrom(raw: string) {
    const value = Number(String(raw).replace(/[^\d.-]/g, ''))
    if (!Number.isNaN(value)) price.from = clamp(value, price.min, price.to)
  }
  function setTo(raw: string) {
    const value = Number(String(raw).replace(/[^\d.-]/g, ''))
    if (!Number.isNaN(value)) price.to = clamp(value, price.from, price.max)
  }
  const trackStyle = computed(() => {
    const span = Math.max(1, price.max - price.min)
    const from = (((price.from - price.min) / span) * 100).toFixed(2)
    const to = (((price.to - price.min) / span) * 100).toFixed(2)
    return { background: `linear-gradient(to right, var(--hd-border) 0%, var(--hd-border) ${from}%, var(--hd-accent) ${from}%, var(--hd-accent) ${to}%, var(--hd-border) ${to}%, var(--hd-border) 100%)` }
  })
  return { priceDraft, syncDrafts, trackStyle, applyFromDraft, applyToDraft, onMinSliderInput, onMaxSliderInput, setFrom, setTo }
}
