<template>
  <div class="peripherals-layout">
    <aside ref="filterDialog" :role="filtersOpen ? 'dialog' : undefined" :aria-modal="filtersOpen ? true : undefined" tabindex="-1"
      id="peripherals-filters"
      aria-label="Фільтри"
      :class="['filters-panel', { 'is-open': filtersOpen }]"
    >
      <div class="filters-head">
        <h2>Фільтри</h2>

        <div class="filters-actions">
          <button class="btn ghost" @click="onReset">Скинути</button>
          <button class="btn primary" @click="onApply">Застосувати</button>
          <button class="btn close-btn" aria-label="Закрити фільтри" type="button" @click="closeFilters">✕</button>
        </div>
      </div>

      <div class="categories-block">
        <div class="block-title">{{ currentCategoryTitle }}</div>

        <div class="categories-list">
          <button
            v-for="c in categories"
            :key="c.id"
            class="category-btn"
            :class="{ 'is-active': selectedCategory === c.id }"
            @click="selectCategory(c.id)"
          >
            {{ c.name }}
          </button>
        </div>
      </div>

      <section class="filter-block">
        <div class="block-title">Пошук</div>
        <input
          class="search-input"
          type="text"
          v-model="search"
          placeholder="Наприклад: MSI, 27, IPS..."
        />
      </section>

      <section class="filter-block" v-if="price">
  <div class="block-title">Ціна, грн</div>

  <div class="price-inputs">
    <div class="price-field">
      <input
        type="text"
        inputmode="numeric"
        placeholder="Від"
        v-model="priceDraft.from"
        @blur="applyFromDraft"
        @keydown.enter.prevent="applyFromDraft"
      />
    </div>

    <div class="price-separator">—</div>

    <div class="price-field">
      <input
        type="text"
        inputmode="numeric"
        placeholder="До"
        v-model="priceDraft.to"
        @blur="applyToDraft"
        @keydown.enter.prevent="applyToDraft"
      />
    </div>
  </div>

  <div class="range-slider">
    <div class="slider-track" :style="trackStyle"></div>

    <input
      type="range"
      :min="price.min"
      :max="price.max"
      :step="PRICE_STEP"
      :value="price.from"
      class="slider min"
      @input="onMinSliderInput(($event.target as HTMLInputElement).value)"
    />

    <input
      type="range"
      :min="price.min"
      :max="price.max"
      :step="PRICE_STEP"
      :value="price.to"
      class="slider max"
      @input="onMaxSliderInput(($event.target as HTMLInputElement).value)"
    />
  </div>

  <div class="range-labels">
    <span>{{ price.min }}</span>
    <span>{{ price.max }}</span>
  </div>
</section>

      <section
        v-for="sec in currentSections"
        :key="sec.key"
        class="filter-block"
      >
        <div class="block-title">{{ sec.title }}</div>

        <label
          v-for="opt in visibleOptions(sec)"
          :key="`${sec.key}-${opt.value}`"
          class="check"
        >
          <input
            type="checkbox"
            :checked="isPicked(sec.key, opt.value)"
            @change="toggleOption(sec.key, opt.value)"
          />
          <span>{{ opt.label }}</span>
        </label>

        <button
          v-if="isExpandable(sec)"
          class="link-btn show-more"
          type="button"
          @click="showMore(sec.key)"
        >
          Показати ще {{ remainingCount(sec) }}
        </button>

        <button
          v-if="isCollapsible(sec)"
          class="link-btn show-less"
          type="button"
          @click="showLess(sec.key)"
        >
          Згорнути
        </button>
      </section>
    </aside>

    <div
      v-if="filtersOpen"
      class="filters-backdrop"
      @click="closeFilters"
    ></div>

    <section class="peripherals-content">
      <nav class="catalog-breadcrumb" aria-label="Навігаційний шлях"><RouterLink to="/">Головна</RouterLink><span aria-hidden="true">/</span><span aria-current="page">Периферія</span></nav>
      <div class="content-head">
        <div>
          <h1 class="page-title">Периферія — {{ currentCategoryTitle }}</h1>
        </div>

        <button
  type="button"
  class="btn filter-toggle"
  @click="toggleFilters"
>
  <span class="filter-icon" aria-hidden="true">
    <img src="/icons/ui/sliders.svg" alt="" class="filter-icon-img" />
  </span>
  <span>Фільтри</span>
