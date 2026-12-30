<script setup lang="ts">
import PublicationNotice from '../shared/ui/PublicationNotice.vue'
import { ref, computed, onMounted } from 'vue'
import { useAdminCatalog } from './features/useAdminCatalog'
import { useAdminSession } from './features/useAdminSession'

import Sidebar from './components/Sidebar.vue'
import ThemeToggle from '../shared/ui/ThemeToggle.vue'
import ProductsTable from './components/ProductsTable.vue'
import EditorDrawer from './components/EditorDrawer.vue'
import OrdersTable from './components/OrdersTable.vue'
import OrderDrawer from './components/OrderDrawer.vue'
import PeripheralsDrawer from './components/PeripheralsDrawer.vue'
import PartsDrawer from './components/PartsDrawer.vue'
import ExcelDrawer from './components/ExcelDrawer.vue'

const { isAuthChecked, isAuthed, authError, authenticating, loginForm, login, checkAuth, logout } =
  useAdminSession(onSearch, resetSignedOut)

type Id = string | number
const selectedProductType = ref<'pc' | 'part' | 'peripheral' | ''>('')

const currentTab = ref<string>('all')
const showExcel = ref(false)

const q = ref('')
const selectedId = ref<Id | null>(null)

const oQuery = ref('')
const oStatus = ref('')
const selectedOrderId = ref<Id | null>(null)

const showPeripheralsDrawer = ref(false)
const showPartsDrawer = ref(false)

const categoryForTab = computed(() => {
  const map: Record<string, string> = {
    all: '',
    pc_all: 'Всі ПК',
    pc_game: 'Ігрові ПК',
    pc_office: 'Офісні ПК',
    pc_net: 'Неттопи',
    pc_mono: 'Моноблоки',
    gpus: 'Відеокарти',
    cpus: 'Процесори',
    mobos: 'Материнські плати',
    ram: "Оперативна пам'ять",
    ssd: 'SSD накопичувачі',
    hdd: 'Жорсткі диски',
    psu: 'Блоки живлення',
    cases: 'Корпуси',
    coolers: 'Кулери',
    fans: 'Вентилятори',
    monitors: 'Монітори',
    peripherals: 'Вся периферія',
    mice: 'Миші',
    keyboards: 'Клавіатури',
    kits: 'Комплекти',
    headsets: 'Гарнітури',
    speakers: 'Акустика',
    webcams: 'Веб-камери',
    network: 'Мережеве обладнання',
    power_filters: 'Фільтри живлення',
    adapters_cables: 'Перехідники та кабелі',
    misc: 'Різне'
  }
  return map[currentTab.value] || ''
})

const productTypeForTab = computed(() => {
  const pcTabs = ['pc_all', 'pc_game', 'pc_office', 'pc_net', 'pc_mono']
  const partTabs = ['gpus', 'cpus', 'mobos', 'ram', 'ssd', 'hdd', 'psu', 'cases', 'coolers', 'fans']
  const peripheralTabs = [
    'monitors',
    'peripherals',
    'mice',
    'keyboards',
    'kits',
    'headsets',
    'speakers',
    'webcams',
    'network',
    'power_filters',
    'adapters_cables',
    'misc'
  ]

  if (pcTabs.includes(currentTab.value)) return 'pc'
  if (partTabs.includes(currentTab.value)) return 'part'
  if (peripheralTabs.includes(currentTab.value)) return 'peripheral'

  return ''
})

const isOrders = computed(() => currentTab.value.startsWith('orders'))

const orderStatusForTab = computed(() => {
  const map: Record<string, string> = {
    orders: '',
    orders_all: '',
    orders_new: 'new',
    orders_processing: 'processing',
    orders_shipped: 'shipped',
    orders_done: 'done',
    orders_cancelled: 'cancelled'
  }
  return map[currentTab.value] ?? ''
})

const { meta, items, orders, orderStats, page, pages, loading, loadError, load, clearWorkspace } = useAdminCatalog(
  () => q.value, () => categoryForTab.value, () => productTypeForTab.value,
  () => oQuery.value, () => oStatus.value)

function resetSignedOut() {
  clearWorkspace()
  selectedId.value = null
  selectedOrderId.value = null
  selectedProductType.value = ''
  showPartsDrawer.value = false
  showPeripheralsDrawer.value = false
  showExcel.value = false
  q.value = ''; oQuery.value = ''; oStatus.value = ''
  currentTab.value = 'all'
}

onMounted(async () => {
  await checkAuth()
  if (isAuthed.value) await onSearch()
})

async function onSearch() {
  await load(isOrders.value, 1)
}

