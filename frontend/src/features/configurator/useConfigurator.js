import { ref, reactive, computed, onMounted, onScopeDispose } from 'vue'
import { useBuildSelection } from './useBuildSelection.js'
import { useConfiguratorCatalog } from './useConfiguratorCatalog.js'
import { pickerItems } from './pickerItems.js'

export function useConfigurator(groups, cart, router, toast) {
  const build = useBuildSelection(groups, () => toast.info('Материнську плату скинуто', 'Оберіть нову плату під інший socket.'))
  const data = useConfiguratorCatalog(groups)
  const localFilters = reactive({})
  const activeGroupKey = ref(''), pickerSearch = ref(''), checkoutBusy = ref(false)
  let active = true
  onScopeDispose(() => { active = false })
  const activeGroup = computed(() => groups.find(group => group.key === activeGroupKey.value) || null)
  const filteredActiveItems = computed(() => activeGroup.value
    ? pickerItems(data.catalog[activeGroupKey.value] || [], activeGroupKey.value, localFilters[activeGroupKey.value], build.selected.cpu?.socket, pickerSearch.value) : [])
  function closePicker() {
    data.cancelGroup(activeGroupKey.value)
    activeGroupKey.value = ''
    pickerSearch.value = ''
  }
  function openPicker(slot) {
    if (activeGroupKey.value !== slot) data.cancelGroup(activeGroupKey.value)
    activeGroupKey.value = slot
    pickerSearch.value = ''
    void data.ensureGroup(slot)
  }
  function chooseActive(item) {
    if (!activeGroup.value) return
    build.select(activeGroupKey.value, item)
    closePicker()
  }
  onMounted(async () => {
    const saved = await data.restoreProducts(build.savedIds)
    if (active && saved) build.restore(saved)
  })
  async function checkout() {
    if (!build.canCheckout.value || checkoutBusy.value) return
    checkoutBusy.value = true
    try {
      if (!await cart.addConfiguration(build.products())) throw Error('Cart rejected the selected parts')
      if (!active) return
      toast.success('Збірку додано у кошик', 'Можете перейти до оформлення замовлення.')
      router.push('/checkout')
    } catch {
      if (active) toast.error('Не вдалося додати збірку у кошик', 'Спробуйте ще раз.')
    } finally { if (active) checkoutBusy.value = false }
  }
  return {
    ...build, ...data, localFilters, activeGroup, pickerSearch, checkoutBusy, checkout,
    resetAll: build.reset, closePicker, openPicker, chooseActive, filteredActiveItems,
    toggleFilter: (slot, value) => { localFilters[slot] = value }
  }
}
