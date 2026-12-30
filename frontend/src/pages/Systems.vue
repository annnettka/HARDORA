<template>  
  <div class="systems-layout">
    <!-- САЙДБАР ФІЛЬТРІВ -->
    <aside ref="filterDialog" :role="filtersOpen ? 'dialog' : undefined" :aria-modal="filtersOpen ? true : undefined" tabindex="-1"
      id="systems-filters"
      aria-label="Фільтри"
      :class="['filters-panel', { 'is-open': filtersOpen }]"
    >
      <div class="filters-head">
        <h2>Фільтри</h2>
        <div class="filters-actions">
          <button class="btn ghost" @click="onReset">Скинути</button>
          <!-- Кнопка закриття на мобільному -->
          <button class="btn close-btn" aria-label="Закрити фільтри" type="button" @click="closeFilters">
            ✕
          </button>
        </div>
      </div>

      <!-- Категорії -->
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

      <!-- Ціна -->
      <section class="filter-block">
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
  class="slider min"
  step="100"
  :min="price.min"
  :max="price.max"
  :value="price.from"
  @input="onMinSliderInput(($event.target as HTMLInputElement).value)"
/>

<input
  type="range"
  class="slider max"
  step="100"
  :min="price.min"
  :max="price.max"
  :value="price.to"
  @input="onMaxSliderInput(($event.target as HTMLInputElement).value)"
/>
  </div>

  <div class="range-labels">
    <span>{{ price.min }}</span>
    <span>{{ price.max }}</span>
  </div>
</section>

      <!-- Секції з чекбоксами -->
      <section
        v-for="sec in currentSections"
        :key="sec.key"
        class="filter-block"
      >
        <div class="block-title">{{ sec.title }}</div>

        <label
          v-for="opt in visibleOptions(sec)"
          :key="opt.value"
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
          {{ showMoreText(sec) }}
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

    <!-- БЕКДРОП ДЛЯ МОБІЛЬНОГО ФІЛЬТРА -->
    <div
      v-if="filtersOpen"
      class="filters-backdrop"
      @click="closeFilters"
    ></div>

    <!-- КОНТЕНТ З ТОВАРАМИ -->
    <section class="systems-content">
      <nav class="catalog-breadcrumb" aria-label="Навігаційний шлях"><RouterLink to="/">Головна</RouterLink><span aria-hidden="true">/</span><span aria-current="page">Системні блоки</span></nav>
      <div class="content-head">
        <h1 class="page-title">Системні блоки — {{ currentCategoryTitle }}</h1>

        <!-- КНОПКА ФІЛЬТРІВ НА МОБІЛЬНОМУ -->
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

      <!-- ПАНЕЛЬ ПОШУКУ -->
      <div class="search-wrap">
        <SearchBar v-model="search" :debounce="250" />
      </div>

     <SystemsGrid
      :category="selectedCategory"
      :price="price"
      :filters="pickedPlain"
      :search="search"
    />
    </section>
  </div>

    <SiteFooter />
</template>

<script setup lang="ts">
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFilterPanel, useFilterOptionPaging, useFilterSelection, usePriceRange } from '@/features/catalog/useCatalogFilters'
import { useRoute } from 'vue-router'
import { reactive, ref, computed } from 'vue'
import SystemsGrid from '@/components/SystemsGrid.vue'
import SearchBar from '@/components/SearchBar.vue'
import SiteFooter from '@/components/SiteFooter.vue'

/* --- стан мобільного фільтра --- */
const { filtersOpen, toggleFilters, closeFilters } = useFilterPanel()

/* Категорії */
const categories = [
  { id: 'allpc', name: 'Всі ПК' },
  { id: 'gamepc', name: 'Ігрові ПК' },
  { id: 'officepc', name: 'Офісні ПК' },
] as const
const categoryQuery = String(useRoute().query.category ?? '')
const selectedCategory = ref<'allpc' | 'gamepc' | 'officepc'>(
  categoryQuery === 'gamepc' || categoryQuery === 'officepc' ? categoryQuery : 'allpc')
const currentCategoryTitle = computed(() =>
  categories.find(c => c.id === selectedCategory.value)?.name || 'Всі ПК'
)
function selectCategory(id: 'allpc' | 'gamepc' | 'officepc') { selectedCategory.value = id }