async function onChangeTab(tab: string) {
  currentTab.value = tab
  selectedId.value = null
  selectedProductType.value = ''
  selectedOrderId.value = null
  showPeripheralsDrawer.value = false
  showPartsDrawer.value = false
  showExcel.value = false

  if (tab.startsWith('orders')) {
    oStatus.value = orderStatusForTab.value
  }

  await onSearch()
}

function onOpen(id: Id) {
  if (isOrders.value) {
    selectedOrderId.value = id
    return
  }

  const found = (items.value || []).find(
    x => String(x.id ?? x.Id) === String(id)
  )

  selectedId.value = id
  selectedProductType.value = String(
    found?.productType || found?.ProductType || ''
  ).toLowerCase() as 'pc' | 'part' | 'peripheral' | ''
}

async function onSaved() {
  selectedId.value = null
  selectedProductType.value = ''
  selectedOrderId.value = null
  showPeripheralsDrawer.value = false
  showPartsDrawer.value = false

  await load(isOrders.value, page.value)
}

async function onExcelImported() {
  showExcel.value = false
  await onSearch()
}

function onNew() {
  selectedId.value = 'new'
  selectedProductType.value = 'pc'
}

function onNewPeripheral() {
  showPeripheralsDrawer.value = true
}

function onNewPart() {
  showPartsDrawer.value = true
}
</script>

<template>
  <PublicationNotice />

  <div v-if="!isAuthChecked" class="auth-shell">
  <div class="auth-card">
    <h1>Перевірка доступу…</h1>
  </div>
</div>

<div v-else-if="!isAuthed" class="auth-shell">
  <form class="auth-card" @submit.prevent="login">
    <div class="auth-identity"><div class="auth-brand">HARDORA <span>Workspace</span></div><ThemeToggle /></div>
    <h1>Вхід в адмінку</h1>

    <input
      v-model="loginForm.username"
      type="text"
      placeholder="Логін"
      aria-label="Логін"
      autocomplete="username"
    />

    <input
      v-model="loginForm.password"
      type="password"
      placeholder="Пароль"
      aria-label="Пароль"
      autocomplete="current-password"
    />

    <div v-if="authError" class="auth-error" role="alert">{{ authError }}</div>

    <button type="submit" class="btn" :disabled="authenticating">Увійти</button>

    
  </form>
</div>

<div v-else class="app">
    <aside class="sidebar">
      <Sidebar
        :current="currentTab"
        :order-stats="orderStats"
        @change="onChangeTab"
        @logout="logout"
      />
    </aside>

    <main class="main">
      <div class="toolbar">
        <div class="search" v-if="!isOrders">
          <input
            v-model="q"
            placeholder="Пошук по назві…"
            @keyup.enter="onSearch"
          />
        </div>

        <div class="search" v-else>
          <input
            v-model="oQuery"
            placeholder="Пошук за ПІБ / телефоном…"
            @keyup.enter="onSearch"
          />

          <select v-model="oStatus" @change="onSearch">
            <option value="">Всі статуси</option>
            <option value="new">Новий</option>
            <option value="processing">В обробці</option>
            <option value="shipped">Доставляється</option>
            <option value="done">Успішні</option>
            <option value="cancelled">Неуспішні</option>
          </select>
        </div>

        <div class="actions">
          <button class="btn ghost" @click="onSearch">Фільтр</button>

          <button class="btn ghost" v-if="!isOrders" @click="showExcel = true">
            Excel
          </button>

          <button class="btn" v-if="!isOrders" @click="onNew">
            Додати ПК
          </button>

          <button class="btn" v-if="!isOrders" @click="onNewPeripheral">
            Додати периферію
          </button>

          <button class="btn" v-if="!isOrders" @click="onNewPart">
            Додати комплектуючі
          </button>
        </div>
      </div>

      <ProductsTable
        v-if="!isOrders"
        :items="items"
        @open="onOpen"
        @deleted="onSearch"
      />

      <OrdersTable
        v-else
        :items="orders"
        @open="onOpen"
      />
      <p v-if="loadError" role="alert">{{ loadError }}</p>
      <nav v-if="pages > 1" class="page-controls" aria-label="Сторінки">
        <button class="btn ghost" :disabled="loading || page <= 1" @click="load(isOrders, page - 1)">Назад</button>
        <span>{{ page }} / {{ pages }}</span>
        <button class="btn ghost" :disabled="loading || page >= pages" @click="load(isOrders, page + 1)">Далі</button>
      </nav>
    </main>

    <OrderDrawer
      v-if="selectedOrderId !== null && isOrders"
      :id="selectedOrderId!"
      @close="selectedOrderId = null"
      @saved="onSaved"
    />

    <EditorDrawer
      v-if="selectedId !== null && !isOrders && selectedProductType === 'pc'"
      :id="String(selectedId)"
      :meta="meta"
      @close="selectedId = null; selectedProductType = ''"
      @saved="onSaved"
    />

    <PartsDrawer
      v-if="selectedId !== null && !isOrders && selectedProductType === 'part'"
      :id="selectedId!"
      :meta="meta"
      @close="selectedId = null; selectedProductType = ''"
      @saved="onSaved"
    />

    <PeripheralsDrawer
      v-if="selectedId !== null && !isOrders && selectedProductType === 'peripheral'"
      :id="selectedId!"
      :meta="meta"
      @close="selectedId = null; selectedProductType = ''"
      @saved="onSaved"
    />

    <PeripheralsDrawer
      v-if="showPeripheralsDrawer && !isOrders"
      :meta="meta"
      @close="showPeripheralsDrawer = false"
      @saved="onSaved"
    />

    <PartsDrawer
      v-if="showPartsDrawer && !isOrders"
      :meta="meta"
      @close="showPartsDrawer = false"
      @saved="onSaved"
    />

    <ExcelDrawer
      v-if="showExcel && !isOrders"
      @close="showExcel = false"
      @imported="onExcelImported"
    />
  </div>