</button>
      </div>

      <div class="search-wrap">
        <SearchBar v-model="search" :debounce="250" />
      </div>

      <PeripheralsGrid
        :category-id="selectedCategory"
        :category-title="currentCategoryTitle"
        :price="applied.price"
        :filters="applied.filters"
        :search="applied.search"
        product-type="peripheral"
      />
    </section>
  </div>

  <SiteFooter />
</template>

<script setup lang="ts">
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFilterPanel, useFilterOptionPaging, useFilterSelection, usePriceRange } from '@/features/catalog/useCatalogFilters'
import { reactive, ref, computed, onMounted, watch } from 'vue'
import SiteFooter from '@/components/SiteFooter.vue'
import SearchBar from '@/components/SearchBar.vue'
import PeripheralsGrid from '@/components/peripherals/PeripheralsGrid.vue'

const { filtersOpen, toggleFilters, closeFilters } = useFilterPanel()
const PRICE_GAP = 1000
const PRICE_STEP = 100

const categories = [
  { id: 'monitors', name: 'Монітори' },
  { id: 'mice', name: 'Миші' },
  { id: 'keyboards', name: 'Клавіатури' },
  { id: 'headsets', name: 'Гарнітури' },
  { id: 'speakers', name: 'Акустика' },
  { id: 'webcams', name: 'Веб-камери' },
  { id: 'network', name: 'Мережеве обладнання' },
  { id: 'powerFilters', name: 'Фільтри живлення' },
  { id: 'cables', name: 'Перехідники та кабелі' },
  { id: 'misc', name: 'Різне' },
]

const selectedCategory = ref<string>('monitors')

const currentCategoryTitle = computed(
  () => categories.find(c => c.id === selectedCategory.value)?.name || 'Категорія'
)

function t(list: string[]) {
  return list.map(v => ({ value: v, label: v }))
}

