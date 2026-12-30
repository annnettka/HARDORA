<script setup lang="ts">
import { useEditorCombos, makeFiltered } from '../../features/products/editorControls'

import { ref } from 'vue'

/* ===== тип моделі ===== */

type CaseForm = {
  brand: string
  mbFormFactor: string
  sidePanelMaterial: string
  color: string
  psuPosition: string
}

const props = defineProps<{
  modelValue: CaseForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: CaseForm): void
}>()

/* ===== опції ===== */

const BRAND_OPTIONS = ['ASUS', 'GameMax', 'Deepcool', 'FrimeCom', 'MSI']
const MB_FORM_OPTIONS = [
  'ATX',
  'ATX/MicroATX/Mini-ITX',
  'MicroATX',
  'MicroATX/Mini-ITX'
]
const SIDE_OPTIONS = ['Скло']
const COLOR_OPTIONS = ['Білий', 'Чорний', 'Всі інші кольори']
const PSU_OPTIONS = ['Знизу', 'Зверху']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<CaseForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* ===== helpers ===== */

/* ===== combo states ===== */

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrand = makeFiltered(brandQuery, BRAND_OPTIONS)

/* mb form */
const mbOpen = ref(false)
const mbQuery = ref('')
const mbEl = ref<HTMLElement | null>(null)
const filteredMb = makeFiltered(mbQuery, MB_FORM_OPTIONS)

/* side */
const sideOpen = ref(false)
const sideQuery = ref('')
const sideEl = ref<HTMLElement | null>(null)
const filteredSide = makeFiltered(sideQuery, SIDE_OPTIONS)

/* color */
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColor = makeFiltered(colorQuery, COLOR_OPTIONS)

/* psu */
const psuOpen = ref(false)
const psuQuery = ref('')
const psuEl = ref<HTMLElement | null>(null)
const filteredPsu = makeFiltered(psuQuery, PSU_OPTIONS)

/* ===== choose / clear ===== */

function chooseBrand(v: string) {
  emitUpdate({ brand: v })
  brandOpen.value = false
  brandQuery.value = ''
}
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseMb(v: string) {
  emitUpdate({ mbFormFactor: v })
  mbOpen.value = false
  mbQuery.value = ''
}
function clearMb() { emitUpdate({ mbFormFactor: '' }) }

function chooseSide(v: string) {
  emitUpdate({ sidePanelMaterial: v })
  sideOpen.value = false
  sideQuery.value = ''
}
function clearSide() { emitUpdate({ sidePanelMaterial: '' }) }

function chooseColor(v: string) {
  emitUpdate({ color: v })
  colorOpen.value = false
  colorQuery.value = ''
}
function clearColor() { emitUpdate({ color: '' }) }

function choosePsu(v: string) {
  emitUpdate({ psuPosition: v })
  psuOpen.value = false
  psuQuery.value = ''
}
function clearPsu() { emitUpdate({ psuPosition: '' }) }

/* ===== click outside ===== */

useEditorCombos([
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: mbOpen, element: mbEl, query: mbQuery },
  { open: sideOpen, element: sideEl, query: sideQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
  { open: psuOpen, element: psuEl, query: psuQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики корпусу</div>

    <!-- BRAND -->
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
            v-for="opt in filteredBrand"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBrand(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBrand.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- MB FORM FACTOR -->
    <div class="field">
      <label>Форм-фактор материнської плати</label>
      <div class="combo" ref="mbEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.mbFormFactor"
            class="chip small active"
            title="Скинути"
            @click="clearMb"
          >
            {{ modelValue.mbFormFactor }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.mbFormFactor ? 'Змінити…' : 'Почніть вводити…'"
            v-model="mbQuery"
            @focus="mbOpen = true"
          />
        </div>

        <div v-show="mbOpen" class="combo-list">
          <button
            v-for="opt in filteredMb"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseMb(opt)"
          >
            {{ opt }}
          </button>

          <div v-if="filteredMb.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- SIDE MATERIAL -->
    <div class="field">
      <label>Матеріал боковини</label>
      <div class="combo" ref="sideEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.sidePanelMaterial"
            class="chip small active"
            title="Скинути"
            @click="clearSide"
          >
            {{ modelValue.sidePanelMaterial }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.sidePanelMaterial ? 'Змінити…' : 'Почніть вводити…'"
            v-model="sideQuery"
            @focus="sideOpen = true"
          />
        </div>

        <div v-show="sideOpen" class="combo-list">
          <button
            v-for="opt in filteredSide"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseSide(opt)"
          >
            {{ opt }}
          </button>

          <div v-if="filteredSide.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- COLOR -->
    <div class="field">
      <label>Колір корпусу</label>
      <div class="combo" ref="colorEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.color"
            class="chip small active"
            title="Скинути"
            @click="clearColor"
          >
            {{ modelValue.color }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.color ? 'Змінити…' : 'Почніть вводити…'"
            v-model="colorQuery"
            @focus="colorOpen = true"
          />
        </div>

        <div v-show="colorOpen" class="combo-list">
          <button
            v-for="opt in filteredColor"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseColor(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredColor.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- PSU POSITION -->
    <div class="field">
      <label>Розташування блока живлення</label>
      <div class="combo" ref="psuEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.psuPosition"
            class="chip small active"
            title="Скинути"
            @click="clearPsu"
          >
            {{ modelValue.psuPosition }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.psuPosition ? 'Змінити…' : 'Почніть вводити…'"
            v-model="psuQuery"
            @focus="psuOpen = true"
          />
        </div>

        <div v-show="psuOpen" class="combo-list">
          <button
            v-for="opt in filteredPsu"
            :key="opt"
            type="button"
            class="combo-item"
            @click="choosePsu(opt)"
          >
            {{ opt }}
          </button>

          <div v-if="filteredPsu.length === 0" class="combo-empty">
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

/* стилістика з MouseFields / CpuFields / SSD / HDD / PSU / Cooler / RAM */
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
.combo-item + .combo-item { margin-top: 6px; }
.combo-item:hover {
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
  color: var(--hd-success);
}
.combo-empty {
  opacity: 0.7;
  font-size: 12px;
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
  font-size: 12px;
  border-radius: 8px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: transparent;
  color: var(--hd-text);
  margin-left: auto;
}
</style>
