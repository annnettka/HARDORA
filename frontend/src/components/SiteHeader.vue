<script setup>
import { publicContact } from '@/config/publicContact.js'
import { ref, computed } from 'vue'
import ThemeToggle from '../../shared/ui/ThemeToggle.vue'
import { useRouter } from 'vue-router'
import { useCart } from '@/stores/cart'
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'

const router = useRouter()
const query = ref('')
function search() {
  const q = query.value.trim()
  if (q) router.push({ name: 'systems', query: { q } })
}
const categories = [
  { name: 'systems', label: 'Системні блоки', detail: 'Готові до вашого ритму', number: '01' },
  { name: 'parts', label: 'Комплектуючі', detail: 'Кожна деталь має значення', number: '02' },
  { name: 'peripherals', label: 'Периферія', detail: 'Завершіть свій простір', number: '03' },
]
const isMenuOpen = ref(false)
const cart = useCart()

function toggleMenu() {
  isMenuOpen.value = !isMenuOpen.value
}

function closeMenu() {
  isMenuOpen.value = false
}
const menuDialog = useDialogFocus(() => isMenuOpen.value, closeMenu)

const cartCount = computed(() => {
  const rawItems = cart?.items?.value ?? cart?.items ?? []
  if (!Array.isArray(rawItems)) return 0

  return rawItems.reduce((sum, item) => {
    const qty = Number(item?.qty ?? item?.quantity ?? 1)
    return sum + (Number.isFinite(qty) ? qty : 1)
  }, 0)
})
</script>

<template>
  <div class="site-header-wrap">
    <div class="top-bar">
      <div class="header-container topbar-row">
        <span class="tb-left"><span class="location-dot" aria-hidden="true"></span> Львів · онлайн по Україні</span>
        <span class="tb-center">Пн–Пт 09:00–19:00 · Сб 10:00–18:00</span>
        <div class="tb-right">
          <a :href="publicContact.telegramHref" class="tg-link" target="_blank" rel="noopener noreferrer">Telegram · демо</a>
          <a :href="publicContact.phoneHref" class="phone" aria-label="Зателефонувати">{{ publicContact.phone }}</a>
        </div>
      </div>
    </div>
    <header class="site-header">
      <div class="header-container header-row">
        <RouterLink to="/" class="logo" aria-label="HARDORA — головна">
          <svg class="brand-symbol" viewBox="0 0 32 32" fill="none" aria-hidden="true"><path d="M7 5v22M25 5v22M7 16h18" stroke="currentColor" stroke-width="3"/><path d="M19 5h6v6" stroke="var(--hd-accent)" stroke-width="3"/></svg>
          <span class="logo-text">HARDORA</span>
        </RouterLink>
        <form class="header-search" role="search" aria-label="Пошук системних блоків" @submit.prevent="search">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><circle cx="10.5" cy="10.5" r="6.5"/><path d="m16 16 4 4"/></svg>
          <input v-model="query" type="search" aria-label="Знайти системний блок" placeholder="Ваш наступний ПК починається тут" maxlength="200" />
          <button type="submit" aria-label="Шукати системні блоки">↗</button>
        </form>
        <div class="header-right">
          <ThemeToggle />
          <div class="header-icons">
            <RouterLink :to="{ name: 'account' }" aria-label="Порівняння" class="icon-link compare-link"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><path d="M5 20V10m7 10V4m7 16v-7" stroke-linecap="round"/></svg></RouterLink>
            <RouterLink :to="{ name: 'favorites' }" aria-label="Вподобання" class="icon-link"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><path d="m12 20-8-8a5 5 0 0 1 8-6 5 5 0 0 1 8 6Z" stroke-linejoin="round"/></svg></RouterLink>
            <RouterLink :to="{ name: 'cart' }" aria-label="Кошик" class="icon-link cart-link"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><path d="M3 4h2l2 12h12l2-9H6" stroke-linecap="round" stroke-linejoin="round"/><circle cx="9" cy="20" r="1"/><circle cx="18" cy="20" r="1"/></svg><span v-if="cartCount > 0" class="cart-badge">{{ cartCount > 99 ? '99+' : cartCount }}</span></RouterLink>
          </div>
          <button class="menu-toggle" type="button" :aria-expanded="isMenuOpen" aria-controls="category-menu" aria-label="Категорії" @click="toggleMenu"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" aria-hidden="true"><path d="M4 7h16M4 12h16M4 17h16"/></svg></button>
        </div>
      </div>
      <div class="navigation-strip">
        <nav class="header-container main-nav" aria-label="Головне меню">
          <RouterLink v-for="category in categories" :key="category.name" :to="{ name: category.name }">{{ category.label }}</RouterLink>
          <RouterLink :to="{ name: 'configurator' }" class="config-link">Конфігуратор <span aria-hidden="true">↗</span></RouterLink>
          <RouterLink :to="{ name: 'contacts' }" class="contact-link">Контакти</RouterLink>
          <span class="nav-note">Thoughtful technology.</span>
        </nav>
      </div>
      <Transition name="fade">
        <div v-if="isMenuOpen" class="mobile-nav-backdrop" @click.self="closeMenu">
          <nav id="category-menu" ref="menuDialog" class="mobile-nav" role="dialog" aria-modal="true" aria-label="Категорії" tabindex="-1">
            <div class="mobile-nav-head"><span>Ваш простір технологій</span><button type="button" class="mobile-close" aria-label="Закрити меню" @click="closeMenu">✕</button></div>
            <RouterLink v-for="category in categories" :key="category.name" :to="{ name: category.name }" @click="closeMenu"><span class="category-number">{{ category.number }}</span><span><strong>{{ category.label }}</strong><small>{{ category.detail }}</small></span><span aria-hidden="true">↗</span></RouterLink>
            <RouterLink :to="{ name: 'configurator' }" @click="closeMenu">Конфігуратор <span aria-hidden="true">↗</span></RouterLink>
            <RouterLink :to="{ name: 'contacts' }" @click="closeMenu">Контакти <span aria-hidden="true">↗</span></RouterLink>
            <RouterLink :to="{ name: 'account' }" @click="closeMenu">Порівняння <span aria-hidden="true">↗</span></RouterLink>
          </nav>
        </div>
      </Transition>
    </header>
  </div>