const SCHEMAS: Record<string, any> = {
  monitors: {
    price: { min: 0, max: 70000, from: 0, to: 70000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо', 'Акція місяця']) },

      { key: 'brand', title: 'Виробник', options: t(['Philips', 'Terra', 'Acer', 'AOC', 'Asus', 'LG', 'Samsung', 'MSI', 'Dell']) },
      { key: 'diagonal', title: 'Діагональ', options: t(['21.5"', '23.6"', '23.8"', '24"', '24.1"', '24.5"', '26.5"', '27"', '31.5"', '32"', '34"', '34.1"', '40"', '48.7"']) },
      { key: 'resolution', title: 'Розділення', options: t(['5120х2880', '1920x1080', '1920х1200', '2560х1080', '2560x1440', '2560х1440', '3440х1440', '3840х2160', '5120х1440']) },
      { key: 'panelType', title: 'Тип матриці', options: t(['MVA', 'OLED', 'QD-OLED', 'IPS', 'VA']) },
      { key: 'refreshRate', title: 'Максимальна частота оновлення', options: t(['60 Гц', '75 Гц', '100 Гц', '120 Гц', '144 Гц', '146 Гц', '155 Гц', '160 Гц', '165 Гц', '170 Гц', '175 Гц', '180 Гц', '200 Гц', '240 Гц', '250 Гц', '260 Гц', '270 Гц', '280 Гц', '300 Гц', '320 Гц', '360 Гц', '380 Гц', '480 Гц']) },
      { key: 'curved', title: 'Вигнутий екран', options: t(['Є', 'Нема']) },
      { key: 'speakers', title: 'Вбудована аудіосистема', options: t(['Є', 'Нема']) },
      { key: 'pivot', title: 'Поворотний екран (Pivot)', options: t(['Є', 'Нема']) },
      { key: 'heightAdjust', title: 'Регулювання по висоті', options: t(['Є', 'Нема']) },
      { key: 'vesaMount', title: 'Кріплення на стіну', options: t(['Нема', '75x75 мм', '100х100 мм']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'чорний', 'білий з чорним', 'сірий з чорним', 'сріблястий', 'сріблястий з чорним', 'чорний з сірим']) },
      { key: 'responseTime', title: 'Час відгуку', options: t(['0.03 мс', '0.3 мс', '0.5 мс', '1 мс', '2 мс', '4 мс', '5 мс', '8 мс']) },
    ],
  },

  mice: {
    price: { min: 0, max: 15000, from: 0, to: 15000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо', 'Акція місяця']) },

      { key: 'brand', title: 'Виробник', options: t(['A4Tech', 'Asus', 'Aula', 'Bloody', 'Cherry', 'Gembird', 'Gigabyte', 'Rapoo', 'REAL-EL', 'TERRA', 'Cougar', 'Hator', 'HyperX', 'Logitech', 'Razer']) },
      { key: 'connectionType', title: 'Тип підключення', options: t(['бездротове', 'дротове', 'дротове + бездротове', 'дротове / бездротове']) },
      { key: 'color', title: 'Колір', options: t(['Білий', 'Біло-чорний', 'Бежевий', 'Блакитний', 'Жовтий', 'Зелений', 'Рожевий', 'Сірий', 'Синій', 'Сріблястий', 'Темно-сірий', 'Фіолетовий', 'Червоний', 'Чорний', 'Чорно-білий', 'Чорно-сірий', 'Чорно-синій', 'Чорно-червоний']) },
      { key: 'sensorType', title: 'Тип сенсору', options: t(['Оптичний', 'Лазерний']) },
    ],
  },

  keyboards: {
    price: { min: 0, max: 15000, from: 0, to: 15000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо', 'Акція місяця']) },

      { key: 'brand', title: 'Виробник', options: t(['2E', 'Asus', 'Aula', 'Dark Project', 'Gembird', 'REAL-EL', 'Terra', 'A4Tech', 'Cougar', 'Hator', 'HyperX', 'Logitech', 'Motospeed', 'Razer', 'Bloody']) },
      { key: 'connectionType', title: 'Тип підключення', options: t(['бездротове', 'бездротове / дротове', 'дротове', 'комбіноване']) },
      { key: 'keyType', title: 'Тип клавіш', options: t(['мембранно-механічні', 'механіко-мембранний', 'острівного типу', 'мембранні', 'механічні', 'оптичні', 'ножичні', 'оптико-механічні']) },
      { key: 'formFactor', title: 'Форм-фактор', options: t(['компактна', 'повногабаритна']) },
      { key: 'backlight', title: 'Підсвічування клавіш', options: t(['Є', 'Нема']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'жовтий', 'рожевий', 'сірий', 'сріблястий', 'червоний', 'чорний', 'чорний, сірий', 'чорний, червоний']) },
    ],
  },

  headsets: {
    price: { min: 0, max: 20000, from: 0, to: 20000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо', 'Акція місяця']) },

      { key: 'brand', title: 'Виробник', options: t(['A4Tech', 'Asus', 'Bloody', 'Cougar', 'Dark Project', 'Gembird', 'HyperX', 'Hator', 'Logitech', 'Razer']) },
      { key: 'connectionType', title: 'Тип підключення', options: t(['бездротове', 'бездротове + дротове', 'дротове']) },
      { key: 'purpose', title: 'Призначення', options: t(['геймерські', 'дитячі', 'для мобільних пристроїв', 'для ПК та ноутбуків', 'офісні']) },
      { key: 'microphone', title: 'Наявність мікрофону', options: t(['Є', 'Нема']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'рожевий', 'сірий', 'синій', 'сріблястий', 'темно-сірий', 'фіолетовий', 'хакі', 'чорний', 'чорний/білий', 'чорний/зелений', 'чорний/синій', 'чорний/червоний']) },
      { key: 'wirelessType', title: 'Тип бездротового підключення', options: t(['Нема', 'bluetooth', 'bluetooth + usb-ресивер', 'bluetooth + usb-ресивер (радіоканал)', 'usb-ресивер', 'usb-ресивер (радіоканал)']) },
      { key: 'lighting', title: 'Наявність підсвічування', options: t(['Є', 'Нема']) },
    ],
  },

  speakers: {
    price: { min: 0, max: 10000, from: 0, to: 10000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо', 'Акція місяця']) },

      { key: 'brand', title: 'Виробник', options: t(['Defender', 'Golden Field', 'Jedel', 'REAL-EL']) },
      { key: 'format', title: 'Формат акустики', options: t(['1.0', '2.0', '2.1']) },
      { key: 'power', title: 'Потужність', options: t(['5 Вт', '6 Вт', '8 Вт', '11 Вт', '12 Вт', '20 Вт', '40 Вт', '60 Вт']) },
      { key: 'remote', title: 'Пульт ДК', options: t(['Є', 'Нема']) },
      { key: 'color', title: 'Колір', options: t(['чорний', 'чорний з червоним']) },
    ],
  },

  webcams: {
    price: { min: 0, max: 20000, from: 0, to: 20000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо']) },

      { key: 'brand', title: 'Виробник', options: t(['A4Tech', 'Axtel', 'Canyon', 'Logitech', 'Maxxter', 'Microsoft', 'Rapoo', 'Razer']) },
      { key: 'mp', title: 'Кількість мегапікселів', options: t(['1 МП', '1.2 Мп', '2 МП', '2.1 МП', '3 МП', '4 Мп', '5 МП', '8 МП', '16 МП', 'немає даних']) },
      { key: 'resolution', title: 'Роздільна здатність', options: t(['1080 х 720', '1280 х 720', '1920 х 1080', '2688x1520', '3840 х 2160']) },
      { key: 'microphone', title: 'Наявність мікрофону', options: t(['Є', 'Нема']) },
      { key: 'fps', title: 'Максимальна частота кадрів', options: t(['30', '60']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'рожевий', 'сірий', 'сріблястий', 'чорний', 'чорно-сірий']) },
    ],
  },

  network: {
    price: { min: 0, max: 10000, from: 0, to: 10000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо']) },

      { key: 'brand', title: 'Виробник', options: t(['ASUS', 'Gigabyte', 'Grand-X', 'TP-Link']) },
      { key: 'iface', title: 'Інтерфейс підключення', options: t(['Нема', 'PCI Express', 'USB']) },
      { key: 'antennas', title: 'Зовнішні антени', options: t(['1', '2', '4']) },
      { key: 'wifi', title: 'Частота роботи Wi-Fi', options: t(['Нема', '2.4 ГГц', '2.4 ГГц, 5 ГГц', '2.4 ГГц, 5 ГГц, 6 ГГц']) },
      { key: 'bluetooth', title: 'Підтримка Bluetooth', options: t(['Є', 'Нема']) },
    ],
  },

  powerFilters: {
    price: { min: 0, max: 5000, from: 0, to: 5000 },
    sections: [
      { key: 'brand', title: 'Виробник', options: t(['ColorWay', 'Gembird', 'Prologix', 'REAL-EL']) },
      { key: 'sockets', title: 'Кількість розеток', options: t(['3', '4', '4, 3 х USB', '4, 4 х USB', '5', '5, 4 х USB', '5, 6 х USB', '6', '6, 1 х USB, 1 x USB-C', '6, 4 х USB', '8', '8, 4 х USB']) },
      { key: 'cableLength', title: 'Довжина кабеля', options: t(['1.8 м', '2 м', '3 м', '4.5 м', '5 м']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'сірий', 'чорний']) },
    ],
  },

  cables: {
    price: { min: 0, max: 5000, from: 0, to: 5000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо']) },
      { key: 'brand', title: 'Виробник', options: t(['Atcom', 'Cablexpert', 'Prologix']) },
      { key: 'port1', title: "Роз'єм 1", options: t(['DisplayPort', 'DVI', 'HDMI', 'VGA']) },
      { key: 'port2', title: "Роз'єм 2", options: t(['DisplayPort', 'DVI', 'HDMI', 'VGA']) },
      { key: 'version', title: 'Версія', options: t(['Нема', '1.2', '1.3', '1.4', '2.0', '2.1']) },
      { key: 'length', title: 'Довжина кабеля', options: t(['0.1 м', '0.15 м', '0.2 м', '0.5 м', '1 м', '1.5 м', '1.8 м', '2 м', '3 м', '5 м']) },
      { key: 'color', title: 'Колір', options: t(['білий', 'сірий', 'чорний']) },
    ],
  },

  misc: {
    price: { min: 0, max: 40000, from: 0, to: 40000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: t(['Рекомендуємо']) },
      { key: 'brand', title: 'Виробник', options: t(['Colorful', 'Gigabyte', 'HATOR', 'MSI']) },
      { key: 'category', title: 'Категорія', options: t(['Barebone-неттоп', 'Ігрова консоль', 'Контролер', 'Мікрофон']) },
    ],
  },
}

