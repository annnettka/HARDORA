<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== options ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']

const BRAND_OPTIONS = ['ColorWay', 'Gembird', 'Prologix', 'REAL-EL']

const SOCKETS_OPTIONS = [
  '3',
  '4',
  '4 і 3 x USB',
  '4 і 4 x USB',
  '5',
  '5 і 4 x USB',
  '5 і 6 x USB',
  '6',
  '6 і 1 x USB і 1 x USB-C',
  '6 і 4 x USB',
  '8',
  '8 і 4 x USB'
]

const CABLE_LENGTH_OPTIONS = ['1.8 м', '2 м', '3 м', '4.5 м', '5 м']

const COLOR_OPTIONS = ['Чорний', 'Білий', 'Сірий']

/* ===== v-model ===== */

const props = defineProps<{
  modelValue: {
    promo: string[]
    brand: string
    sockets: string
    cableLength: string
    color: string
  }
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: typeof props.modelValue): void
}>()

function emitUpdate(patch: Partial<typeof props.modelValue>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* локальний стейт для мульти promo */

const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== combo state ===== */

// promo (multi)
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)

// brand
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

// sockets
const socketsOpen = ref(false)
const socketsQuery = ref('')
const socketsEl = ref<HTMLElement | null>(null)
const filteredSocketsOptions = makeFiltered(socketsQuery, SOCKETS_OPTIONS)

// cable length
const cableOpen = ref(false)
const cableQuery = ref('')
const cableEl = ref<HTMLElement | null>(null)
const filteredCableOptions = makeFiltered(cableQuery, CABLE_LENGTH_OPTIONS)

// color
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColorOptions = makeFiltered(colorQuery, COLOR_OPTIONS)

/* ===== open / close / select ===== */

// promo
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

// brand
function openBrand() { brandOpen.value = true }
function closeBrand() { brandOpen.value = false; brandQuery.value = '' }
function chooseBrand(v: string) { emitUpdate({ brand: v }); closeBrand() }
function clearBrand() { emitUpdate({ brand: '' }) }

// sockets
function openSockets() { socketsOpen.value = true }
function closeSockets() { socketsOpen.value = false; socketsQuery.value = '' }
function chooseSockets(v: string) { emitUpdate({ sockets: v }); closeSockets() }
function clearSockets() { emitUpdate({ sockets: '' }) }

// cable length
function openCable() { cableOpen.value = true }
function closeCable() { cableOpen.value = false; cableQuery.value = '' }
function chooseCable(v: string) { emitUpdate({ cableLength: v }); closeCable() }
function clearCable() { emitUpdate({ cableLength: '' }) }

// color
function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { emitUpdate({ color: v }); closeColor() }
function clearColor() { emitUpdate({ color: '' }) }

/* ===== click outside ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: socketsOpen, element: socketsEl, query: socketsQuery },
  { open: cableOpen, element: cableEl, query: cableQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики фільтра живлення</div>

    <!-- PROMO -->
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
            v-model="promoQuery"
            :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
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
            v-model="brandQuery"
            :placeholder="modelValue.brand ? 'Змінити…' : 'Почніть вводити…'"
            @focus="openBrand"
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

    <!-- SOCKETS -->
    <div class="field">
      <label>Кількість розеток</label>
      <div class="combo" ref="socketsEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.sockets"
            class="chip small active"
            title="Скинути"
            @click="clearSockets"
          >
            {{ modelValue.sockets }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            v-model="socketsQuery"
            :placeholder="modelValue.sockets ? 'Змінити…' : 'Почніть вводити…'"
            @focus="openSockets"
          />
        </div>
        <div v-show="socketsOpen" class="combo-list">
          <button
            v-for="opt in filteredSocketsOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseSockets(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredSocketsOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- CABLE LENGTH -->
    <div class="field">
      <label>Довжина кабеля</label>
      <div class="combo" ref="cableEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.cableLength"
            class="chip small active"
            title="Скинути"
            @click="clearCable"
          >
            {{ modelValue.cableLength }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            v-model="cableQuery"
            :placeholder="modelValue.cableLength ? 'Змінити…' : 'Почніть вводити…'"
            @focus="openCable"
          />
        </div>
        <div v-show="cableOpen" class="combo-list">
          <button
            v-for="opt in filteredCableOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCable(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCableOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- COLOR -->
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
            v-model="colorQuery"
            :placeholder="modelValue.color ? 'Змінити…' : 'Почніть вводити…'"
            @focus="openColor"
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

/* як в MouseFields / KeyboardFields */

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
