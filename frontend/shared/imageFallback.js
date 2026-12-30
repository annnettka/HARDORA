// A failed image remains a presentation concern; never rewrite stored product media.
export function attachImageFallback(root, baseUrl = '/') {
  const path = String(baseUrl).replace(/\/?$/, '/') + 'icons/hardora-placeholder.svg'
  const onError = event => {
    const image = event.target
    if (image?.tagName !== 'IMG') return
    const fallback = new URL(path, image.ownerDocument.baseURI).href
    if (image.src === fallback) return
    image.removeAttribute('srcset')
    image.src = fallback
    image.dataset.mediaFallback = 'unavailable'
    image.setAttribute('aria-description', 'Зображення недоступне')
  }
  root.addEventListener('error', onError, true)
  return () => root.removeEventListener('error', onError, true)
}