</template>

<style scoped>
.page-controls {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 12px;
}
.app {
  display: grid;
  grid-template-columns: 320px minmax(0, 1fr);
  min-height: 100vh;
  background: var(--hd-surface);
  font-family: var(--hd-font);
}

.sidebar {
  background: var(--hd-surface);
  border-right: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  overflow-y: auto;
  overflow-x: hidden;
  min-height: 100vh;
  padding: 12px 10px;
}

.main {
  padding: 16px 18px;
  background: var(--hd-surface);
  min-height: 100vh;
  font-family: var(--hd-font);
}

.sidebar::-webkit-scrollbar,
.main::-webkit-scrollbar,
.main *::-webkit-scrollbar {
  width: 10px;
  height: 10px;
}

.sidebar::-webkit-scrollbar-thumb,
.main::-webkit-scrollbar-thumb,
.main *::-webkit-scrollbar-thumb {
  background: var(--hd-soft);
  border-radius: 8px;
  border: 2px solid var(--hd-border);
}

.sidebar::-webkit-scrollbar-track,
.main::-webkit-scrollbar-track,
.main *::-webkit-scrollbar-track {
  background: var(--hd-surface);
}

.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 14px;
  gap: 14px;
  background: var(--hd-surface);
  font-family: var(--hd-font);
}

.search {
  display: flex;
  gap: 10px;
  align-items: center;
  flex: 1;
  min-width: 0;
}

.search input,
.search select {
  background: var(--hd-surface);
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 12px;
  padding: 11px 14px;
  font-family: var(--hd-font);
  font-size: 14px;
  font-weight:600;
  transition: border-color 0.18s ease, background 0.18s ease;
}

.search input {
  flex: 1;
  min-width: 0;
}

.search select {
  min-width: 190px;
}

.search input::placeholder {
  color: var(--hd-muted);
  font-weight:600;
}

.search input:focus,
.search select:focus {
  outline: none;
  border-color: rgba(var(--hd-accent-rgb), 0.4);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.actions {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.btn {
  background: var(--hd-accent);
  color: var(--hd-on-action);
  border: none;
  border-radius: 12px;
  padding: 10px 14px;
  cursor: pointer;
  font-family: var(--hd-font);
  font-size: 14px;
  font-weight:650;
  transition: transform 0.18s ease, opacity 0.18s ease, border-color 0.18s ease;
}

.btn:hover {
  transform: translateY(-1px);
}

.btn.ghost {
  background: var(--hd-surface);
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.btn.ghost:hover {
  border-color: rgba(var(--hd-accent-rgb), 0.35);
}

@media (max-width: 980px) {
  .app {
    grid-template-columns: 1fr;
  }

  .sidebar {
    min-height: auto;
    border-right: none;
    border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  }

  .toolbar {
    flex-direction: column;
    align-items: stretch;
  }

  .actions {
    width: 100%;
  }
}

.auth-shell {
  min-height: 100vh;
  display: grid;
  place-items: center;
  background: var(--hd-surface);
  padding: 20px;
}

.auth-card {
  width: 100%;
  max-width: 420px;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 18px;
  padding: 24px;
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.auth-card h1 {
  margin: 0 0 4px;
  color: var(--hd-text);
  font-size: 24px;
  font-weight:650;
}

.auth-card input {
  height: 46px;
  border-radius: 12px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: var(--hd-surface);
  color: var(--hd-text);
  padding: 0 14px;
  font-size: 14px;
  font-weight:600;
}

.auth-card input:focus {
  outline: none;
  border-color: rgba(var(--hd-accent-rgb), 0.45);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}

.auth-error {
  color: var(--hd-danger);
  font-size: 14px;
  font-weight:600;
}
</style>
