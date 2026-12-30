<script setup lang="ts">
import { useEditorCombos, makeFiltered } from '../../features/products/editorControls'

import { ref } from 'vue'

/* ===== тип моделі ===== */

type FanForm = {
  brand: string
  lighting: string
  fanDiameter: string
  maxRpm: string
  powerConnector: string
  bearingType: string
}

const props = defineProps<{
  modelValue: FanForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: FanForm): void
}>()

/* ===== опції ===== */

const BRAND_OPTIONS = ['Deepcool', 'ID-Cooling', 'GameMax']
const LIGHTING_OPTIONS = ['Є', 'Немає']
const DIAMETER_OPTIONS = ['80 мм', '92 мм', '120 мм']
const RPM_OPTIONS = ['1250', '1500', '1800', '2000']
const POWER_OPTIONS = ['3-pin', '4-pin']
const BEARING_OPTIONS = ['Гідравлічний', 'Гідродинамічний']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<FanForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* ===== helpers ===== */

/* ===== combo states ===== */

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrand = makeFiltered(brandQuery, BRAND_OPTIONS)

/* lighting */
const lightOpen = ref(false)
const lightQuery = ref('')
const lightEl = ref<HTMLElement | null>(null)
const filteredLight = makeFiltered(lightQuery, LIGHTING_OPTIONS)

/* diameter */
const diamOpen = ref(false)
const diamQuery = ref('')
const diamEl = ref<HTMLElement | null>(null)
const filteredDiam = makeFiltered(diamQuery, DIAMETER_OPTIONS)

/* rpm */
const rpmOpen = ref(false)
const rpmQuery = ref('')
const rpmEl = ref<HTMLElement | null>(null)
const filteredRpm = makeFiltered(rpmQuery, RPM_OPTIONS)

/* power */
const powerOpen = ref(false)
const powerQuery = ref('')
const powerEl = ref<HTMLElement | null>(null)
const filteredPower = makeFiltered(powerQuery, POWER_OPTIONS)

/* bearing */
const bearingOpen = ref(false)
const bearingQuery = ref('')
const bearingEl = ref<HTMLElement | null>(null)
const filteredBearing = makeFiltered(bearingQuery, BEARING_OPTIONS)

/* ===== choose / clear ===== */

function chooseBrand(v: string) {
  emitUpdate({ brand: v })
  brandOpen.value = false
  brandQuery.value = ''
}
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseLight(v: string) {
  emitUpdate({ lighting: v })
  lightOpen.value = false
  lightQuery.value = ''
}
function clearLight() { emitUpdate({ lighting: '' }) }

function chooseDiam(v: string) {
  emitUpdate({ fanDiameter: v })
  diamOpen.value = false
  diamQuery.value = ''
}
function clearDiam() { emitUpdate({ fanDiameter: '' }) }

function chooseRpm(v: string) {
  emitUpdate({ maxRpm: v })
  rpmOpen.value = false
  rpmQuery.value = ''
}
function clearRpm() { emitUpdate({ maxRpm: '' }) }

function choosePower(v: string) {
  emitUpdate({ powerConnector: v })
  powerOpen.value = false
  powerQuery.value = ''
}
function clearPower() { emitUpdate({ powerConnector: '' }) }

function chooseBearing(v: string) {
  emitUpdate({ bearingType: v })
  bearingOpen.value = false
  bearingQuery.value = ''
}
function clearBearing() { emitUpdate({ bearingType: '' }) }

/* ===== click outside (як у CpuFields / MouseFields) ===== */

useEditorCombos([
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: lightOpen, element: lightEl, query: lightQuery },
  { open: diamOpen, element: diamEl, query: diamQuery },
  { open: rpmOpen, element: rpmEl, query: rpmQuery },
  { open: powerOpen, element: powerEl, query: powerQuery },
  { open: bearingOpen, element: bearingEl, query: bearingQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики вентилятора</div>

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

    <!-- LIGHTING -->
    <div class="field">
      <label>Наявність підсвітки</label>
      <div class="combo" ref="lightEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.lighting"
            class="chip small active"
            title="Скинути"
            @click="clearLight"
          >
            {{ modelValue.lighting }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.lighting ? 'Змінити…' : 'Почніть вводити…'"
            v-model="lightQuery"
            @focus="lightOpen = true"
          />
        </div>

        <div v-show="lightOpen" class="combo-list">
          <button
            v-for="opt in filteredLight"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseLight(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredLight.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- DIAMETER -->
    <div class="field">
      <label>Діаметр вентилятора</label>
      <div class="combo" ref="diamEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.fanDiameter"
            class="chip small active"
            title="Скинути"
            @click="clearDiam"
          >
            {{ modelValue.fanDiameter }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.fanDiameter ? 'Змінити…' : 'Почніть вводити…'"
            v-model="diamQuery"
            @focus="diamOpen = true"
          />
        </div>

        <div v-show="diamOpen" class="combo-list">
          <button
            v-for="opt in filteredDiam"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseDiam(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredDiam.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- MAX RPM -->
    <div class="field">
      <label>Максимальні оберти</label>
      <div class="combo" ref="rpmEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.maxRpm"
            class="chip small active"
            title="Скинути"
            @click="clearRpm"
          >
            {{ modelValue.maxRpm }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.maxRpm ? 'Змінити…' : 'Почніть вводити…'"
            v-model="rpmQuery"
            @focus="rpmOpen = true"
          />
        </div>

        <div v-show="rpmOpen" class="combo-list">
          <button
            v-for="opt in filteredRpm"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRpm(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRpm.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- POWER -->
    <div class="field">
      <label>Живлення</label>
      <div class="combo" ref="powerEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.powerConnector"
            class="chip small active"
            title="Скинути"
            @click="clearPower"
          >
            {{ modelValue.powerConnector }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.powerConnector ? 'Змінити…' : 'Почніть вводити…'"
            v-model="powerQuery"
            @focus="powerOpen = true"
          />
        </div>

        <div v-show="powerOpen" class="combo-list">
          <button
            v-for="opt in filteredPower"
            :key="opt"
            type="button"
            class="combo-item"
            @click="choosePower(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPower.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- BEARING -->
    <div class="field">
      <label>Тип підшипника</label>
      <div class="combo" ref="bearingEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.bearingType"
            class="chip small active"
            title="Скинути"
            @click="clearBearing"
          >
            {{ modelValue.bearingType }} ✕
          </div>

          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.bearingType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="bearingQuery"
            @focus="bearingOpen = true"
          />
        </div>

        <div v-show="bearingOpen" class="combo-list">
          <button
            v-for="opt in filteredBearing"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBearing(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBearing.length === 0" class="combo-empty">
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

/* та сама стилистика, що й в MouseFields / CpuFields / SSD / HDD / PSU / Case / RAM / Cooler */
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
