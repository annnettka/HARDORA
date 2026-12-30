<script setup lang="ts">
import { useEditorCombos, makeFiltered } from '../../features/products/editorControls'

import { ref } from 'vue'

/* ===== тип моделі ===== */

type HddForm = {
  brand: string
  capacity: string
  formFactor: string
  rpm: string
  cache: string
}

const props = defineProps<{
  modelValue: HddForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: HddForm): void
}>()

/* ===== опції ===== */

const BRAND_OPTIONS = ['Seagate', 'WD', 'Kingston']
const CAPACITY_OPTIONS = ['2000', '4000', '8000', '18000']
const FORM_OPTIONS = ['3.5"']
const RPM_OPTIONS = ['5400', '7200']
const CACHE_OPTIONS = ['256']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<HddForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* ===== helpers ===== */

/* ===== стан комбів ===== */

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

/* capacity */
const capOpen = ref(false)
const capQuery = ref('')
const capEl = ref<HTMLElement | null>(null)
const filteredCapOptions = makeFiltered(capQuery, CAPACITY_OPTIONS)

/* form factor */
const formOpen = ref(false)
const formQuery = ref('')
const formEl = ref<HTMLElement | null>(null)
const filteredFormOptions = makeFiltered(formQuery, FORM_OPTIONS)

/* rpm */
const rpmOpen = ref(false)
const rpmQuery = ref('')
const rpmEl = ref<HTMLElement | null>(null)
const filteredRpmOptions = makeFiltered(rpmQuery, RPM_OPTIONS)

/* cache */
const cacheOpen = ref(false)
const cacheQuery = ref('')
const cacheEl = ref<HTMLElement | null>(null)
const filteredCacheOptions = makeFiltered(cacheQuery, CACHE_OPTIONS)

/* ===== choose / clear ===== */

function chooseBrand(v: string) {
  emitUpdate({ brand: v })
  brandOpen.value = false
  brandQuery.value = ''
}
function clearBrand() {
  emitUpdate({ brand: '' })
}

function chooseCap(v: string) {
  emitUpdate({ capacity: v })
  capOpen.value = false
  capQuery.value = ''
}
function clearCap() {
  emitUpdate({ capacity: '' })
}

function chooseForm(v: string) {
  emitUpdate({ formFactor: v })
  formOpen.value = false
  formQuery.value = ''
}
function clearForm() {
  emitUpdate({ formFactor: '' })
}

function chooseRpm(v: string) {
  emitUpdate({ rpm: v })
  rpmOpen.value = false
  rpmQuery.value = ''
}
function clearRpm() {
  emitUpdate({ rpm: '' })
}

function chooseCache(v: string) {
  emitUpdate({ cache: v })
  cacheOpen.value = false
  cacheQuery.value = ''
}
function clearCache() {
  emitUpdate({ cache: '' })
}

/* ===== click outside ===== */