/* Опції */
const HDD_SIZE_OPTIONS = ['250 GB', '500 GB', '1 TB', '2 TB', '3 TB']
const PURPOSE_OPTIONS = ['Базовий ігровий', 'Прогресивний ігровий', 'Моделювання 3D', 'ПК для VR', 'Графічний дизайн', 'Стрімінг']
const PROMO_OPTIONS = ['Готові збірки', 'Вибір покупців', 'Рекомендуємо', 'Тільки в нас']
const READY_OPTIONS = ['Готовий до відправки', 'Збірка 3-5 днів']
const RESOLUTION_OPTIONS = ['FullHD (1080p)', 'QuadHD 2K (1440p)', 'UltraHD 4K (2160p)']
const CPU_BRAND_OPTIONS = ['AMD', 'Intel']
const CPU_MODEL_OPTIONS = ['Core i5 12400', 'Core i5 12600KF', 'Core i7 13700K', 'Core i9 14900KF', 'Ryzen 5 5600X', 'Ryzen 7 7800X3D', 'Ryzen 9 7950X3D']
const GPU_MODEL_OPTIONS = ['RTX 2060', 'RTX 3060', 'RTX 4060', 'RTX 4070', 'RTX 4080', 'RX 6700 XT', 'RX 6800', 'RX 6900 XT']
const GPU_MEMORY_OPTIONS = ['4 GB', '6 GB', '8 GB', '12 GB', '16 GB', '24 GB']
const CPU_CORES_COUNT_OPTIONS = ['4 ядра', '6 ядер', '8 ядер', '12 ядер', '16 ядер']
const FAN_COUNT_OPTIONS = ['2', '3', '4', '5', '6', '7']
const MEMORY_TYPE_OPTIONS = ['DDR4', 'DDR5']
const RAM_SIZE_OPTIONS = ['8GB', '16GB', '32GB', '64GB']
const SSD_SIZE_OPTIONS = ['250GB', '500GB', '1TB', '2TB']
const COLOR_OPTIONS = ['білий', 'чорний']
const CHIPSET_OPTIONS = ['B550', 'X570', 'B650', 'Z690', 'Z790']
const PSU_WATTAGE_OPTIONS = ['450 Вт', '500 Вт', '550 Вт', '600 Вт', '650 Вт', '700 Вт', '750 Вт', '800 Вт', '850 Вт', '900 Вт', '1000 Вт', '1200 Вт']
const COOLING_TYPE_OPTIONS = ['Повітряне охолодження', 'Водяне охолодження']
const OS_OPTIONS = ['Windows 10', 'Windows 11', 'Linux']
const CORE_CLOCK_OPTIONS = ['2.5 ГГц', '3.0 ГГц', '3.5 ГГц', '4.0 ГГц', '4.5 ГГц', '5.0 ГГц', '5.5 ГГц', '6.0 ГГц']
const toOpts = (arr: string[]) => arr.map(x => ({ value: x, label: x }))

/* Стан */

const price = reactive({ min: 5000, max: 350000, from: 5000, to: 350000 })

/* реальний мінімальний зазор між точками */
const PRICE_GAP = 20000
const PRICE_STEP = 100

const { pickedPlain, isPicked, toggleOption, clearSelections } = useFilterSelection()
const search = ref(String(useRoute().query.q ?? '').slice(0, 200))   // ← пошук

/* Схема секцій */
const UNIVERSAL_SCHEMA = {
  sections: [
    { key: 'purpose', title: 'Призначення ПК', options: toOpts(PURPOSE_OPTIONS) },
    { key: 'promo', title: 'Цікаві пропозиції', options: toOpts(PROMO_OPTIONS) },
    { key: 'ready', title: 'Готовність ПК', options: toOpts(READY_OPTIONS) },
    { key: 'resolution', title: 'Для ігор у роздільній здатності', options: toOpts(RESOLUTION_OPTIONS) },
    { key: 'cpuBrand', title: 'Виробник CPU', options: toOpts(CPU_BRAND_OPTIONS) },
    { key: 'cpuModel', title: 'Процесор', options: toOpts(CPU_MODEL_OPTIONS) },
    { key: 'cpuCoresCount', title: 'Кількість ядер процесора', options: toOpts(CPU_CORES_COUNT_OPTIONS) },
    { key: 'gpuModel', title: 'Відеокарта', options: toOpts(GPU_MODEL_OPTIONS) },
    { key: 'gpuMemory', title: 'Обсяг відеопам’яті', options: toOpts(GPU_MEMORY_OPTIONS) },
    { key: 'ramType', title: "Тип пам'яті", options: toOpts(MEMORY_TYPE_OPTIONS) },
    { key: 'ram', title: 'Оперативна пам’ять', options: toOpts(RAM_SIZE_OPTIONS) },
    { key: 'ssd', title: 'Накопичувач SSD', options: toOpts(SSD_SIZE_OPTIONS) },
    { key: 'hdd', title: 'Накопичувач HDD', options: toOpts(HDD_SIZE_OPTIONS) },
    { key: 'color', title: 'Колір', options: toOpts(COLOR_OPTIONS) },
    { key: 'chipset', title: 'Чіпсет', options: toOpts(CHIPSET_OPTIONS) },
    { key: 'psuWattage', title: 'Потужність БЖ', options: toOpts(PSU_WATTAGE_OPTIONS) },
    { key: 'coolingType', title: 'Тип охолодження', options: toOpts(COOLING_TYPE_OPTIONS) },
    { key: 'fanCount', title: 'Кількість встановлених вентиляторів', options: toOpts(FAN_COUNT_OPTIONS) },
    { key: 'operatingSystem', title: 'Операційна система', options: toOpts(OS_OPTIONS) },
    { key: 'coreClock', title: 'Частота ядра', options: toOpts(CORE_CLOCK_OPTIONS) },
  ]
}
const currentSections = computed(() => UNIVERSAL_SCHEMA.sections)

