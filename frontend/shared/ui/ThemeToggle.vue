<script setup>
import { ref, onMounted, onScopeDispose } from 'vue'
import { THEME_KEY, applyTheme, saveTheme } from '../themePreference.js'

const dark = ref(document.documentElement.dataset.theme === 'dark')
function sync() { dark.value = document.documentElement.dataset.theme === 'dark' }
function toggle() {
  const theme = applyTheme(document.documentElement, dark.value ? 'light' : 'dark')
  try { saveTheme(window.localStorage, theme) } catch { /* Keep the session usable if persistence is blocked. */ }
  window.dispatchEvent(new Event('hardora-theme-change'))
}
function storage(event) {
  if (event.key !== THEME_KEY && event.key !== null) return
  applyTheme(document.documentElement, event.newValue)
  sync()
}
onMounted(() => {
  window.addEventListener('storage', storage)
  window.addEventListener('hardora-theme-change', sync)
})
onScopeDispose(() => {
  window.removeEventListener('storage', storage)
  window.removeEventListener('hardora-theme-change', sync)
})
</script>

<template>
  <button type="button" class="theme-toggle" :aria-pressed="dark" :aria-label="dark ? 'Увімкнути світлу тему' : 'Увімкнути темну тему'" :title="dark ? 'Світла тема' : 'Темна тема'" @click="toggle">
    <svg v-if="!dark" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><path d="M20.5 13.1A8.7 8.7 0 0 1 10.9 3.5 8.7 8.7 0 1 0 20.5 13.1Z" /></svg>
    <svg v-else viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><circle cx="12" cy="12" r="4" /><path d="M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5m11 11L19 19M5 19l1.5-1.5m11-11L19 5" /></svg>
  </button>
</template>

<style scoped>
.theme-toggle { width: 42px; height: 42px; flex: 0 0 42px; display: inline-grid; place-items: center; border: 1px solid var(--hd-border); border-radius: 50%; background: var(--hd-surface); color: var(--hd-text); cursor: pointer; transition: background .2s, border-color .2s; }
.theme-toggle:hover { background: var(--hd-soft); border-color: var(--hd-muted); }
.theme-toggle svg { width: 20px; height: 20px; }
</style>
