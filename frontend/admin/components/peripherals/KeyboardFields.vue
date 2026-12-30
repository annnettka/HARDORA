<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== options ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const INSTALLMENTS_OPTIONS = ['3 платежі', '4 платежі', '6 платежів', '8 платежів', '10 платежів']

const BRAND_OPTIONS = [
  '2E', 'Asus', 'Aula', 'Dark Project', 'Gembird', 'REAL-EL', 'Terra', 'A4Tech',
  'Cougar', 'Acer', 'GameMax', 'Hator', 'HyperX', 'Logitech', 'Motospeed', 'Razer', 'Bloody'
]

const CONNECTION_OPTIONS = ['Дротовий', 'Бездротовий']

const KEY_TYPE_OPTIONS = [
  'Механічні',
  'Мембранні',
  'Мембранно-механічні',
  'Механіко-мембранні',
  'Оптичні',
  'Ножичні',
  'Оптико-механічні'
]

const FORM_FACTOR_OPTIONS = ['Компактна', 'Повногабаритна']

const BACKLIGHT_OPTIONS = ['Всі', 'Є', 'Немає']

const COLOR_OPTIONS = ['Білий', 'Чорний', 'Рожевий', 'Оранжевий', 'Сріблястий', 'Всі інші кольори']

/* ===== v-model ===== */

const props = defineProps<{
  modelValue: {
    promo: string[]
    installments: string[]
    brand: string
    connectionType: string
    keyType: string
    formFactor: string
    backlight: string
    color: string
  }
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: typeof props.modelValue): void
}>()