const price = reactive({ min: 0, max: 0, from: 0, to: 0 })
const { priceDraft, trackStyle, applyFromDraft, applyToDraft, onMinSliderInput, onMaxSliderInput } = usePriceRange(price, { gap: PRICE_GAP, step: PRICE_STEP, changed: syncApplied })
const { picked: pickedDraft, isPicked, toggleOption, clearSelections } = useFilterSelection(syncApplied)
const search = ref('')

const applied = reactive({
  price: { from: 0, to: 0 },
  filters: {} as Record<string, string[]>,
  search: '',
})

const showCount = reactive<Record<string, number>>({})
const INITIAL_LIMIT = 12
const STEP = 12

function currentSectionsFor(catId: string) {
  return SCHEMAS?.[catId]?.sections || []
}

function syncApplied() {
  applied.price = {
    from: price.from,
    to: price.to,
  }

  applied.filters = Object.fromEntries(
    Object.entries(pickedDraft).map(([k, set]) => [k, Array.from(set || [])])
  ) as Record<string, string[]>

  applied.search = search.value || ''
}

function loadSchema(catId: string) {
  const s = SCHEMAS?.[catId]
  if (!s) {
    price.min = 0
    price.max = 0
    price.from = 0
    price.to = 0
    priceDraft.from = '0'
    priceDraft.to = '0'

    clearSelections()
    for (const k of Object.keys(showCount)) delete showCount[k]

    search.value = ''
    syncApplied()
    return
  }

  price.min = Number(s.price?.min ?? 0)
  price.max = Number(s.price?.max ?? 0)
  price.from = Number(s.price?.from ?? price.min)
  price.to = Number(s.price?.to ?? price.max)

  priceDraft.from = String(price.from)
  priceDraft.to = String(price.to)

  clearSelections()
  for (const k of Object.keys(showCount)) delete showCount[k]

  search.value = ''
  syncApplied()
}
function selectCategory(id: string) {
  selectedCategory.value = id
  loadSchema(id)
  closeFilters()
}