/* Повзунок — логіка (анти-перетин) */
const { priceDraft, syncDrafts, trackStyle, applyFromDraft, applyToDraft, onMinSliderInput, onMaxSliderInput } =
  usePriceRange(price, { gap: PRICE_GAP, step: PRICE_STEP })

/* Пагінація довгих списків (“Показати ще”) */
const PAGED_KEYS = new Set(['cpuModel', 'gpuModel', 'psuWattage', 'coreClock'])
const INITIAL_LIMIT = 12
const STEP = 12
const showCount = reactive<Record<string, number>>({
  cpuModel: INITIAL_LIMIT, gpuModel: INITIAL_LIMIT, psuWattage: INITIAL_LIMIT, coreClock: INITIAL_LIMIT
})
const { visibleOptions, remainingCount, isExpandable, isCollapsible, showMore, showLess } =
  useFilterOptionPaging(() => currentSections.value, showCount, INITIAL_LIMIT, STEP, section => PAGED_KEYS.has(section.key))
function showMoreText(section: any) {
  const remaining = remainingCount(section)
  return remaining > 0 ? `Показати ще ${remaining}` : 'Показати ще'
}

function onReset() {
  price.from = price.min
  price.to = price.max

  priceDraft.from = String(price.min)
  priceDraft.to = String(price.max)

  clearSelections()
  search.value = ''

  closeFilters()
}
const filterDialog = useDialogFocus(() => filtersOpen.value, closeFilters)
</script>

<style scoped>
.systems-layout {
  display: grid;
  grid-template-columns: 360px 1fr;
  gap: 24px;
  align-items: start;
}

/* ---------- ФІЛЬТРИ (DESKTOP) ---------- */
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

@media (min-width: 901px) {
  .filters-panel {
    max-height: calc(100vh - 116px);
    overflow-y: auto;
    overflow-x: hidden;
    overscroll-behavior: contain;
  }
}

