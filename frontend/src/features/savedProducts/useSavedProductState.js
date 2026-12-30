import { computed, onBeforeUnmount, onMounted, readonly, ref } from 'vue'
import { COMPARE_KEY, FAVORITES_KEY, readCompare, readFavorites } from './storage.js'

// Shared tab state with reference-counted subscriptions, rather than listeners on every card.
const favorites = ref([]), comparison = ref([])
let consumers = 0
function refreshSaved() { favorites.value = readFavorites(); comparison.value = readCompare() }
function storageChanged(event) { if (event.key == null || event.key === FAVORITES_KEY || event.key === COMPARE_KEY) refreshSaved() }
const favoriteIds = computed(() => new Set(favorites.value.map(product => String(product.id))))
const compareIds = computed(() => new Set(comparison.value.map(product => String(product.id))))

export function useSavedProductState() {
  let subscribed = false
  onMounted(() => {
    if (consumers++ === 0) {
      window.addEventListener('storage', storageChanged)
      window.addEventListener('favorites-changed', refreshSaved)
      window.addEventListener('compare-changed', refreshSaved)
      refreshSaved()
    }
    subscribed = true
  })
  onBeforeUnmount(() => {
    if (!subscribed || --consumers !== 0) return
    window.removeEventListener('storage', storageChanged)
    window.removeEventListener('favorites-changed', refreshSaved)
    window.removeEventListener('compare-changed', refreshSaved)
  })
  return { favorites: readonly(favorites), comparison: readonly(comparison), favoriteIds, compareIds, refreshSaved }
}