const currentSections = computed(() => currentSectionsFor(selectedCategory.value))

function onApply() {
  syncApplied()
  closeFilters()
}

function onReset() {
  loadSchema(selectedCategory.value)
}

const { visibleOptions, remainingCount, isExpandable, isCollapsible, showMore, showLess } =
  useFilterOptionPaging(() => currentSections.value, showCount, INITIAL_LIMIT, STEP)

watch(search, () => {
  syncApplied()
})

onMounted(() => {
  loadSchema(selectedCategory.value)
})
const filterDialog = useDialogFocus(() => filtersOpen.value, closeFilters)
</script>

<style scoped>
.peripherals-layout {
  display: grid;
  grid-template-columns: 360px 1fr;
  gap: 24px;
  align-items: start;
}
.block-title,
.check,
.check span,
.category-btn,
.price-field input,
.search-input {
  font-family: var(--hd-font);
}
.filters-panel {
  background:var(--hd-surface);
  border: none;
  box-shadow: none;
  border-radius: 12px;
  padding: 20px;
  position: sticky;
  top: 96px;
  backdrop-filter: none;
}

/* ✅ ТІЛЬКИ ПК */
@media (min-width: 901px) {
  .filters-panel {
    max-height: calc(100vh - 116px);
    overflow-y: auto;
    overflow-x: hidden;
    overscroll-behavior: contain;
  }
}

/* ✅ МОБІЛКА — ПОВЕРТАЄМО ЯК БУЛО */
@media (max-width: 900px) {
  .filters-panel {
    max-height: none !important;
    height: auto !important;
    overflow: visible !important;
    overflow-y: auto !important;
    overflow-x: hidden !important;
  }
}
/* красивіший скрол у панелі фільтрів */
.filters-panel{
  scrollbar-width: thin;
  scrollbar-color: rgba(var(--hd-accent-rgb), 0.72) rgba(var(--hd-surface-rgb), 0.45);
}

.filters-panel::-webkit-scrollbar{
  width: 7px;
}

.filters-panel::-webkit-scrollbar-track{
  background: rgba(var(--hd-surface-rgb), 0.45);
  border-radius: 999px;
}

.filters-panel::-webkit-scrollbar-thumb{
  background: linear-gradient(
    180deg,
    rgba(var(--hd-accent-rgb), 0.055) 0%,
    rgba(var(--hd-accent-rgb), 0.055) 50%,
    rgba(var(--hd-accent-rgb), 0.055) 100%
  );
  border-radius: 999px;
  border: 1.5px solid rgba(var(--hd-ink-rgb), 0.2);
  background-clip: padding-box;
}

.filters-panel::-webkit-scrollbar-thumb:hover{
  background: linear-gradient(
    180deg,
    rgba(var(--hd-accent-rgb), 0.055) 0%,
    rgba(var(--hd-accent-rgb), 0.055) 50%,
    rgba(var(--hd-accent-rgb), 0.055) 100%
  );
}

.filters-panel::-webkit-scrollbar-corner{
  background: transparent;
}
.filters-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 16px;
}
.filters-head h2 {
  font-size: 18px;
  font-weight:600;
  color: var(--hd-text);
  margin: 0;
}