function emitUpdate(patch: Partial<typeof props.modelValue>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* локальні мульти-поля */
const promoSel = ref<string[]>(props.modelValue.promo || [])
const instSel = ref<string[]>(props.modelValue.installments || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

watch(
  instSel,
  v => emitUpdate({ installments: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== combo state ===== */

// promo
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)

// installments
const instOpen = ref(false)
const instQuery = ref('')
const instEl = ref<HTMLElement | null>(null)
const filteredInstOptions = makeFiltered(instQuery, INSTALLMENTS_OPTIONS)

// brand
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

// connection
const connOpen = ref(false)
const connQuery = ref('')
const connEl = ref<HTMLElement | null>(null)
const filteredConnOptions = makeFiltered(connQuery, CONNECTION_OPTIONS)

// key type
const keyOpen = ref(false)
const keyQuery = ref('')
const keyEl = ref<HTMLElement | null>(null)
const filteredKeyOptions = makeFiltered(keyQuery, KEY_TYPE_OPTIONS)

// form factor
const ffOpen = ref(false)
const ffQuery = ref('')
const ffEl = ref<HTMLElement | null>(null)
const filteredFfOptions = makeFiltered(ffQuery, FORM_FACTOR_OPTIONS)

// backlight
const blOpen = ref(false)
const blQuery = ref('')
const blEl = ref<HTMLElement | null>(null)
const filteredBlOptions = makeFiltered(blQuery, BACKLIGHT_OPTIONS)

// color
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColorOptions = makeFiltered(colorQuery, COLOR_OPTIONS)

/* ===== open / close / select ===== */

// promo (multi)
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

// installments (multi)
function openInst() { instOpen.value = true }
function closeInst() { instOpen.value = false; instQuery.value = '' }
function selectInst(v: string) { addOrRemove(instSel, v) }
function clearInst() { instSel.value = [] }

// brand
function openBrand() { brandOpen.value = true }
function closeBrand() { brandOpen.value = false; brandQuery.value = '' }
function chooseBrand(v: string) { emitUpdate({ brand: v }); closeBrand() }
function clearBrand() { emitUpdate({ brand: '' }) }

// connection
function openConn() { connOpen.value = true }
function closeConn() { connOpen.value = false; connQuery.value = '' }
function chooseConn(v: string) { emitUpdate({ connectionType: v }); closeConn() }
function clearConn() { emitUpdate({ connectionType: '' }) }

// key type
function openKey() { keyOpen.value = true }
function closeKey() { keyOpen.value = false; keyQuery.value = '' }
function chooseKey(v: string) { emitUpdate({ keyType: v }); closeKey() }
function clearKey() { emitUpdate({ keyType: '' }) }

// form factor
function openFf() { ffOpen.value = true }
function closeFf() { ffOpen.value = false; ffQuery.value = '' }
function chooseFf(v: string) { emitUpdate({ formFactor: v }); closeFf() }
function clearFf() { emitUpdate({ formFactor: '' }) }

// backlight
function openBl() { blOpen.value = true }
function closeBl() { blOpen.value = false; blQuery.value = '' }
function chooseBl(v: string) { emitUpdate({ backlight: v }); closeBl() }
function clearBl() { emitUpdate({ backlight: '' }) }

// color
function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { emitUpdate({ color: v }); closeColor() }
function clearColor() { emitUpdate({ color: '' }) }

/* click outside — як у миші */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: instOpen, element: instEl, query: instQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: connOpen, element: connEl, query: connQuery },
  { open: keyOpen, element: keyEl, query: keyQuery },
  { open: ffOpen, element: ffEl, query: ffQuery },
  { open: blOpen, element: blEl, query: blQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики клавіатури</div>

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

    <!-- Оплата частинами -->
    <div class="field">
      <label>Оплата частинами</label>
      <div class="combo" ref="instEl">
        <div class="combo-input-wrap">
          <div
            v-for="v in instSel"
            :key="v"
            class="chip small active"
            title="Прибрати"
            @click="removeOne(instSel, v)"
          >
            {{ v }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="instSel.length ? 'Додати…' : 'Почніть вводити…'"
            v-model="instQuery"
            @focus="openInst"
          />
          <button
            v-if="instSel.length"
            type="button"
            class="mini clear-mini"
            @click="clearInst"
          >
            Очистити
          </button>
        </div>
        <div v-show="instOpen" class="combo-list">
          <button
            v-for="opt in filteredInstOptions"
            :key="opt"
            type="button"
            class="combo-item"
            :class="{ selected: instSel.includes(opt) }"
            @click="selectInst(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredInstOptions.length === 0" class="combo-empty">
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
            v-if="props.modelValue.brand"
            class="chip small active"
            title="Скинути"
            @click="clearBrand"
          >
            {{ props.modelValue.brand }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.brand ? 'Змінити…' : 'Почніть вводити…'"
            v-model="brandQuery"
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

    <!-- Тип підключення -->
    <div class="field">
      <label>Тип підключення</label>
      <div class="combo" ref="connEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.connectionType"
            class="chip small active"
            title="Скинути"
            @click="clearConn"
          >
            {{ props.modelValue.connectionType }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.connectionType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="connQuery"
            @focus="openConn"
          />
        </div>
        <div v-show="connOpen" class="combo-list">
          <button
            v-for="opt in filteredConnOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseConn(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredConnOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Тип клавіш -->
    <div class="field">
      <label>Тип клавіш</label>
      <div class="combo" ref="keyEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.keyType"
            class="chip small active"
            title="Скинути"
            @click="clearKey"
          >
            {{ props.modelValue.keyType }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.keyType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="keyQuery"
            @focus="openKey"
          />
        </div>
        <div v-show="keyOpen" class="combo-list">
          <button
            v-for="opt in filteredKeyOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseKey(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredKeyOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Форм-фактор -->
    <div class="field">
      <label>Форм-фактор</label>
      <div class="combo" ref="ffEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.formFactor"
            class="chip small active"
            title="Скинути"
            @click="clearFf"
          >
            {{ props.modelValue.formFactor }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.formFactor ? 'Змінити…' : 'Почніть вводити…'"
            v-model="ffQuery"
            @focus="openFf"
          />
        </div>
        <div v-show="ffOpen" class="combo-list">
          <button
            v-for="opt in filteredFfOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseFf(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFfOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Підсвітка -->
    <div class="field">
      <label>Підсвітка</label>
      <div class="combo" ref="blEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.backlight"
            class="chip small active"
            title="Скинути"
            @click="clearBl"
          >
            {{ props.modelValue.backlight }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.backlight ? 'Змінити…' : 'Почніть вводити…'"
            v-model="blQuery"
            @focus="openBl"
          />
        </div>
        <div v-show="blOpen" class="combo-list">
          <button
            v-for="opt in filteredBlOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBl(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBlOptions.length === 0" class="combo-empty">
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
            v-if="props.modelValue.color"
            class="chip small active"
            title="Скинути"
            @click="clearColor"
          >
            {{ props.modelValue.color }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="props.modelValue.color ? 'Змінити…' : 'Почніть вводити…'"
            v-model="colorQuery"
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

/* копія стилів з MouseFields.vue */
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