useEditorCombos([
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: capOpen, element: capEl, query: capQuery },
  { open: formOpen, element: formEl, query: formQuery },
  { open: rpmOpen, element: rpmEl, query: rpmQuery },
  { open: cacheOpen, element: cacheEl, query: cacheQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики жорсткого диска</div>

    <!-- Виробник -->
    <div class="field">
      <label>Виробник</label>
      <div class="combo" ref="brandEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.brand"
            class="chip small active"
            title="Скинути"
            @click="clearBrand"
          >
            {{ modelValue.brand }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.brand ? 'Змінити…' : 'Почніть вводити…'"
            v-model="brandQuery"
            @focus="brandOpen = true"
          />
        </div>
        <div v-show="brandOpen" class="combo-list">
          <button
            v-for="opt in filteredBrandOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBrand(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBrandOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Обсяг -->
    <div class="field">
      <label>Обсяг (ГБ)</label>
      <div class="combo" ref="capEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.capacity"
            class="chip small active"
            title="Скинути"
            @click="clearCap"
          >
            {{ modelValue.capacity }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.capacity ? 'Змінити…' : 'Почніть вводити…'"
            v-model="capQuery"
            @focus="capOpen = true"
          />
        </div>
        <div v-show="capOpen" class="combo-list">
          <button
            v-for="opt in filteredCapOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCap(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCapOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Форм-фактор -->
    <div class="field">
      <label>Форм-фактор</label>
      <div class="combo" ref="formEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.formFactor"
            class="chip small active"
            title="Скинути"
            @click="clearForm"
          >
            {{ modelValue.formFactor }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.formFactor ? 'Змінити…' : 'Почніть вводити…'"
            v-model="formQuery"
            @focus="formOpen = true"
          />
        </div>
        <div v-show="formOpen" class="combo-list">
          <button
            v-for="opt in filteredFormOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseForm(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFormOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Швидкість обертання шпинделя -->
    <div class="field">
      <label>Швидкість обертання шпинделя (RPM)</label>
      <div class="combo" ref="rpmEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.rpm"
            class="chip small active"
            title="Скинути"
            @click="clearRpm"
          >
            {{ modelValue.rpm }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.rpm ? 'Змінити…' : 'Почніть вводити…'"
            v-model="rpmQuery"
            @focus="rpmOpen = true"
          />
        </div>
        <div v-show="rpmOpen" class="combo-list">
          <button
            v-for="opt in filteredRpmOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRpm(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRpmOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Буфер -->
    <div class="field">
      <label>Буфер (МБ)</label>
      <div class="combo" ref="cacheEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.cache"
            class="chip small active"
            title="Скинути"
            @click="clearCache"
          >
            {{ modelValue.cache }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.cache ? 'Змінити…' : 'Почніть вводити…'"
            v-model="cacheQuery"
            @focus="cacheOpen = true"
          />
        </div>
        <div v-show="cacheOpen" class="combo-list">
          <button
            v-for="opt in filteredCacheOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCache(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCacheOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.section {
  margin: 18px 0 8px;
}
.section-title {
  margin-bottom: 8px;
  font-weight:600;
}

/* така ж стилістика, як у MouseFields/CpuFields/SSD/PsuFields */
.field {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 12px;
}
label {
  opacity: 0.85;
  font-size: 13px;
}

.combo {
  position: relative;
}
.combo-input-wrap {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 10px;
  padding: 8px;
}
.combo-input {
  flex: 1;
  min-width: 160px;
  border: none;
  outline: none;
  background: transparent;
  color: var(--hd-text);
  height: 28px;
}
.combo-list {
  position: absolute;
  left: 0;
  right: 0;
  top: calc(100% + 6px);
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  border-radius: 10px;
  padding: 6px;
  z-index: 10;
  max-height: 220px;
  overflow: auto;
  box-shadow: 0 10px 24px rgba(var(--hd-shadow-rgb), 0.090);
}
.combo-item {
  width: 100%;
  text-align: left;
  background: transparent;
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 8px;
  padding: 8px 10px;
  cursor: pointer;
}
.combo-item + .combo-item {
  margin-top: 6px;
}
.combo-item:hover {
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
  color: var(--hd-success);
}
.combo-item.selected {
  border-color: rgba(var(--hd-accent-rgb), 0.8);
  background: rgba(var(--hd-accent-rgb), 0.15);
}
.combo-empty {
  font-size: 12px;
  opacity: 0.7;
  padding: 4px 6px;
}

.chip {
  border: 1px solid rgba(var(--hd-ink-rgb), 0.1);
  background: transparent;
  color: var(--hd-text);
  border-radius: 999px;
  padding: 8px 12px;
  cursor: pointer;
}
.chip.small {
  font-size: 12px;
  padding: 4px 8px;
}
.chip.active {
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
  color: var(--hd-success);
}

.mini.clear-mini {
  padding: 6px 10px;
  border-radius: 8px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: transparent;
  color: var(--hd-text);
  font-size: 12px;
  margin-left: auto;
}
</style>
