import { uploadEditorImages } from '../editorMedia'
import { normalizeEditorImages } from './editorImages.ts'
import type { createSystemProductForm } from './systemProductForm.ts'

export function useSystemProductImages(form: ReturnType<typeof createSystemProductForm>, capture: () => { isCurrent: () => boolean }) {
  function ensureImagesIntegrity() {
    const normalized = normalizeEditorImages(form.mainImage, form.images)
    form.mainImage = normalized.main
    form.images = normalized.list
  }
  async function onPickImages(event: Event) {
    const input = event.target as HTMLInputElement, files = Array.from(input.files || [])
    if (!files.length) return
    const session = capture()
    try {
      const uploaded = await uploadEditorImages(files, value => value, () => {
        if (session.isCurrent()) console.warn('An editor image upload failed.')
      })
      if (!session.isCurrent()) return
      form.images.push(...uploaded)
      if (!form.mainImage && uploaded.length) form.mainImage = uploaded[0]
      ensureImagesIntegrity()
    } finally { input.value = '' }
  }
  function setMain(url: string) { form.mainImage = (url || '').trim(); ensureImagesIntegrity() }
  function removeImage(url: string) {
    form.images = form.images.filter(image => image !== url)
    if (form.mainImage === url) form.mainImage = form.images[0] || ''
    ensureImagesIntegrity()
  }
  return { ensureImagesIntegrity, onPickImages, setMain, removeImage }
}
