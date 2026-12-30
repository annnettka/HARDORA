<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type GpuForm = {
  promo: string[]
  brand: string
  vram: string
  memoryType: string
  busWidth: string
  vga: string
  dvi: string
  displayPort: string
}

const props = defineProps<{
  modelValue: GpuForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: GpuForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const BRAND_OPTIONS = ['Gigabyte', 'NVIDIA', 'ASUS']
const VRAM_OPTIONS = ['8ГБ', '12ГБ']
const MEMORY_TYPE_OPTIONS = ['GDDR6']
const BUS_WIDTH_OPTIONS = ['128біт', '192біт']
const YES_NO_OPTIONS = ['Є', 'Немає']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<GpuForm>) {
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

/* vram */
const vramOpen = ref(false)
const vramQuery = ref('')
const vramEl = ref<HTMLElement | null>(null)
const filteredVramOptions = makeFiltered(vramQuery, VRAM_OPTIONS)

/* memory type */
const memOpen = ref(false)
const memQuery = ref('')
const memEl = ref<HTMLElement | null>(null)
const filteredMemOptions = makeFiltered(memQuery, MEMORY_TYPE_OPTIONS)

/* bus width */
const busOpen = ref(false)
const busQuery = ref('')
const busEl = ref<HTMLElement | null>(null)
const filteredBusOptions = makeFiltered(busQuery, BUS_WIDTH_OPTIONS)

/* vga */
const vgaOpen = ref(false)
const vgaQuery = ref('')
const vgaEl = ref<HTMLElement | null>(null)
const filteredVgaOptions = makeFiltered(vgaQuery, YES_NO_OPTIONS)

/* dvi */
const dviOpen = ref(false)
const dviQuery = ref('')
const dviEl = ref<HTMLElement | null>(null)
const filteredDviOptions = makeFiltered(dviQuery, YES_NO_OPTIONS)

/* display port */
const dpOpen = ref(false)
const dpQuery = ref('')
const dpEl = ref<HTMLElement | null>(null)
const filteredDpOptions = makeFiltered(dpQuery, YES_NO_OPTIONS)

/* ===== open / close / select ===== */

/* promo (multi) */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* single helpers */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseVram(v: string) { emitUpdate({ vram: v }); vramOpen.value = false; vramQuery.value = '' }
function clearVram() { emitUpdate({ vram: '' }) }

function chooseMem(v: string) { emitUpdate({ memoryType: v }); memOpen.value = false; memQuery.value = '' }
function clearMem() { emitUpdate({ memoryType: '' }) }

function chooseBus(v: string) { emitUpdate({ busWidth: v }); busOpen.value = false; busQuery.value = '' }
function clearBus() { emitUpdate({ busWidth: '' }) }

function chooseVga(v: string) { emitUpdate({ vga: v }); vgaOpen.value = false; vgaQuery.value = '' }
function clearVga() { emitUpdate({ vga: '' }) }

function chooseDvi(v: string) { emitUpdate({ dvi: v }); dviOpen.value = false; dviQuery.value = '' }
function clearDvi() { emitUpdate({ dvi: '' }) }

function chooseDp(v: string) { emitUpdate({ displayPort: v }); dpOpen.value = false; dpQuery.value = '' }
function clearDp() { emitUpdate({ displayPort: '' }) }

/* ===== click outside (як у MouseFields/CpuFields) ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: vramOpen, element: vramEl, query: vramQuery },
  { open: memOpen, element: memEl, query: memQuery },
  { open: busOpen, element: busEl, query: busQuery },
  { open: vgaOpen, element: vgaEl, query: vgaQuery },
  { open: dviOpen, element: dviEl, query: dviQuery },
  { open: dpOpen, element: dpEl, query: dpQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики відеокарти</div>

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

    <!-- Об'єм відеопам'яті -->
    <div class="field">
      <label>Об'єм відеопам'яті</label>
      <div class="combo" ref="vramEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.vram"
            class="chip small active"
            title="Скинути"
            @click="clearVram"
          >
            {{ modelValue.vram }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.vram ? 'Змінити…' : 'Почніть вводити…'"
            v-model="vramQuery"
            @focus="vramOpen = true"
          />
        </div>
        <div v-show="vramOpen" class="combo-list">
          <button
            v-for="opt in filteredVramOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseVram(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredVramOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Тип пам'яті -->
    <div class="field">
      <label>Тип пам'яті</label>
      <div class="combo" ref="memEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.memoryType"
            class="chip small active"
            title="Скинути"
            @click="clearMem"
          >
            {{ modelValue.memoryType }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.memoryType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="memQuery"
            @focus="memOpen = true"
          />
        </div>
        <div v-show="memOpen" class="combo-list">
          <button
            v-for="opt in filteredMemOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseMem(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredMemOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Розрядність шини -->
    <div class="field">
      <label>Розрядність шини</label>
      <div class="combo" ref="busEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.busWidth"
            class="chip small active"
            title="Скинути"
            @click="clearBus"
          >
            {{ modelValue.busWidth }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.busWidth ? 'Змінити…' : 'Почніть вводити…'"
            v-model="busQuery"
            @focus="busOpen = true"
          />
        </div>
        <div v-show="busOpen" class="combo-list">
          <button
            v-for="opt in filteredBusOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBus(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBusOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- VGA -->
    <div class="field">
      <label>VGA</label>
      <div class="combo" ref="vgaEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.vga"
            class="chip small active"
            title="Скинути"
            @click="clearVga"
          >
            {{ modelValue.vga }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.vga ? 'Змінити…' : 'Почніть вводити…'"
            v-model="vgaQuery"
            @focus="vgaOpen = true"
          />
        </div>
        <div v-show="vgaOpen" class="combo-list">
          <button
            v-for="opt in filteredVgaOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseVga(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredVgaOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- DVI -->
    <div class="field">
      <label>DVI</label>
      <div class="combo" ref="dviEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.dvi"
            class="chip small active"
            title="Скинути"
            @click="clearDvi"
          >
            {{ modelValue.dvi }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.dvi ? 'Змінити…' : 'Почніть вводити…'"
            v-model="dviQuery"
            @focus="dviOpen = true"
          />
        </div>
        <div v-show="dviOpen" class="combo-list">
          <button
            v-for="opt in filteredDviOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseDvi(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredDviOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Display Port -->
    <div class="field">
      <label>Display Port</label>
      <div class="combo" ref="dpEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.displayPort"
            class="chip small active"
            title="Скинути"
            @click="clearDp"
          >
            {{ modelValue.displayPort }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.displayPort ? 'Змінити…' : 'Почніть вводити…'"
            v-model="dpQuery"
            @focus="dpOpen = true"
          />
        </div>
        <div v-show="dpOpen" class="combo-list">
          <button
            v-for="opt in filteredDpOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseDp(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredDpOptions.length === 0" class="combo-empty">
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
