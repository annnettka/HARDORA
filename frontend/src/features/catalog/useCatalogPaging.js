import { computed, ref, watch } from 'vue'
import { useCatalogSearch } from './useCatalogSearch.js'
import { stableCatalogKey } from './catalogQuery.js'

// Families own their criteria and card presentation; paging never changes the criteria identity.
export function useCatalogPaging(criteria, mapProduct, { pageSize = 24, errorMessage, onResult } = {}) {
  const items = ref([]), total = ref(0), page = ref(1), pages = ref(1)
  const sort = ref('recommended'), loading = ref(false), error = ref('')
  const search = useCatalogSearch(loading, error)
  const query = computed(() => ({ ...criteria(), sort: sort.value || 'recommended' }))
  function fetchPage({ append = false } = {}) {
    const requestedPage = page.value
    return search({ ...query.value, page: requestedPage, pageSize }, result => {
      const mapped = (result?.items ?? []).map(mapProduct)
      items.value = append ? [...items.value, ...mapped] : mapped
      total.value = Number(result?.total ?? mapped.length)
      pages.value = Math.max(1, Number(result?.pages ?? 1))
      page.value = Number(result?.page ?? requestedPage)
      onResult?.()
    }, failure => {
      error.value = errorMessage?.(failure) || failure?.message || 'Не вдалося завантажити товари.'
      if (append) page.value = Math.max(1, requestedPage - 1)
      else { items.value = []; total.value = 0; pages.value = 1 }
    })
  }
  function loadFirstPage() { page.value = 1; return fetchPage() }
  const canShowMore = computed(() => page.value < pages.value)
  function loadMore() {
    if (!canShowMore.value || loading.value) return
    page.value++
    return fetchPage({ append: true })
  }
  function goTo(number) {
    if (number === page.value || number < 1 || number > pages.value || loading.value) return
    page.value = number
    return fetchPage()
  }
  watch(() => stableCatalogKey(query.value), loadFirstPage, { immediate: true })
  return { items, total, page, pages, sort, loading, error, fetchPage, loadFirstPage, canShowMore, loadMore, goTo }
}