@media (max-width: 900px) {
  .filters-head {
    position: sticky;
    top: -1px;
    z-index: 3;
    margin: -128px -16px 16px;
    padding: 18px 16px 12px;
    background: var(--hd-surface);
    border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  }

  .filters-actions {
    display: flex;
    align-items: center;
    gap: 8px;
    flex-wrap: nowrap;
  }

  .filters-actions .btn {
    flex: 0 0 auto;
    white-space: nowrap;
  }

  .filters-actions .btn.primary {
    min-width: 132px;
  }

  .close-btn {
    margin-left: 0;
  }
}
.filters-actions { display: flex; gap: 8px; }
.btn {
  height: 34px;
  padding: 0 14px;
  border-radius: 8px;
  cursor: pointer;
  font-weight: 500;
  font-size: 13px;
  border: none;
  transition: all 0.2s ease;
}
.btn.ghost { background:var(--hd-surface); color: var(--hd-muted); }
.btn.ghost:hover { background:var(--hd-surface); color: var(--hd-text); }
.btn.primary { background: var(--hd-accent); color: var(--hd-on-action); }
.btn.primary:hover { background: var(--hd-accent); box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); }
.close-btn {
  display:none;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  margin-left:8px;
}
.categories-block {
  margin-bottom: 20px;
  padding-bottom: 20px;
  border-bottom: none;
}
.block-title {
  font-weight: 600;
  margin-bottom: 12px;
  font-size: 14px;
  color: var(--hd-text);
  letter-spacing: 0.2px;
}
.categories-list { display: flex; flex-direction: column; gap: 6px; }
.category-btn {
  width: 100%;
  text-align: left;
  padding: 10px 12px;
  border-radius: 8px;
  background: transparent;
  border: none;
  color: var(--hd-text);
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;
  font-family: var(--hd-font);
}
.category-btn:hover {
  background: rgba(var(--hd-accent-rgb), 0.1);
  color: var(--hd-text);
}
.category-btn.is-active {
  background: rgba(var(--hd-accent-rgb), 0.14);
  color: var(--hd-text);
  outline: 2px solid rgba(var(--hd-accent-rgb), 0.25);
}
.filter-block {
  padding: 16px 0;
  border-bottom: none;
}
.filter-block:last-child { border-bottom: none; }
.search-input{
  width:100%;
  height:40px;
  padding:0 12px;
  border-radius:8px;
  background:var(--hd-surface);
  border:none;
  color:var(--hd-text);
}
.search-input:focus{
  outline:none;
  border-color:var(--hd-accent);
  box-shadow:0 0 0 2px rgba(var(--hd-accent-rgb), 0.12);
}
.price-inputs{
  display:flex;
  align-items:center;
  gap:10px;
  margin-bottom:14px;
}
.price-field{
  flex:1;
  min-width:0;
}
.price-field input{
  width:100%;
  height:42px;
  padding:0 12px;
  border-radius:10px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  color:var(--hd-text);
  font-size:14px;
  font-weight:600;
  box-sizing:border-box;
  appearance:textfield;
  -moz-appearance:textfield;
}
.price-field input:focus{
  outline:none;
  border-color:rgba(var(--hd-accent-rgb), 0.65);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}
.price-separator{
  color:var(--hd-muted);
  font-weight:600;
  flex:0 0 auto;
}
.range-slider{
  position:relative;
  height:30px;
  margin:8px 0 6px;
  display:flex;
  align-items:center;
  touch-action:none;
}
.slider-track{
  position:absolute;
  left:0;
  right:0;
  top:50%;
  transform:translateY(-50%);
  height:4px;
  border-radius:999px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  pointer-events:none;
}

.slider{
  position:absolute;
  left:0;
  top:50%;
  transform:translateY(-50%);
  width:100%;
  height:30px;
  margin:0;
  appearance:none;
  -webkit-appearance:none;
  background:transparent;
  pointer-events:none;
  touch-action:none;
}

.slider.min{ z-index:4; }
.slider.max{ z-index:3; }

.slider::-webkit-slider-runnable-track{
  height:4px;
  background:transparent;
  border:none;
}

.slider::-moz-range-track{
  height:4px;
  background:transparent;
  border:none;
}

