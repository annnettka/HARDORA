import { applyTheme, readTheme } from './themePreference.js'

// Run from both HTML heads, before the SPA mounts. Storage may be denied by the browser.
let saved = 'light'
try { saved = readTheme(window.localStorage) } catch { /* Private/embedded contexts can reject the property access. */ }
applyTheme(document.documentElement, saved)
