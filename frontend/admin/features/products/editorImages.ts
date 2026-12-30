export function normalizeEditorImages(main: string, images: string[]) {
  const first = (main || '').trim()
  const list = [...new Set([first, ...(Array.isArray(images) ? images : [])].map(value => (value || '').trim()).filter(Boolean))]
  return { main: first || list[0] || '', list }
}

export function normalizeEditorImageUrl(value: string) {
  const source = String(value || '').trim()
  return !source || /^(https?:|data:|blob:)/i.test(source) ? source : source.startsWith('/') ? source : `/${source}`
}
