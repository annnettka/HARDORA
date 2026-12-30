<template>
  <div class="parts-layout">
    <aside ref="filterDialog" :role="filtersOpen ? 'dialog' : undefined" :aria-modal="filtersOpen ? true : undefined" tabindex="-1"
      id="parts-filters"
      class="filters-panel"
      aria-label="Фільтри"
      :class="{ 'is-open': filtersOpen }"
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

      <section class="filter-block" v-if="price">
        <div class="block-title">Ціна, грн</div>

        <div class="price-inputs">
          <div class="price-field">
            <input
              type="text"
              placeholder="Від"
              :value="price.from"
              @input="setFrom($event.target.value)"
            />
          </div>

          <div class="price-separator">—</div>

          <div class="price-field">
            <input
              type="text"
              placeholder="До"
              :value="price.to"
              @input="setTo($event.target.value)"
            />
          </div>
        </div>

        <div class="range-slider">
          <div class="slider-track" :style="trackStyle"></div>

          <input
            type="range"
            :min="price.min"
            :max="price.max"
            :value="price.from"
            class="slider min"
            @input="setFrom($event.target.value)"
          />

          <input
            type="range"
            :min="price.min"
            :max="price.max"
            :value="price.to"
            class="slider max"
            @input="setTo($event.target.value)"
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

    <section class="parts-content">
      <nav class="catalog-breadcrumb" aria-label="Навігаційний шлях"><RouterLink to="/">Головна</RouterLink><span aria-hidden="true">/</span><span aria-current="page">Комплектуючі</span></nav>
      <div class="content-head">
        <h1 class="page-title">Комплектуючі — {{ currentCategoryTitle }}</h1>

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

      <PartsGrid
        :category-id="selectedCategory"
        :category-title="currentCategoryTitle"
        :price="price"
        :filters="pickedPlain"
        :search="search"
      />
    </section>
  </div>

  <SiteFooter />
</template>

<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFilterPanel, useFilterOptionPaging, useFilterSelection, usePriceRange } from '@/features/catalog/useCatalogFilters'
import { reactive, ref, computed } from 'vue'
import SearchBar from '@/components/SearchBar.vue'
import SiteFooter from '@/components/SiteFooter.vue'
import PartsGrid from '@/components/PartsGrid.vue'

const { filtersOpen, toggleFilters, closeFilters } = useFilterPanel()

const { pickedPlain, isPicked, toggleOption, clearSelections: resetPicked } = useFilterSelection()

const categories = [
  { id: 'cpu', name: 'Процесори' },
  { id: 'mobo', name: 'Материнські плати' },
  { id: 'gpu', name: 'Відеокарти' },
  { id: 'cooler', name: 'Кулери' },
  { id: 'ram', name: "Оперативна пам'ять" },
  { id: 'ssd', name: 'SSD накопичувачі' },
  { id: 'hdd', name: 'Жорсткі диски' },
  { id: 'psu', name: 'Блоки живлення' },
  { id: 'case', name: 'Корпуси' },
  { id: 'fan', name: 'Вентилятори' },
]

const selectedCategory = ref('cpu')

const currentCategoryTitle = computed(
  () => categories.find(c => c.id === selectedCategory.value)?.name || 'Категорія'
)

function textOptions(list) {
  return list.map(v => ({ value: v, label: v }))
}