.slider::-webkit-slider-thumb{
  -webkit-appearance:none;
  appearance:none;
  width:18px;
  height:18px;
  border-radius:50%;
  background:var(--hd-surface);
  border:2px solid var(--hd-accent);
  box-shadow:0 2px 8px rgba(var(--hd-shadow-rgb), 0.067);
  pointer-events:auto;
  cursor:pointer;
  margin-top:-7px;
}

.slider::-moz-range-thumb{
  width:18px;
  height:18px;
  border-radius:50%;
  background:var(--hd-surface);
  border:2px solid var(--hd-accent);
  box-shadow:0 2px 8px rgba(var(--hd-shadow-rgb), 0.067);
  pointer-events:auto;
  cursor:pointer;
}

.slider:active::-webkit-slider-thumb{
  transform:scale(1.05);
}

.slider:active::-moz-range-thumb{
  transform:scale(1.05);
}
.range-labels{
  display:flex;
  justify-content:space-between;
  align-items:center;
  color:var(--hd-muted);
  font-size:12px;
  margin-top:6px;
}
.check {
  display: flex; align-items: center; gap: 10px; min-height: 36px;
  user-select: none; color: var(--hd-text); font-size: 14px;
}
.check input {
  appearance: none;
  width: 18px; height: 18px;
  border: 2px solid rgba(var(--hd-ink-rgb), 0.2);
  border-radius: 6px;
  background: rgba(var(--hd-surface-rgb), 0.9);
  cursor: pointer;
  transition: all .2s ease;
  position: relative;
}
.check input:hover { border-color: var(--hd-accent); }
.check input:checked {
  background: var(--hd-accent); border-color: var(--hd-accent);
  box-shadow: 0 0 6px rgba(var(--hd-accent-rgb), 0.12);
}
.check input:checked::after {
  content: "✓";
  position: absolute; top: 50%; left: 50%;
  transform: translate(-50%, -58%);
  font-size: 12px; color: var(--hd-text);
}
.link-btn {
  display: block;
  width: 100%;
  background: none;
  border: none;
  padding: 6px 0 0;
  margin: 2px 0 0;
  text-align: left;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  color: var(--hd-accent);
}
.link-btn:hover { text-decoration: underline; }
.peripherals-content .page-title {
  margin: 0 0 12px;
  color: var(--hd-text);
  font-size: 26px;
  font-weight:600;
  letter-spacing: -0.01em;
  font-family: var(--hd-font);
}
.search-wrap {
  margin: 8px 0 14px 0;
}
.content-head {
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:12px;
}
.filter-toggle {
  display:none;
  align-items:center;
  gap:6px;
  background:var(--hd-surface);
  color:var(--hd-text);
  font-size:13px;
}
.filter-toggle:hover { background:rgba(var(--hd-accent-rgb), 0.15); }
.filter-icon{
  display:inline-flex;
  align-items:center;
  justify-content:center;
  width:16px;
  height:16px;
  flex:0 0 16px;
}

.filter-icon-img{
  display:block;
  width:16px;
  height:16px;
  object-fit:contain;
  opacity:.95;
}
.filters-backdrop { display:none; }

