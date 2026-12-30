import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { lockScrolling } from '../../../shared/ui/scrollLock.js'

export function useImageViewer(images) {
  const showBox = ref(false), curIndex = ref(0), playing = ref(false)
  let timer, release
  function stopSlide() { playing.value = false; clearInterval(timer); timer = undefined }
  function closeBox() { showBox.value = false; stopSlide() }
  function openAt(index = 0) {
    if (!images.value.length) return
    curIndex.value = Math.max(0, Math.min(index, images.value.length - 1))
    showBox.value = true
  }
  function prev() { if (images.value.length) curIndex.value = (curIndex.value - 1 + images.value.length) % images.value.length }
  function next() { if (images.value.length) curIndex.value = (curIndex.value + 1) % images.value.length }
  function toggleSlide() {
    if (playing.value) stopSlide()
    else if (images.value.length) { playing.value = true; timer = setInterval(next, 2500) }
  }
  function key(event) {
    if (!showBox.value) return
    if (event.key === 'Escape') closeBox()
    else if (event.key === 'ArrowRight') next()
    else if (event.key === 'ArrowLeft') prev()
  }
  watch(showBox, open => {
    if (open) release = lockScrolling(document.documentElement)
    else { release?.(); release = undefined }
  }, { flush: 'sync' })
  watch(() => images.value.length, length => {
    if (!length) closeBox()
    else curIndex.value = Math.min(curIndex.value, length - 1)
  })
  onMounted(() => document.addEventListener('keydown', key))
  onBeforeUnmount(() => { document.removeEventListener('keydown', key); stopSlide(); release?.() })
  return { showBox, curIndex, playing, openAt, closeBox, prev, next, toggleSlide }
}