@media (max-width: 900px) {
  .filters-panel {
    max-height: none !important; 
    height: auto !important;
    overflow: visible !important;
    overflow-y: visible !important;
    overflow-x: visible !important;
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
  display:flex;
  justify-content:space-between;
  align-items:center;
  margin-bottom:16px;
}
.filters-head h2 {
  margin:0;
  color:var(--hd-text);
  font-weight:600;
  font-size:18px;
}

/* м’який мінімалістичний шрифт для всіх кнопок (у т.ч. "Фільтри") */
.btn {
  height:34px;
  padding:0 14px;
  border-radius:8px;
  cursor:pointer;
  border:none;
  font-family: var(--hd-font);
  font-weight:600;
  letter-spacing:0.01em;
}
.btn.ghost {
  background:var(--hd-surface);
  color:var(--hd-muted);
}
.btn.ghost:hover {
  background:var(--hd-surface);
  color:var(--hd-text);
}
/* кнопка закриття — тільки мобільна, на десктопі сховаємо */
.close-btn {
  display:none;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  margin-left:8px;
}

.categories-block {
  margin-bottom: 20px;
  padding-bottom: 20px;
  border-bottom:none;
}
.block-title {
  font-weight:600;
  margin-bottom:12px;
  font-size:14px;
  color:var(--hd-text);
}
.categories-list {
  display:flex;
  flex-direction:column;
  gap:6px;
}
.category-btn {
  text-align:left;
  padding:10px 12px;
  border-radius:8px;
  background:transparent;
  border:none;
  color:var(--hd-text);
}
.category-btn:hover {
  background:rgba(var(--hd-accent-rgb), 0.1);
  color:var(--hd-text);
}
.category-btn.is-active {
  background:rgba(var(--hd-accent-rgb), 0.14);
  color:var(--hd-text);
  outline:2px solid rgba(var(--hd-accent-rgb), 0.25);
}

.filter-block {
  padding:16px 0;
  border-bottom:none;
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
  width:16px;
  height:16px;
  border-radius:50%;
  background:var(--hd-surface);
  border:2px solid var(--hd-accent);
  box-shadow:0 2px 8px rgba(var(--hd-shadow-rgb), 0.067);
  pointer-events:auto;
  cursor:pointer;
  margin-top:-6px;
}

.slider::-moz-range-thumb{
  width:16px;
  height:16px;
  border-radius:50%;
  background:var(--hd-surface);
  border:2px solid var(--hd-accent);
  box-shadow:0 2px 8px rgba(var(--hd-shadow-rgb), 0.067);
  pointer-events:auto;
  cursor:pointer;
}

.slider:active::-webkit-slider-thumb{
  transform:scale(1.06);
}

.slider:active::-moz-range-thumb{
  transform:scale(1.06);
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
  display:flex;
  align-items:center;
  gap:10px;
  height:36px;
  color:var(--hd-text);
}
.check input {
  appearance:none;
  width:18px;
  height:18px;
  border:2px solid rgba(var(--hd-ink-rgb), 0.2);
  border-radius:6px;
  background:rgba(var(--hd-surface-rgb), 0.9);
  cursor:pointer;
}
.check input:checked {
  background:var(--hd-accent);
  border-color:var(--hd-accent);
}
.link-btn {
  display:block;
  width:100%;
  background:none;
  border:none;
  padding:6px 0 0;
  margin-top:2px;
  text-align:left;
  color:var(--hd-accent);
  cursor:pointer;
}
.show-less { margin-top:2px; }

/* ---------- КОНТЕНТ ---------- */
.systems-content .page-title {
  font-size:26px;
  font-weight:600;
  color:var(--hd-text);
  margin:0 0 12px;
}

.content-head {
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:12px;
}

.search-wrap {
  margin: 8px 0 14px 0;
}

/* кнопка фільтрів (мобільна) */
.filter-toggle {
  display:none;
  align-items:center;
  gap:6px;
  background:var(--hd-surface);
  color:var(--hd-text);
  font-size:13px;
}
.filter-toggle:hover {
  background:var(--hd-surface);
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

/* бекдроп для мобільного */
.filters-backdrop {
  display:none; /* desktop не показуємо (бо filtersOpen = false) */
}

/* ============= АДАПТИВ ============= */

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
    top: 118px;
    left: 0;
    bottom: 0;
    width: 82%;
    max-width: 360px;
    border-radius: 0 12px 12px 0;
    transform: translateX(-100%);
    transition: transform .25s ease, box-shadow .25s ease;
    z-index: 40;

    padding: 18px 16px 20px;

    overflow-y: auto !important;
    overflow-x: hidden !important;
    overscroll-behavior: contain;
    -webkit-overflow-scrolling: touch;
    touch-action: pan-y;
  }

  .filters-panel.is-open {
    transform: translateX(0);
    box-shadow: 0 0 30px rgba(var(--hd-shadow-rgb), 0.090);
  }

  .filters-head {
    position: static !important;
    top: auto !important;
    z-index: auto !important;
    margin: 0 0 16px !important;
    padding: 0 !important;
    background: transparent !important;
    border-bottom: none !important;

    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 10px;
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

  .close-btn {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    min-width: 34px;
    margin-left: 0;
  }

  .filters-backdrop {
    display: block;
    position: fixed;
    top: 118px;
    left: 0;
    right: 0;
    bottom: 0;
    background: var(--hd-overlay);
    z-index: 39;
    touch-action: none;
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
  width:18px;
  height:18px;
  margin-top:-7px;
}

.slider::-moz-range-thumb{
  width:18px;
  height:18px;
}
  .systems-content {
    padding-left: 12px;
    padding-right: 12px;
    box-sizing: border-box;
  }

  .systems-content .page-title {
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
  top: 118px;
  width: 88%;
  padding: 18px 16px 20px;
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