</template>

<style scoped>
.site-header-wrap { position: sticky; top: 0; z-index: 50; width: 100%; }
.header-container { width: min(100% - 64px, 1320px); margin-inline: auto; }
.top-bar { min-height: 34px; height: auto; padding: 0; background: var(--hd-soft); color: var(--hd-muted); font-size: 11px; border-bottom: 1px solid var(--hd-border); }
.topbar-row { display: flex; justify-content: space-between; align-items: center; gap: 20px; min-height: 34px; }
.tb-left, .tb-center, .tb-right { display: flex; align-items: center; gap: 16px; white-space: nowrap; color: var(--hd-muted); }
.location-dot { width: 5px; height: 5px; border-radius: 50%; background: var(--hd-accent); }
.tb-right a { color: var(--hd-muted); text-decoration: none; font-size: inherit; padding: 0; min-height: 0; border: 0; border-radius: 0; background: transparent; box-shadow: none; }
.site-header { display: block; height: auto; min-height: 0; background: var(--hd-glass); backdrop-filter: blur(16px); border-bottom: 1px solid var(--hd-border); }
.header-row { display: flex; align-items: center; gap: 52px; min-height: 88px; padding: 0; }
.logo { display: inline-flex; align-items: center; gap: 12px; text-decoration: none; color: var(--hd-text); flex-shrink: 0; }
.brand-symbol { width: 30px; height: 32px; }
.logo-text { font-size: 20px; letter-spacing: .16em; font-weight: 650; }
.header-search { display: flex; align-items: center; gap: 12px; max-width: 520px; flex: 1; background: var(--hd-soft); border: 1px solid transparent; border-radius: 100px; padding: 4px 8px 4px 18px; }
.header-search:focus-within { border-color: var(--hd-accent); }
.header-search > svg { width: 18px; height: 18px; color: var(--hd-muted); flex-shrink: 0; }
.header-search input { background: transparent; border: 0; color: var(--hd-text); min-width: 0; width: 100%; font-size: 12px; height: 36px; }
.header-search button { width: 34px; height: 34px; border: 0; border-radius: 50%; color: var(--hd-text); background: var(--hd-surface); cursor: pointer; }
.header-right, .header-icons { display: flex; align-items: center; gap: 10px; }
.header-right { margin-left: auto; }
.icon-link, .menu-toggle { width: 40px; height: 42px; display: grid; place-items: center; color: var(--hd-text); border-radius: 50%; background: transparent; border: 0; position: relative; text-decoration: none; }
.icon-link:hover, .menu-toggle:hover { background: var(--hd-soft); }
.icon-link svg, .menu-toggle svg { width: 22px; height: 22px; }
.cart-badge { position: absolute; top: 0; right: -3px; min-width: 17px; height: 17px; padding: 1px 4px; background: var(--hd-action); color: var(--hd-on-action); border-radius: 20px; font-size: 10px; text-align: center; }
.menu-toggle { display: none; cursor: pointer; }
.navigation-strip { border-top: 1px solid var(--hd-border); }
.main-nav { display: flex; align-items: center; gap: 34px; min-height: 48px; }
.main-nav a { position: relative; color: var(--hd-text); font-size: 12px; font-weight: 500; text-decoration: none; white-space: nowrap; padding-block: 15px; }
.main-nav a:hover, .main-nav a.router-link-active { color: var(--hd-accent); }
.main-nav a.router-link-active::after { content: ''; position: absolute; bottom: 0; left: 0; right: 0; height: 2px; background: var(--hd-accent); }
.config-link span { margin-left: 10px; color: var(--hd-accent); }
.nav-note { margin-left: auto; font-size: 10px; color: var(--hd-muted); letter-spacing: .05em; }
.mobile-nav-backdrop { position: fixed; inset: 0; height: 100dvh; background: var(--hd-overlay); z-index: 100; display: flex; justify-content: flex-end; }
.mobile-nav { width: min(420px, 100%); background: var(--hd-surface); color: var(--hd-text); padding: 24px; overflow: auto; box-shadow: var(--hd-shadow); }
.mobile-nav-head { display: flex; align-items: center; justify-content: space-between; padding-bottom: 24px; font-size: 12px; color: var(--hd-muted); }
.mobile-close { width: 40px; height: 40px; border: 1px solid var(--hd-border); border-radius: 50%; background: var(--hd-soft); color: var(--hd-text); cursor: pointer; }
.mobile-nav > a { display: flex; align-items: center; gap: 16px; color: var(--hd-text); text-decoration: none; padding: 22px 0; border-bottom: 1px solid var(--hd-border); font-size: 14px; }
.mobile-nav > a > span:last-child { margin-left: auto; }
.mobile-nav small { display: block; margin-top: 6px; color: var(--hd-muted); font-size: 11px; }
.category-number { color: var(--hd-accent); font-size: 10px; }
.fade-enter-active, .fade-leave-active { transition: opacity .18s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
@media (max-width: 1100px) {
  .header-row { gap: 24px; }
  .tb-center, .nav-note { display: none; }
  .main-nav { gap: 28px; }
}
@media (max-width: 800px) {
  .header-container { width: calc(100% - 36px); }
  .topbar-row { min-height: 30px; }
  .tb-right .tg-link { display: none; }
  .tb-left, .tb-right { font-size: 10px; }
  .header-row { min-height: 76px; flex-wrap: wrap; gap: 14px; padding-block: 14px; }
  .logo { gap: 8px; }
  .logo-text { font-size: 16px; }
  .brand-symbol { width: 24px; height: 26px; }
  .header-search { order: 3; flex-basis: 100%; max-width: none; }
  .header-right, .header-icons { gap: 2px; }
  .icon-link, .menu-toggle { width: 34px; }
  .compare-link { display: none; }
  .menu-toggle { display: grid; }
  .navigation-strip { display: none; }
}
@media (max-width: 360px) {
  .header-container { width: calc(100% - 24px); }
  .logo-text { font-size: 14px; letter-spacing: .1em; }
  .header-row { gap: 8px; }
  .icon-link, .menu-toggle { width: 30px; }
}
</style>
