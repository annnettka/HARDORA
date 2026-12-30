<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type SsdForm = {
  promo: string[]
  brand: string
  writeSpeed: string
  readSpeed: string
  capacity: string
  flashType: string
  formFactor: string
}

const props = defineProps<{
  modelValue: SsdForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: SsdForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо']
const BRAND_OPTIONS = ['Crucial', 'Kingston', 'Samsung', 'WD']
const WRITE_OPTIONS = [
  '440 МБ/сек',
  '500 МБ/сек',
  '530 МБ/сек',
  '3900 МБ/сек',
  '6000 МБ/сек',
  '6900 МБ/сек'
]
const READ_OPTIONS = [
  '540 МБ/сек',
  '555 МБ/сек',
  '560 МБ/сек',
  '7000 МБ/сек',
  '7450 МБ/сек'
]
const CAPACITY_OPTIONS = ['1 ТБ', '2 ТБ', '240 ГБ', '250 ГБ', '512 ГБ']
const FLASH_OPTIONS = ['3D TLC', 'MLC']
const FORM_OPTIONS = ['2.5"', 'M.2 2280']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<SsdForm>) {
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

/* write speed */
const wsOpen = ref(false)
const wsQuery = ref('')
const wsEl = ref<HTMLElement | null>(null)
const filteredWsOptions = makeFiltered(wsQuery, WRITE_OPTIONS)

/* read speed */
const rsOpen = ref(false)
const rsQuery = ref('')
const rsEl = ref<HTMLElement | null>(null)
const filteredRsOptions = makeFiltered(rsQuery, READ_OPTIONS)

/* capacity */
const capOpen = ref(false)
const capQuery = ref('')
const capEl = ref<HTMLElement | null>(null)
const filteredCapOptions = makeFiltered(capQuery, CAPACITY_OPTIONS)

/* flash type */
const fltOpen = ref(false)
const fltQuery = ref('')
const fltEl = ref<HTMLElement | null>(null)
const filteredFltOptions = makeFiltered(fltQuery, FLASH_OPTIONS)

/* form factor */
const formOpen = ref(false)
const formQuery = ref('')
const formEl = ref<HTMLElement | null>(null)
const filteredFormOptions = makeFiltered(formQuery, FORM_OPTIONS)

/* ===== open / close / select ===== */

/* promo (multi) */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* single helpers */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseWs(v: string) { emitUpdate({ writeSpeed: v }); wsOpen.value = false; wsQuery.value = '' }
function clearWs() { emitUpdate({ writeSpeed: '' }) }

function chooseRs(v: string) { emitUpdate({ readSpeed: v }); rsOpen.value = false; rsQuery.value = '' }
function clearRs() { emitUpdate({ readSpeed: '' }) }

function chooseCap(v: string) { emitUpdate({ capacity: v }); capOpen.value = false; capQuery.value = '' }
function clearCap() { emitUpdate({ capacity: '' }) }

function chooseFlt(v: string) { emitUpdate({ flashType: v }); fltOpen.value = false; fltQuery.value = '' }
function clearFlt() { emitUpdate({ flashType: '' }) }

function chooseForm(v: string) { emitUpdate({ formFactor: v }); formOpen.value = false; formQuery.value = '' }
function clearForm() { emitUpdate({ formFactor: '' }) }

/* ===== click outside ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: wsOpen, element: wsEl, query: wsQuery },
  { open: rsOpen, element: rsEl, query: rsQuery },
  { open: capOpen, element: capEl, query: capQuery },
  { open: fltOpen, element: fltEl, query: fltQuery },
  { open: formOpen, element: formEl, query: formQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики SSD накопичувача</div>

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

    <!-- Максимальна швидкість запису -->
    <div class="field">
      <label>Максимальна швидкість запису</label>
      <div class="combo" ref="wsEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.writeSpeed"
            class="chip small active"
            title="Скинути"
            @click="clearWs"
          >
            {{ modelValue.writeSpeed }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.writeSpeed ? 'Змінити…' : 'Почніть вводити…'"
            v-model="wsQuery"
            @focus="wsOpen = true"
          />
        </div>
        <div v-show="wsOpen" class="combo-list">
          <button
            v-for="opt in filteredWsOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseWs(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredWsOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Максимальна швидкість читання -->
    <div class="field">
      <label>Максимальна швидкість читання</label>
      <div class="combo" ref="rsEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.readSpeed"
            class="chip small active"
            title="Скинути"
            @click="clearRs"
          >
            {{ modelValue.readSpeed }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.readSpeed ? 'Змінити…' : 'Почніть вводити…'"
            v-model="rsQuery"
            @focus="rsOpen = true"
          />
        </div>
        <div v-show="rsOpen" class="combo-list">
          <button
            v-for="opt in filteredRsOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRs(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRsOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Обсяг -->
    <div class="field">
      <label>Обсяг</label>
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

    <!-- Тип флеш-пам'яті -->
    <div class="field">
      <label>Тип флеш-пам'яті</label>
      <div class="combo" ref="fltEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.flashType"
            class="chip small active"
            title="Скинути"
            @click="clearFlt"
          >
            {{ modelValue.flashType }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.flashType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="fltQuery"
            @focus="fltOpen = true"
          />
        </div>
        <div v-show="fltOpen" class="combo-list">
          <button
            v-for="opt in filteredFltOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseFlt(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFltOptions.length === 0" class="combo-empty">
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