const SCHEMAS = {
  cpu: {
    price: { min: 0, max: 70000, from: 0, to: 70000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо', 'Акція місяця']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['AMD', 'Intel']) },
      { key: 'family', title: 'Сімейство процесорів', options: textOptions(['Core i3', 'Core i5', 'Core i7', 'Ryzen 3', 'Ryzen 5', 'Ryzen 7', 'Ryzen 9']) },
      { key: 'socket', title: 'Розʼєм (Socket)', options: textOptions(['AM4', 'AM5', 'LGA 1200', 'LGA 1700']) },
      { key: 'cores', title: 'Кількість ядер', options: textOptions(['4', '6', '8', '12', '16']) },
      { key: 'threads', title: 'Кількість потоків', options: textOptions(['4', '8', '12', '16', '20', '24', '32']) },
      { key: 'baseClock', title: 'Базова тактова частота', options: textOptions(['2.1', '2.5', '2.6', '2.9', '3', '3.3', '3.4', '3.6', '3.7', '3.8', '4', '4.5', '4.7']) },
      { key: 'integratedGraphics', title: 'Вбудована графіка', options: textOptions(['Є', 'Немає']) },
    ],
  },

  mobo: {
    price: { min: 0, max: 20000, from: 0, to: 20000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо', 'Акція місяця']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['ASRock', 'ASUS', 'Gigabyte', 'MSI']) },
      { key: 'platform', title: 'Платформа', options: textOptions(['AMD', 'Intel']) },
      { key: 'socket', title: 'Розʼєм Socket', options: textOptions(['AM4', 'AM5', 'LGA 1200', 'LGA 1700']) },
      { key: 'formFactor', title: 'Форм-фактор', options: textOptions(['ATX', 'Micro ATX', 'Thin Mini-ITX']) },
      { key: 'chipset', title: 'Чіпсет', options: textOptions(['B450', 'B550', 'B650', 'X670', 'B660', 'B760', 'H510', 'H610', 'H610 Express', 'Z790']) },
      { key: 'ramSlots', title: 'Кількість слотів ОП', options: textOptions(['2', '4']) },
      { key: 'maxRam', title: 'Макс. обсяг ОП', options: textOptions(['64ГБ', '128ГБ']) },
      { key: 'vga', title: 'VGA', options: textOptions(['Є', 'Немає']) },
      { key: 'dvi', title: 'DVI', options: textOptions(['Є', 'Немає']) },
      { key: 'hdmi', title: 'HDMI', options: textOptions(['Є', 'Немає']) },
      { key: 'displayPort', title: 'DisplayPort', options: textOptions(['Є', 'Немає']) },
      { key: 'lan', title: 'LAN', options: textOptions(['Є']) },
      { key: 'wifi', title: 'Wi-Fi', options: textOptions(['Є', 'Немає']) },
      { key: 'bluetooth', title: 'Bluetooth', options: textOptions(['Є', 'Немає']) },
      { key: 'sata', title: 'SATA', options: textOptions(['2 x SATA 6Gb/s', '4 x SATA 6Gb/s', '6 x SATA 6Gb/s']) },
      { key: 'm2', title: 'M.2', options: textOptions(['1', '2', '3', '4']) },
      { key: 'raid', title: 'RAID', options: textOptions(['Є', 'Немає']) },
    ],
  },

  gpu: {
    price: { min: 0, max: 200000, from: 0, to: 200000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо', 'Акція місяця']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['Gigabyte', 'NVIDIA', 'ASUS']) },
      { key: 'vram', title: 'Обʼєм памʼяті', options: textOptions(['8ГБ', '12ГБ']) },
      { key: 'memoryType', title: 'Тип памʼяті', options: textOptions(['GDDR6']) },
      { key: 'busWidth', title: 'Розрядність шини', options: textOptions(['128біт', '192біт']) },
      { key: 'vga', title: 'VGA', options: textOptions(['Є', 'Немає']) },
      { key: 'dvi', title: 'DVI', options: textOptions(['Є', 'Немає']) },
      { key: 'displayPort', title: 'DisplayPort', options: textOptions(['Є', 'Немає']) },
    ],
  },

  cooler: {
    price: { min: 0, max: 20000, from: 0, to: 20000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['ASUS', 'Deepcool', 'ID-Cooling', 'Zezzio']) },
      { key: 'coolingType', title: 'Тип охолодження', options: textOptions(['Водяне охолодження', 'Повітряне охолодження']) },
      { key: 'heatPipes', title: 'Кількість теплових трубок', options: textOptions(['4', '5', '6']) },
      { key: 'fanDiameter', title: 'Діаметр вентилятора', options: textOptions(['92 мм', '120 мм']) },
      { key: 'maxTdp', title: 'Максимальний TDP', options: textOptions(['125 W', '130 W', '180 W', '185 W', '220 W', '250 W', '260 W', 'немає даних']) },
      { key: 'lighting', title: 'Підсвічування', options: textOptions(['Є', 'Нема']) },
      { key: 'height', title: 'Висота', options: textOptions(['27 мм', '30 мм', '55 мм', '65 мм', '134 мм', '135 мм', '150 мм', '151 мм', '154 мм', '155 мм', '156 мм', '160 мм']) },
    ],
  },

  ram: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо', 'Акція місяця']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['APACER', 'CORSAIR', 'Crucial', 'G.Skill', 'Kingston', 'TEAM']) },
      { key: 'size', title: 'Обʼєм памʼяті', options: textOptions(['8ГБ', '16ГБ', '32ГБ']) },
      { key: 'memType', title: 'Тип памʼяті', options: textOptions(['DDR4', 'DDR5']) },
      { key: 'freq', title: 'Тактова частота', options: textOptions(['2666МГц', '3000МГц', '3200МГц', '3600МГц', '4800МГц', '5200МГц', '6000МГц', '7200МГц']) },
      { key: 'color', title: 'Колір', options: textOptions(['Чорний', 'Білий', 'Червоний', 'Всі інші кольори']) },
      { key: 'rgb', title: 'Підсвічування', options: textOptions(['Є', 'Немає']) },
    ],
  },

  ssd: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'promo', title: 'Цікаві пропозиції', options: textOptions(['Рекомендуємо']) },
      { key: 'brand', title: 'Виробник', options: textOptions(['Crucial', 'Kingston', 'Samsung', 'WD']) },
      { key: 'writeSpeed', title: 'Максимальна швидкість запису', options: textOptions(['440 МБ/сек', '500 МБ/сек', '530 МБ/сек', '3900 МБ/сек', '6000 МБ/сек', '6900 МБ/сек']) },
      { key: 'readSpeed', title: 'Максимальна швидкість читання', options: textOptions(['540 МБ/сек', '555 МБ/сек', '560 МБ/сек', '7000 МБ/сек', '7450 МБ/сек']) },
      { key: 'capacity', title: 'Обʼєм', options: textOptions(['1 ТБ', '2 ТБ', '240 ГБ', '250 ГБ', '512 ГБ']) },
      { key: 'flashType', title: 'Тип флеш-памʼяті', options: textOptions(['3D TLC', 'MLC']) },
      { key: 'formFactor', title: 'Форм-фактор', options: textOptions(['2.5"', 'M.2 2280']) },
    ],
  },

  hdd: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'brand', title: 'Виробник', options: textOptions(['Seagate', 'WD', 'Kingston']) },
      { key: 'capacity', title: 'Обсяг', options: textOptions(['2000', '4000', '8000', '18000']) },
      { key: 'formFactor', title: 'Форм-фактор', options: textOptions(['3.5"']) },
      { key: 'rpm', title: 'Швидкість обертання', options: textOptions(['5400', '7200']) },
      { key: 'cache', title: 'Кеш', options: textOptions(['256']) },
    ],
  },

  psu: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'brand', title: 'Виробник', options: textOptions(['1StPlayer', 'ASUS', 'GameMax', 'CHIEFTEC', 'CORSAIR', 'Cougar', 'Deepcool', 'MSI']) },
      { key: 'power', title: 'Потужність', options: textOptions(['450 Вт', '500 Вт', '700 Вт', '750 Вт', '850 Вт', '1050 Вт']) },
      { key: 'fanDiameter', title: 'Діаметр вентилятора', options: textOptions(['1х120 мм', '1х120 мм RGB', '1х135 мм', '1х140 мм']) },
      { key: 'formFactor', title: 'Форм-фактор', options: textOptions(['ATX', 'SFX-L']) },
      { key: 'certificate', title: 'Сертифікат', options: textOptions(['Gold', 'Platinum', 'White']) },
      { key: 'modularCables', title: 'Модульні кабелі', options: textOptions(['Є', 'Немає']) },
    ],
  },

  case: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'brand', title: 'Виробник', options: textOptions(['ASUS', 'GameMax', 'Deepcool', 'FrimeCom', 'MSI']) },
      { key: 'mbFormFactor', title: 'Форм-фактор матплати', options: textOptions(['ATX', 'ATX/MicroATX/Mini-ITX', 'MicroATX', 'MicroATX/Mini-ITX']) },
      { key: 'sidePanelMaterial', title: 'Матеріал боковини', options: textOptions(['Скло']) },
      { key: 'color', title: 'Колір корпусу', options: textOptions(['Білий', 'Чорний', 'Всі інші кольори']) },
      { key: 'psuPosition', title: 'Розташування БЖ', options: textOptions(['Знизу', 'Зверху']) },
    ],
  },

  fan: {
    price: { min: 0, max: 30000, from: 0, to: 30000 },
    sections: [
      { key: 'brand', title: 'Виробник', options: textOptions(['Deepcool', 'ID-Cooling', 'GameMax']) },
      { key: 'lighting', title: 'Підсвічування', options: textOptions(['Є', 'Немає']) },
      { key: 'fanDiameter', title: 'Діаметр вентилятора', options: textOptions(['80 мм', '92 мм', '120 мм']) },
      { key: 'maxRpm', title: 'Максимальні оберти', options: textOptions(['1250', '1500', '1800', '2000']) },
      { key: 'powerConnector', title: 'Живлення', options: textOptions(['3-pin', '4-pin']) },
      { key: 'bearingType', title: 'Тип підшипника', options: textOptions(['Гідравлічний', 'Гідродинамічний']) },
    ],
  },
}

