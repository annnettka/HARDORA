import { computed, onBeforeUnmount, ref } from 'vue'
import API from '../../api.js'
import { uploadEditorImages } from '../editorMedia'
import { createRequestGate } from '../../../shared/async/requestGate.js'
import { normalizeEditorImageUrl } from './editorImages.ts'
import type { EditorProduct } from '../../../shared/contracts/catalog.ts'

export function useProductImages(captureSession: () => { isCurrent: () => boolean }) {
  const mainImageUrl = ref(''), galleryUrls = ref<string[]>([])
  const mainRequests = createRequestGate()
  let disposed = false
  const previewMainImage = computed(() => mainImageUrl.value ? API.resolveImageUrl(mainImageUrl.value) : '')
  const previewGallery = computed(() => galleryUrls.value.map(API.resolveImageUrl).filter(Boolean))
  function reset() { mainRequests.cancel(); mainImageUrl.value = ''; galleryUrls.value = [] }
  function hydrate(product: EditorProduct) {
    mainImageUrl.value = normalizeEditorImageUrl(product.mainImage || product.MainImage || '')
    galleryUrls.value = (product.images || product.Images || []).map(normalizeEditorImageUrl)
  }
  async function onPickMainImage(event: Event) {
    const input = event.target as HTMLInputElement, file = input.files?.[0]
    if (!file) return
    const session = captureSession(), read = mainRequests.begin()
    try {
      const response = await API.uploadFileToDataUrl(file)
      if (!disposed && session.isCurrent() && read.isCurrent()) mainImageUrl.value = normalizeEditorImageUrl(response.url)
    } catch {
      if (!disposed && session.isCurrent() && read.isCurrent()) alert('Не вдалося завантажити головне фото')
    } finally { input.value = '' }
  }
  async function onPickGalleryImages(event: Event) {
    const input = event.target as HTMLInputElement, files = Array.from(input.files || [])
    if (!files.length) return
    const session = captureSession()
    try {
      const urls = await uploadEditorImages(files, normalizeEditorImageUrl)
      if (!disposed && session.isCurrent()) galleryUrls.value = [...galleryUrls.value, ...urls]
    } catch {
      if (!disposed && session.isCurrent()) alert('Не вдалося завантажити фото галереї')
    } finally { input.value = '' }
  }
  const removeGalleryAt = (index: number) => { galleryUrls.value = galleryUrls.value.filter((_, position) => position !== index) }
  onBeforeUnmount(() => { disposed = true; mainRequests.dispose() })
  return { mainImageUrl, galleryUrls, previewMainImage, previewGallery, reset, hydrate, onPickMainImage, onPickGalleryImages, removeGalleryAt }
}
