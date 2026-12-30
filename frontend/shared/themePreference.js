export const THEME_KEY = 'hardora:theme'
export const validTheme = value => value === 'dark' || value === 'light'

export function readTheme(storage) {
  try { const value = storage.getItem(THEME_KEY); return validTheme(value) ? value : 'light' } catch { return 'light' }
}

export function applyTheme(root, theme) {
  const value = validTheme(theme) ? theme : 'light'
  root.dataset.theme = value
  root.style.colorScheme = value
  return value
}

export function saveTheme(storage, theme) {
  if (!validTheme(theme)) return false
  try { storage.setItem(THEME_KEY, theme); return true } catch { return false }
}