const price = reactive({ min: 0, max: 0, from: 0, to: 0 })
const search = ref('')
const showCount = reactive({})
const INITIAL_LIMIT = 12
const STEP = 12

const { trackStyle, setFrom, setTo } = usePriceRange(price)

function loadSchema(catId) {
  const s = SCHEMAS[catId]
  if (!s) return

  price.min = s.price.min
  price.max = s.price.max
  price.from = s.price.from
  price.to = s.price.to

  resetPicked()
  for (const k of Object.keys(showCount)) delete showCount[k]
}

function selectCategory(id) {
  selectedCategory.value = id
  loadSchema(id)
}

const currentSections = computed(() => SCHEMAS[selectedCategory.value]?.sections || [])

function onApply() {
  closeFilters()
}

function onReset() {
  loadSchema(selectedCategory.value)
  search.value = ''
  closeFilters()
}

loadSchema(selectedCategory.value)

const { visibleOptions, remainingCount, isExpandable, isCollapsible, showMore, showLess } =
  useFilterOptionPaging(() => currentSections.value, showCount, INITIAL_LIMIT, STEP)

const filterDialog = useDialogFocus(() => filtersOpen.value, closeFilters)
</script>

<style scoped>
.search-wrap {
  margin: 8px 0 14px 0;
}
.parts-layout {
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

/* ПК */
@media (min-width: 901px) {
  .filters-panel {
    max-height: calc(100vh - 116px);
    overflow-y: auto;
    overflow-x: hidden;
    overscroll-behavior: contain;
  }
}

/* МОБІЛКА */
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

.price-field input::-webkit-outer-spin-button,
.price-field input::-webkit-inner-spin-button{
  -webkit-appearance:none;
  margin:0;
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
.link-btn:focus { outline: none; box-shadow: none; }
.show-less { margin-top: 2px; }
.parts-content .page-title {
  font-size:26px;
  font-weight:600;
  color:var(--hd-text);
  margin:0 0 12px;
  font-family: var(--hd-font);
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
.filter-toggle:hover {
  background:rgba(var(--hd-accent-rgb), 0.15);
}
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
.filters-backdrop {
  display:none;
}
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
  .parts-content {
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

  .parts-content .page-title {
    margin: 0;
    color: var(--hd-text);
    font-size: 20px;
    line-height: 1.2;
    font-weight:600;
    letter-spacing: -0.01em;
    font-family: var(--hd-font);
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

.parts-layout > #parts-filters {
  margin-left: calc(-1 * var(--page-gutter));
  padding-left: calc(var(--page-gutter) + 16px);
}

@media (max-width: 1024px) {
  .parts-layout { grid-template-columns: 1fr; }
  .parts-layout > #parts-filters {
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