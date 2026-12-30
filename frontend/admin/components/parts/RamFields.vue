<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type RamForm = {
  promo: string[]
  brand: string
  capacity: string
  type: string
  frequency: string
  color: string
  lighting: string
}

const props = defineProps<{
  modelValue: RamForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: RamForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const BRAND_OPTIONS = ['APACER', 'CORSAIR', 'Crucial', 'G.Skill', 'Kingston', 'TEAM']
const SIZE_OPTIONS = ['8ГБ', '16ГБ', '32ГБ']
const TYPE_OPTIONS = ['DDR4', 'DDR5']
const FREQ_OPTIONS = [
  '2666МГц',
  '3000МГц',
  '3200МГц',
  '3600МГц',
  '4800МГц',
  '5200МГц',
  '6000МГц',
  '7200МГц'
]
const COLOR_OPTIONS = ['Чорний', 'Білий', 'Червоний', 'Всі інші кольори']
const RGB_OPTIONS = ['Є', 'Немає']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<RamForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi promo */

const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== стан комбів ===== */

/* promo */
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

/* size */
const sizeOpen = ref(false)
const sizeQuery = ref('')
const sizeEl = ref<HTMLElement | null>(null)
const filteredSizeOptions = makeFiltered(sizeQuery, SIZE_OPTIONS)

/* type */
const typeOpen = ref(false)
const typeQuery = ref('')
const typeEl = ref<HTMLElement | null>(null)
const filteredTypeOptions = makeFiltered(typeQuery, TYPE_OPTIONS)

/* freq */
const freqOpen = ref(false)
const freqQuery = ref('')
const freqEl = ref<HTMLElement | null>(null)
const filteredFreqOptions = makeFiltered(freqQuery, FREQ_OPTIONS)

/* color */
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColorOptions = makeFiltered(colorQuery, COLOR_OPTIONS)

/* rgb */
const rgbOpen = ref(false)
const rgbQuery = ref('')
const rgbEl = ref<HTMLElement | null>(null)
const filteredRgbOptions = makeFiltered(rgbQuery, RGB_OPTIONS)

/* ===== open / close / select ===== */

/* promo (multi) */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* single helpers */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseSize(v: string) { emitUpdate({ capacity: v }); sizeOpen.value = false; sizeQuery.value = '' }
function clearSize() { emitUpdate({ capacity: '' }) }

function chooseType(v: string) { emitUpdate({ type: v }); typeOpen.value = false; typeQuery.value = '' }
function clearType() { emitUpdate({ type: '' }) }

function chooseFreq(v: string) { emitUpdate({ frequency: v }); freqOpen.value = false; freqQuery.value = '' }
function clearFreq() { emitUpdate({ frequency: '' }) }

function chooseColor(v: string) { emitUpdate({ color: v }); colorOpen.value = false; colorQuery.value = '' }
function clearColor() { emitUpdate({ color: '' }) }

function chooseRgb(v: string) { emitUpdate({ lighting: v }); rgbOpen.value = false; rgbQuery.value = '' }
function clearRgb() { emitUpdate({ lighting: '' }) }

/* ===== click outside ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: sizeOpen, element: sizeEl, query: sizeQuery },
  { open: typeOpen, element: typeEl, query: typeQuery },
  { open: freqOpen, element: freqEl, query: freqQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
  { open: rgbOpen, element: rgbEl, query: rgbQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики оперативної памʼяті</div>

    <!-- Цікаві пропозиції -->
    <div class="field">
      <label>Цікаві пропозиції</label>
      <div class="combo" ref="promoEl">
        <div class="combo-input-wrap">
          <div
            v-for="v in promoSel"
            :key="v"
            class="chip small active"
            title="Прибрати"
            @click="removeOne(promoSel, v)"
          >
            {{ v }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
            v-model="promoQuery"
            @focus="openPromo"
          />
          <button
            v-if="promoSel.length"
            type="button"
            class="mini clear-mini"
            @click="clearPromo"
          >
            Очистити
          </button>
        </div>
        <div v-show="promoOpen" class="combo-list">
          <button
            v-for="opt in filteredPromoOptions"
            :key="opt"
            type="button"
            class="combo-item"
            :class="{ selected: promoSel.includes(opt) }"
            @click="selectPromo(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPromoOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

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

    <!-- Обʼєм памʼяті -->
    <div class="field">
      <label>Обʼєм памʼяті</label>
      <div class="combo" ref="sizeEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.capacity"
            class="chip small active"
            title="Скинути"
            @click="clearSize"
          >
            {{ modelValue.capacity }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.capacity ? 'Змінити…' : 'Почніть вводити…'"
            v-model="sizeQuery"
            @focus="sizeOpen = true"
          />
        </div>
        <div v-show="sizeOpen" class="combo-list">
          <button
            v-for="opt in filteredSizeOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseSize(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredSizeOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Тип памʼяті -->
    <div class="field">
      <label>Тип памʼяті</label>
      <div class="combo" ref="typeEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.type"
            class="chip small active"
            title="Скинути"
            @click="clearType"
          >
            {{ modelValue.type }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.type ? 'Змінити…' : 'Почніть вводити…'"
            v-model="typeQuery"
            @focus="typeOpen = true"
          />
        </div>
        <div v-show="typeOpen" class="combo-list">
          <button
            v-for="opt in filteredTypeOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseType(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredTypeOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Тактова частота -->
    <div class="field">
      <label>Тактова частота</label>
      <div class="combo" ref="freqEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.frequency"
            class="chip small active"
            title="Скинути"
            @click="clearFreq"
          >
            {{ modelValue.frequency }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.frequency ? 'Змінити…' : 'Почніть вводити…'"
            v-model="freqQuery"
            @focus="freqOpen = true"
          />
        </div>
        <div v-show="freqOpen" class="combo-list">
          <button
            v-for="opt in filteredFreqOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseFreq(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFreqOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Колір -->
    <div class="field">
      <label>Колір</label>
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
            v-for="opt in filteredColorOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseColor(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredColorOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Підсвітка -->
    <div class="field">
      <label>Підсвітка</label>
      <div class="combo" ref="rgbEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.lighting"
            class="chip small active"
            title="Скинути"
            @click="clearRgb"
          >
            {{ modelValue.lighting }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.lighting ? 'Змінити…' : 'Почніть вводити…'"
            v-model="rgbQuery"
            @focus="rgbOpen = true"
          />
        </div>
        <div v-show="rgbOpen" class="combo-list">
          <button
            v-for="opt in filteredRgbOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRgb(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRgbOptions.length === 0" class="combo-empty">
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

/* така ж стилістика, як у MouseFields/CpuFields */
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
