import { ref, watch, onBeforeUnmount, nextTick } from 'vue'
import API from '@/api.js'
import { clearProductSeo, updateProductSeo } from './productSeo.js'

function normalizeImages(p) {
  const rawMain = p?.mainImage ?? p?.MainImage ?? ''
  const rawList = Array.isArray(p?.images) ? p.images
    : Array.isArray(p?.Images) ? p.Images
      : []

  const seen = new Set()
  const list = []

  const main = API.resolveImageUrl(rawMain)
  if (main) {
    seen.add(main)
    list.push(main)
  }

  for (const x of rawList) {
    const v = API.resolveImageUrl(x)
    if (!v || seen.has(v)) continue
    seen.add(v)
    list.push(v)
  }

  const fallback = API.resolveImageUrl('/icons/hardora-placeholder.svg')
  return { main: main || list[0] || fallback, list: list.length ? list : [fallback] }
}

export function useProductDetails(getId) {
  const product = ref(null)
  const status = ref('loading')
  const revision = ref(0)

  watch([getId, revision], async ([id], _previous, onCleanup) => {
    const request = new AbortController()
    onCleanup(() => request.abort())
    product.value = null
    status.value = 'loading'
    clearProductSeo()
    window.scrollTo({ top: 0, left: 0, behavior: 'auto' })
    try {
      const data = await API.get(id, { signal: request.signal })
      if (request.signal.aborted) return
      const { main, list } = normalizeImages(data)
      product.value = { ...data, images: list, mainImage: main || list[0] || '' }
      status.value = 'ready'
      updateProductSeo(product.value, id)
      await nextTick()
      if (!request.signal.aborted) window.scrollTo(0, 0)
    } catch (error) {
      if (!request.signal.aborted) status.value = error.status === 404 ? 'missing' : 'error'
    }
  }, { immediate: true })

  onBeforeUnmount(clearProductSeo)
  return { product, status, retry: () => { revision.value++ } }
}