@media (max-width: 900px) {
  .systems-layout,
  .peripherals-layout,
  .parts-layout {
    display: block;
    position: relative;
    overflow-x: clip;
    max-width: 100%;
  }

  .systems-content,
  .peripherals-content,
  .parts-content {
    overflow-x: clip;
    max-width: 100%;
  }

.filters-panel {
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  width: 82%;
  max-width: 360px;
  border-radius: 0 12px 12px 0;
  transform: translateX(-100%);
  transition: transform .25s ease, box-shadow .25s ease;
  z-index: 40;

  padding: 128px 16px 20px;

  overflow-y: auto !important;
  overflow-x: hidden !important;
  overscroll-behavior: contain;
  -webkit-overflow-scrolling: touch;
  touch-action: pan-y;
}

.filters-head {
  position: sticky;
  top: 0;
  z-index: 5;
  margin: -128px 0 16px;
  padding: 18px 0 12px;
  background: var(--hd-surface);
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}
.filters-actions {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: nowrap;
  min-width: 0;
}

.filters-actions .btn {
  flex: 0 0 auto;
  white-space: nowrap;
}

.filters-actions .btn.primary {
  min-width: 132px;
  max-width: 100%;
}

.close-btn {
  margin-left: 0;
}

.filters-actions {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: nowrap;
}

.filters-actions .btn {
  flex: 0 0 auto;
  white-space: nowrap;
}

.close-btn {
  margin-left: 0;
}

  .filters-panel.is-open {
    transform: translateX(0);
    box-shadow: 0 0 30px rgba(var(--hd-shadow-rgb), 0.090);
  }

  .filters-backdrop {
    display: block;
    position: fixed;
    inset: 0;
    background: var(--hd-overlay);
    z-index: 39;
    touch-action: none;
  }

  .close-btn {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    min-width: 34px;
  }

  .content-head {
    align-items: flex-end;
  }

  .filter-toggle {
    display: inline-flex;
  }

  .systems-content,
  .peripherals-content,
  .parts-content {
    margin-top: 12px;
  }
}
@media (max-width: 640px) {
  .peripherals-content {
    padding-left: 12px;
    padding-right: 12px;
    box-sizing: border-box;
  }
  .price-inputs{
  gap:8px;
}

.price-field input{
  height:40px;
  font-size:13px;
  padding:0 10px;
}

.range-slider{
  height:34px;
  margin:10px 0 8px;
}

.slider{
  height:34px;
}

.slider::-webkit-slider-thumb{
  width:20px;
  height:20px;
  margin-top:-8px;
}

.slider::-moz-range-thumb{
  width:20px;
  height:20px;
}

  .peripherals-content .page-title {
    font-size: 20px;
    line-height: 1.2;
    margin: 0;
  }

  .content-head {
    align-items: center;
    gap: 12px;
    margin-bottom: 10px;
  }

  .search-wrap {
    margin: 10px 0 14px;
  }

  .filter-toggle {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 9px;
  min-height: 42px;
  padding: 0 14px;
  border-radius: 12px;
  background: rgba(var(--hd-accent-rgb), 0.18);
  border: 1px solid rgba(var(--hd-accent-rgb), 0.38);
  color: var(--hd-text);
  font-size: 14px;
  font-weight:600;
  white-space: nowrap;
  flex: 0 0 auto;
}

.filter-toggle .filter-icon{
  width:17px;
  height:17px;
  flex:0 0 17px;
}

.filter-toggle .filter-icon-img{
  width:17px;
  height:17px;
}

  .filter-toggle:hover {
    background: rgba(var(--hd-accent-rgb), 0.24);
  }

 .filters-panel {
  width: 88%;
  padding: 128px 16px 20px;
}
}
</style>

<style>
:root { --page-gutter: 24px; }

.peripherals-layout > #peripherals-filters {
  margin-left: calc(-1 * var(--page-gutter));
  padding-left: calc(var(--page-gutter) + 16px);
}

@media (max-width: 1024px) {
  .peripherals-layout { grid-template-columns: 1fr; }
  .peripherals-layout > #peripherals-filters {
    margin-left: 0;
    padding-left: 16px;
  }
}

html,
body {
  overflow-x: hidden;
}

.systems-layout,
.peripherals-layout,
.parts-layout,
.systems-content,
.peripherals-content,
.parts-content {
  max-width: 100%;
}

/* ✅ MOBILE FIX: прибираємо верхню sticky-полоску фільтра повністю */
@media (max-width: 900px) {
  .filters-head {
    display: none !important;
    position: static !important;
    top: auto !important;
    margin: 0 !important;
    padding: 0 !important;
    height: 0 !important;
    min-height: 0 !important;
    border: 0 !important;
    background: transparent !important;
  }

  .filters-panel {
    position: fixed !important;
    top: 118px !important;
    left: 0 !important;
    bottom: 0 !important;
    width: 82% !important;
    max-width: 360px !important;

    padding: 18px 16px 20px !important;

    border-radius: 0 12px 12px 0 !important;
    transform: translateX(-100%);
    transition: transform .25s ease, box-shadow .25s ease;
    z-index: 40;

    overflow-y: auto !important;
    overflow-x: hidden !important;
    overscroll-behavior: contain;
    -webkit-overflow-scrolling: touch;
    touch-action: pan-y;
  }

  .filters-panel.is-open {
    transform: translateX(0) !important;
    box-shadow: 0 0 30px rgba(var(--hd-shadow-rgb), 0.090);
  }

  .filters-backdrop {
    display: block !important;
    position: fixed !important;
    top: 118px !important;
    left: 0 !important;
    right: 0 !important;
    bottom: 0 !important;
    background: var(--hd-overlay);
    z-index: 39;
    touch-action: none;
  }
}

@media (max-width: 640px) {
  .filters-panel {
    top: 118px !important;
    width: 88% !important;
    padding: 18px 16px 20px !important;
  }
}
</style>